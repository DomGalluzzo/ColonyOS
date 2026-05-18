using ColonyOS.ColonyStateService.Models.ColonyState;
using ColonyOS.ColonyStateService.Models.ColonyState.Resources;
using ColonyOS.ColonyStateService.Services.Interfaces;
using ColonyOS.Contracts.Enums.ColonyResources;
using ColonyOS.Contracts.Mappers;
using ColonyOS.Contracts.Models.Events;
using ColonyOS.Contracts.Models.Requests;
using ColonyOS.Contracts.Models.Tasks;

namespace ColonyOS.ColonyStateService.Services
{
    public class ColonyStateService : IColonyStateService
    {
        private readonly IAlertsService _alertsService;
        private readonly ITaskService _taskService;
        private readonly IColonySimulationService _colonySimulationService;
        private readonly ICrewMemberService _crewMemberService;
        private readonly IEventPublisherService _eventPublisher;
        private readonly SemaphoreSlim _stateLock = new(1, 1);

        private ColonyState _colonyState;

        public ColonyStateService(IAlertsService alertsService,
            ITaskService taskService,
            IColonySimulationService colonySimulationService,
            ICrewMemberService crewMemberService,
            IEventPublisherService eventPublisher)
        {
            _alertsService = alertsService;
            _taskService = taskService;
            _colonySimulationService = colonySimulationService;
            _crewMemberService = crewMemberService;
            _eventPublisher = eventPublisher;

            _colonyState = GetHardcodedColonyState();
        }

        public async Task<ColonyState> GetCurrentStateAsync(CancellationToken cancellationToken = default)
        {
            await _stateLock.WaitAsync(cancellationToken);
            try
            {
                HydrateState();
                return _colonyState;
            }
            finally
            {
                _stateLock.Release();
            }
        }

        public async Task<IReadOnlyList<TaskItem>> GetActiveTasksAsync(CancellationToken cancellationToken = default)
        {
            await _stateLock.WaitAsync(cancellationToken);
            try
            {
                return _taskService.GetActiveTasks(cancellationToken);
            }
            finally
            {
                _stateLock.Release();
            }
        }

        public async Task<TaskItem> CreateTaskAsync(CreateTaskRequest request, CancellationToken cancellationToken = default)
        {
            await _stateLock.WaitAsync(cancellationToken);
            try
            {
                var createdTask = _taskService.CreateTask(request);
                HydrateState();

                return createdTask;
            }
            finally
            {
                _stateLock.Release();
            }
        }

        public async Task<TaskItem?> UpdateTaskStatusAsync(UpdateTaskStatusRequest request, CancellationToken cancellationToken = default)
        {
            await _stateLock.WaitAsync(cancellationToken);
            try
            {
                var updatedTask = _taskService.UpdateTaskStatus(request, _colonyState.CrewMembers);
                HydrateState();

                return updatedTask;
            }
            finally
            {
                _stateLock.Release();
            }
        }

        public async Task ProcessSimulationTick()
        {
            IReadOnlyList<ResourceThresholdBreachedEvent> thresholdEvents;
            ColonyState colonyState;

            await _stateLock.WaitAsync();
            try
            {
                _colonySimulationService.ProcessSimulationTick(_colonyState);
                _colonyState.LastUpdatedUtc = DateTime.UtcNow;

                HydrateState();

                thresholdEvents = GetResourceThresholdTransitionEvents(_colonyState);
                colonyState = _colonyState;
            }
            finally
            {
                _stateLock.Release();
            }

            foreach (var thresholdEvent in thresholdEvents)
            {
                await _eventPublisher.PublishAsync(thresholdEvent);
            }

            _alertsService.EvaluateAlerts(colonyState);
        }

        public async Task<TaskItem?> AssignCrewToTaskAsync(AssignCrewToTaskRequest request, CancellationToken cancellationToken = default)
        {
            await _stateLock.WaitAsync(cancellationToken);
            try
            {
                var assignedTask = _taskService.AssignCrewToTask(request, _colonyState.CrewMembers);

                HydrateState();

                return assignedTask;
            }
            finally
            {
                _stateLock.Release();
            }
        }

        public async Task<bool> ReleaseCrewFromTaskAsync(Guid taskId, CancellationToken cancellationToken = default)
        {
            await _stateLock.WaitAsync(cancellationToken);
            try
            {
                var released = _taskService.ReleaseCrewFromTask(taskId, _colonyState.CrewMembers);
                HydrateState();

                return released;
            }
            finally
            {
                _stateLock.Release();
            }
        }

        public async Task<bool> BeginCrewRecoveryAsync(Guid crewId, CancellationToken cancellationToken = default)
        {
            await _stateLock.WaitAsync(cancellationToken);
            try
            {
                var recoveryBegan = _crewMemberService.BeginRecovery(crewId);
                HydrateState();

                return recoveryBegan;
            }
            finally
            {
                _stateLock.Release();
            }
        }

        private void HydrateState()
        {
            _colonyState.Alerts = _alertsService.GetAll().ToList();
            _colonyState.Tasks = _taskService.GetActiveTasks().ToList();
            _colonyState.CrewMembers = _crewMemberService.GetAll().ToList();
        }

        private static IReadOnlyList<ResourceThresholdBreachedEvent> GetResourceThresholdTransitionEvents(ColonyState colonyState)
        {
            var thresholdEvents = new List<ResourceThresholdBreachedEvent>();

            foreach (var resource in colonyState.Resources)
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
                BreachDirection = direction,
                OccurredAtUtc = DateTime.UtcNow
            };
        }

        private ColonyState GetHardcodedColonyState()
        {
            return new ColonyState
            {
                Resources =
                [
                    new ColonyResource()
                    {
                        Title = "Oxygen",
                        Percentage = 31,
                        MinThreshold = 30,
                        ResourceType = ColonyResourceTypeEnum.Oxygen,
                        ResourceDynamics = new ResourceDynamics()
                        {
                            BaseRatePerTick = 0.25m,
                            Trend = ColonyResourceTrendEnum.Decreasing,
                            TickInterval = TimeSpan.FromSeconds(15)
                        }
                    },
                    new ColonyResource()
                    {
                        Title = "Water",
                        Percentage = 42,
                        MinThreshold = 40,
                        ResourceType = ColonyResourceTypeEnum.Water,
                        ResourceDynamics = new ResourceDynamics()
                        {
                            BaseRatePerTick = 0.10m,
                            Trend = ColonyResourceTrendEnum.Decreasing,
                            TickInterval = TimeSpan.FromSeconds(5)
                        }
                    },
                    new ColonyResource()
                    {
                        Title = "Power",
                        Percentage = 20,
                        MinThreshold = 20,
                        ResourceType = ColonyResourceTypeEnum.Power,
                        ResourceDynamics = new ResourceDynamics()
                        {
                            BaseRatePerTick = 0.01m,
                            Trend = ColonyResourceTrendEnum.Decreasing,
                            TickInterval = TimeSpan.FromSeconds(30)
                        }
                    },
                    new ColonyResource()
                    {
                        Title = "Food",
                        Percentage = 100,
                        MinThreshold = 40,
                        ResourceType = ColonyResourceTypeEnum.Food,
                        ResourceDynamics = new ResourceDynamics()
                        {
                            BaseRatePerTick = 0.09m,
                            Trend = ColonyResourceTrendEnum.Decreasing,
                            TickInterval = TimeSpan.FromSeconds(2)
                        }
                    },
                    new ColonyResource()
                    {
                        Title = "Morale",
                        Percentage = 100,
                        MinThreshold = 50,
                        ResourceType = ColonyResourceTypeEnum.Morale,
                        ResourceDynamics = new ResourceDynamics()
                        {
                            BaseRatePerTick = 0.09m,
                            Trend = ColonyResourceTrendEnum.Decreasing,
                            TickInterval = TimeSpan.FromSeconds(35)
                        }
                    },
                    new ColonyResource()
                    {
                        Title = "Structural Integrity",
                        Percentage = 100,
                        MinThreshold = 30,
                        ResourceType = ColonyResourceTypeEnum.StructuralIntegrity,
                        ResourceDynamics = new ResourceDynamics()
                        {
                            BaseRatePerTick = 0.2m,
                            Trend = ColonyResourceTrendEnum.Decreasing,
                            TickInterval = TimeSpan.FromSeconds(20)
                        }
                    },
                    new ColonyResource()
                    {
                        Title = "Radiation",
                        Percentage = 0,
                        MaxThreshold = 55,
                        ResourceType = ColonyResourceTypeEnum.Radiation,
                        ResourceDynamics = new ResourceDynamics()
                        {
                            BaseRatePerTick = 0.05m,
                            Trend = ColonyResourceTrendEnum.Increasing,
                            TickInterval = TimeSpan.FromMinutes(2)
                        }
                    }
                ],
                LastUpdatedUtc = DateTime.UtcNow
            };
        }
    }
}
