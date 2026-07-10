using ColonyOS.EventBus;
using ColonyOS.Server.Models.ColonyState;
using ColonyOS.Server.Services.Interfaces;
using ColonyOS.Shared.Enums.ColonyResources;
using ColonyOS.Shared.Enums.Crew;
using ColonyOS.Shared.Enums.Tasks;
using ColonyOS.Shared.Mappers;
using ColonyOS.Shared.Models.Crew;
using ColonyOS.Shared.Models.Events;
using ColonyOS.Shared.Models.Requests;
using ColonyOS.Shared.Models.Tasks;
using ColonyOS.State.Domain;
using AlertsService = ColonyOS.Alerts.Services.IAlertsService;
using CrewService = ColonyOS.Crew.Services.ICrewService;
using StateService = ColonyOS.State.Services.IStateService;
using TasksService = ColonyOS.Tasks.Services.ITasksService;

namespace ColonyOS.Server.Services
{
    public class ColonyStateService : IColonyStateService
    {
        private const int DefaultColonyId = 1;

        private static readonly SemaphoreSlim StateLock = new(1, 1);

        private readonly AlertsService _alertsService;
        private readonly CrewService _crewService;
        private readonly IEventPublisher _eventPublisher;
        private readonly StateService _stateService;
        private readonly TasksService _tasksService;

        public ColonyStateService(
            AlertsService alertsService,
            CrewService crewService,
            IEventPublisher eventPublisher,
            StateService stateService,
            TasksService tasksService)
        {
            _alertsService = alertsService;
            _crewService = crewService;
            _eventPublisher = eventPublisher;
            _stateService = stateService;
            _tasksService = tasksService;
        }

        public async Task<ColonyState> GetCurrentStateAsync(CancellationToken cancellationToken = default)
        {
            await StateLock.WaitAsync(cancellationToken);
            try
            {
                var resources = await _stateService.GetResourcesAsync(cancellationToken);
                var alerts = await _alertsService.GetAllColonyAlertsAsync(DefaultColonyId, cancellationToken);
                var tasks = await _tasksService.GetActiveTasksAsync(cancellationToken);
                var crewMembers = await _crewService.GetAllAsync(cancellationToken);

                return new ColonyState
                {
                    Resources = resources.ToList(),
                    Alerts = alerts.ToList(),
                    Tasks = tasks.ToList(),
                    CrewMembers = crewMembers.ToList(),
                    LastUpdatedUtc = DateTime.UtcNow
                };
            }
            finally
            {
                StateLock.Release();
            }
        }

        public Task<IReadOnlyList<TaskItem>> GetActiveTasksAsync(CancellationToken cancellationToken = default)
        {
            return _tasksService.GetActiveTasksAsync(cancellationToken);
        }

        public Task<TaskItem> CreateTaskAsync(CreateTaskRequest request, CancellationToken cancellationToken = default)
        {
            return _tasksService.CreateTaskAsync(request, cancellationToken);
        }

        public async Task<TaskItem?> UpdateTaskStatusAsync(UpdateTaskStatusRequest request, CancellationToken cancellationToken = default)
        {
            await StateLock.WaitAsync(cancellationToken);
            try
            {
                var existingTask = await _tasksService.GetTaskAsync(request.TaskId, cancellationToken);
                if (existingTask is null)
                    return null;

                var updatedTask = await _tasksService.UpdateTaskStatusAsync(request, cancellationToken);

                if (updatedTask is not null &&
                    IsTerminalStatus(request.Status) &&
                    existingTask.AssignedCrewMemberId.HasValue)
                {
                    await _crewService.ReleaseFromTaskAsync(existingTask.AssignedCrewMemberId.Value, cancellationToken);
                }

                return updatedTask;
            }
            finally
            {
                StateLock.Release();
            }
        }

        public async Task<TaskItem?> AssignCrewToTaskAsync(AssignCrewToTaskRequest request, CancellationToken cancellationToken = default)
        {
            await StateLock.WaitAsync(cancellationToken);
            try
            {
                var task = await _tasksService.GetTaskAsync(request.TaskId, cancellationToken);
                if (task is null || IsTerminalStatus(task.Status))
                    return null;

                var crewMember = await _crewService.GetByIdAsync(request.CrewMemberId, cancellationToken);
                if (crewMember is null || !crewMember.IsAvailable || crewMember.CurrentTaskId.HasValue)
                    return null;

                if (task.AssignedCrewMemberId.HasValue)
                    await _crewService.ReleaseFromTaskAsync(task.AssignedCrewMemberId.Value, cancellationToken);

                var assignedTask = await _tasksService.AssignCrewToTaskAsync(request, cancellationToken);
                if (assignedTask is null)
                    return null;

                var crewAssigned = await _crewService.AssignToTaskAsync(
                    request.CrewMemberId,
                    request.TaskId,
                    cancellationToken);

                if (!crewAssigned)
                {
                    await _tasksService.ReleaseCrewFromTaskAsync(request.TaskId, cancellationToken);
                    return null;
                }

                return assignedTask;
            }
            finally
            {
                StateLock.Release();
            }
        }

        public async Task<bool> ReleaseCrewFromTaskAsync(Guid taskId, CancellationToken cancellationToken = default)
        {
            await StateLock.WaitAsync(cancellationToken);
            try
            {
                var releasedCrewMemberId = await _tasksService.ReleaseCrewFromTaskAsync(taskId, cancellationToken);
                if (!releasedCrewMemberId.HasValue)
                    return false;

                await _crewService.ReleaseFromTaskAsync(releasedCrewMemberId.Value, cancellationToken);

                return true;
            }
            finally
            {
                StateLock.Release();
            }
        }

        public async Task<bool> BeginCrewRecoveryAsync(Guid crewId, CancellationToken cancellationToken = default)
        {
            await StateLock.WaitAsync(cancellationToken);
            try
            {
                return await _crewService.BeginRecoveryAsync(crewId, cancellationToken);
            }
            finally
            {
                StateLock.Release();
            }
        }

        public async Task ProcessSimulationTick()
        {
            IReadOnlyList<ResourceThresholdBreachedEvent> thresholdEvents;

            await StateLock.WaitAsync();
            try
            {
                var resources = (await _stateService.GetResourcesAsync()).ToList();
                var tasks = (await _tasksService.GetActiveTasksAsync()).ToList();
                var crewMembers = (await _crewService.GetAllAsync()).ToList();

                ProcessResourceTicks(resources, tasks, crewMembers);
                ProcessCrewRecoveryTicks(crewMembers);

                thresholdEvents = GetResourceThresholdTransitionEvents(resources);

                await _stateService.SaveResourcesAsync(resources);

                foreach (var task in tasks)
                    await _tasksService.SaveTaskAsync(task);

                await _crewService.SaveCrewMembersAsync(crewMembers);
            }
            finally
            {
                StateLock.Release();
            }

            foreach (var thresholdEvent in thresholdEvents)
                await _eventPublisher.PublishAsync(thresholdEvent);
        }

        private static void ProcessResourceTicks(
            List<ColonyResource> resources,
            List<TaskItem> tasks,
            List<CrewMember> crewMembers)
        {
            var utcNow = DateTime.UtcNow;

            foreach (var resource in resources)
            {
                var didResourceTick = ApplyResourceDynamics(resource, utcNow);

                if (didResourceTick)
                    ApplyActiveTaskEffects(resource, tasks, crewMembers);
            }
        }

        private static void ProcessCrewRecoveryTicks(List<CrewMember> crewMembers)
        {
            var utcNow = DateTime.UtcNow;

            foreach (var crewMember in crewMembers.Where(crew => crew.RecoveryState == CrewRecoveryStateEnum.Recovering))
            {
                var dynamics = crewMember.RecoveryDynamics;
                if (dynamics == null)
                    continue;

                var nextTickUtc = dynamics.LastTickUtc + dynamics.TickInterval;
                if (utcNow < nextTickUtc)
                    continue;

                crewMember.Fatigue = Math.Max(0, crewMember.Fatigue - dynamics.RecoveryRatePerTick);
                dynamics.LastTickUtc = utcNow;

                if (crewMember.Fatigue == 0)
                {
                    crewMember.IsAvailable = true;
                    crewMember.RecoveryState = CrewRecoveryStateEnum.None;
                    crewMember.RecoveryDynamics = null;
                }
            }
        }

        private static bool ApplyResourceDynamics(ColonyResource resource, DateTime utcNow)
        {
            var dynamics = resource.ResourceDynamics;

            if (dynamics.IsPaused)
                return false;

            var elapsed = utcNow - dynamics.LastTickUtc;

            if (elapsed < dynamics.TickInterval)
                return false;

            var effectiveRate = dynamics.BaseRatePerTick * dynamics.Modifier;
            var delta = dynamics.Trend == ColonyResourceTrendEnum.Decreasing
                ? -effectiveRate
                : effectiveRate;

            resource.Percentage = Math.Clamp(resource.Percentage + delta, 0m, 100m);
            dynamics.LastTickUtc = utcNow;

            return true;
        }

        private static void ApplyActiveTaskEffects(
            ColonyResource resource,
            List<TaskItem> tasks,
            List<CrewMember> crewMembers)
        {
            var activeTasks = tasks
                .Where(task =>
                    task.Status == TaskStatusEnum.InProgress &&
                    task.ResourceType == resource.ResourceType &&
                    task.ResourceDeltaPerTick.HasValue);

            foreach (var task in activeTasks)
            {
                var efficiency = GetAssignedCrewEfficiency(task.AssignedCrewMemberId, crewMembers);
                var adjustedDelta = task.ResourceDeltaPerTick.GetValueOrDefault() * efficiency;

                if (!task.StartingResourcePercentage.HasValue)
                    task.StartingResourcePercentage = resource.Percentage;

                if (!task.TargetResourcePercentage.HasValue)
                {
                    task.TargetResourcePercentage = resource.ResourceType == ColonyResourceTypeEnum.Radiation
                        ? 0m
                        : 100m;
                }

                if (adjustedDelta <= 0)
                    continue;

                var remainingPercentage = resource.ResourceType == ColonyResourceTypeEnum.Radiation
                    ? resource.Percentage
                    : 100m - resource.Percentage;

                var ticksRemaining = remainingPercentage / adjustedDelta;
                var ticksPerMinute = 60m / (decimal)resource.ResourceDynamics.TickInterval.TotalSeconds;
                var estimatedMinutesRemaining = ticksRemaining / ticksPerMinute;

                task.EstimatedTimeRemainingMinutes = Math.Max(
                    0,
                    (int)Math.Ceiling(estimatedMinutesRemaining));

                var taskDelta = resource.ResourceType == ColonyResourceTypeEnum.Radiation
                    ? -adjustedDelta
                    : adjustedDelta;

                resource.Percentage = Math.Clamp(resource.Percentage + taskDelta, 0m, 100m);

                task.ProgressPercentage = CalculateTaskProgressPercentage(task, resource);
                IncreaseAssignedCrewFatigue(task, crewMembers);

                if (!IsResourceFullyRepaired(resource))
                    continue;

                resource.Percentage = GetFullyRepairedPercentage(resource);
                CompleteTask(task, crewMembers);
            }
        }

        private static decimal GetAssignedCrewEfficiency(Guid? assignedCrewMemberId, List<CrewMember> crewMembers)
        {
            if (!assignedCrewMemberId.HasValue)
                return 1.00m;

            var crewMember = crewMembers.FirstOrDefault(crew => crew.Id == assignedCrewMemberId.Value);

            if (crewMember == null)
                return 1.00m;

            return crewMember.Fatigue switch
            {
                >= 90m => 0.25m,
                >= 75m => 0.5m,
                >= 50m => 0.75m,
                _ => 1.00m
            };
        }

        private static void IncreaseAssignedCrewFatigue(TaskItem task, List<CrewMember> crewMembers)
        {
            if (!task.AssignedCrewMemberId.HasValue)
                return;

            var crewMember = crewMembers.FirstOrDefault(crew => crew.Id == task.AssignedCrewMemberId.Value);

            if (crewMember == null)
                return;

            crewMember.Fatigue = Math.Min(100, crewMember.Fatigue + 2m);

            if (crewMember.Fatigue >= 100m)
                ReleaseAssignedCrew(task, crewMembers);
        }

        private static bool IsResourceFullyRepaired(ColonyResource resource)
        {
            return resource.ResourceType == ColonyResourceTypeEnum.Radiation
                ? resource.Percentage <= 0m
                : resource.Percentage >= 100m;
        }

        private static decimal GetFullyRepairedPercentage(ColonyResource resource)
        {
            return resource.ResourceType == ColonyResourceTypeEnum.Radiation
                ? 0m
                : 100m;
        }

        private static decimal CalculateTaskProgressPercentage(TaskItem task, ColonyResource resource)
        {
            if (!task.StartingResourcePercentage.HasValue || !task.TargetResourcePercentage.HasValue)
                return task.ProgressPercentage;

            var start = task.StartingResourcePercentage.Value;
            var target = task.TargetResourcePercentage.Value;
            var totalWork = Math.Abs(target - start);

            if (totalWork <= 0)
                return 100m;

            var completedWork = Math.Abs(resource.Percentage - start);

            return Math.Round(
                Math.Clamp(
                    completedWork / totalWork * 100m,
                    0m,
                    100m),
                2);
        }

        private static void CompleteTask(TaskItem task, List<CrewMember> crewMembers)
        {
            task.Status = TaskStatusEnum.Completed;
            task.CompletedAtUtc = DateTime.UtcNow;
            task.EstimatedTimeRemainingMinutes = 0;
            task.ProgressPercentage = 100m;
            task.StartingResourcePercentage = null;
            task.TargetResourcePercentage = null;

            ReleaseAssignedCrew(task, crewMembers);
        }

        private static void ReleaseAssignedCrew(TaskItem task, List<CrewMember> crewMembers)
        {
            if (!task.AssignedCrewMemberId.HasValue)
                return;

            var crewMember = crewMembers.FirstOrDefault(crew => crew.Id == task.AssignedCrewMemberId.Value);

            if (crewMember != null)
            {
                crewMember.IsAvailable = true;
                crewMember.CurrentTaskId = null;
            }

            task.AssignedCrewMemberId = null;
            task.AssignedAtUtc = null;
        }

        private static IReadOnlyList<ResourceThresholdBreachedEvent> GetResourceThresholdTransitionEvents(
            IEnumerable<ColonyResource> resources)
        {
            var thresholdEvents = new List<ResourceThresholdBreachedEvent>();

            foreach (var resource in resources)
            {
                var wasBreached = resource.IsBreached;
                var isBelowMin = resource.MinThreshold.HasValue && resource.Percentage < resource.MinThreshold;
                var isAboveMax = resource.MaxThreshold.HasValue && resource.Percentage > resource.MaxThreshold;
                var isNowBreached = isBelowMin || isAboveMax;

                if (!wasBreached && isNowBreached)
                {
                    resource.IsBreached = true;

                    var direction = isBelowMin
                        ? ColonyResourceBreachDirectionEnum.BelowMinimum
                        : ColonyResourceBreachDirectionEnum.AboveMaximum;

                    thresholdEvents.Add(BuildBreachEvent(resource, direction));
                }
                else if (wasBreached && !isNowBreached)
                {
                    resource.IsBreached = false;
                    thresholdEvents.Add(BuildBreachEvent(resource, ColonyResourceBreachDirectionEnum.Normal));
                }
            }

            return thresholdEvents;
        }

        private static ResourceThresholdBreachedEvent BuildBreachEvent(
            ColonyResource resource,
            ColonyResourceBreachDirectionEnum direction)
        {
            return new ResourceThresholdBreachedEvent
            {
                ColonyResourceType = resource.ResourceType,
                TargetSystem = ResourceToSystemMapper.Map(resource.ResourceType),
                CurrentPercentage = resource.Percentage,
                MinThreshold = resource.MinThreshold,
                MaxThreshold = resource.MaxThreshold,
                IsNewBreach = direction != ColonyResourceBreachDirectionEnum.Normal,
                BreachDirection = direction,
                OccurredAtUtc = DateTime.UtcNow
            };
        }

        private static bool IsTerminalStatus(TaskStatusEnum status)
        {
            return status is TaskStatusEnum.Completed or TaskStatusEnum.Cancelled or TaskStatusEnum.Failed;
        }
    }
}
