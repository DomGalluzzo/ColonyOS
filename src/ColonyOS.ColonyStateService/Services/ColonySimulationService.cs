using ColonyOS.ColonyStateService.Models.ColonyState;
using ColonyOS.ColonyStateService.Models.ColonyState.Resources;
using ColonyOS.ColonyStateService.Services.Interfaces;
using ColonyOS.Contracts.Enums.ColonyResources;
using ColonyOS.Contracts.Enums.Crew;
using ColonyOS.Contracts.Enums.Tasks;
using ColonyOS.Contracts.Models.Crew;
using ColonyOS.Contracts.Models.Tasks;

namespace ColonyOS.ColonyStateService.Services
{
    public class ColonySimulationService : IColonySimulationService
    {
        private readonly ITaskService _taskService;

        public ColonySimulationService(ITaskService taskService)
        {
            _taskService = taskService;
        }

        public void ProcessSimulationTick(ColonyState colonyState)
        {
            ProcessResourceTicks(colonyState);
            ProcessCrewRecoveryTicks(colonyState);
        }

        private void ProcessResourceTicks(ColonyState colonyState)
        {
            var utcNow = DateTime.UtcNow;

            foreach (var resource in colonyState.Resources)
            {
                var didResourceTick = ApplyResourceDynamics(resource, utcNow);

                if (didResourceTick)
                    ApplyActiveTaskEffects(resource, colonyState);
            }
        }

        private void ProcessCrewRecoveryTicks(ColonyState colonyState)
        {
            var utcNow = DateTime.UtcNow;

            foreach (var crewMember in colonyState.CrewMembers.Where(crew => crew.RecoveryState == CrewRecoveryStateEnum.Recovering))
            {
                var dynamics = crewMember.RecoveryDynamics;
                if (dynamics == null) continue;

                var nextTickUtc = dynamics.LastTickUtc + dynamics.TickInterval;

                if (utcNow < nextTickUtc) continue;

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

        private void ApplyActiveTaskEffects(ColonyResource resource, ColonyState colonyState)
        {
            var activeTasks = _taskService.GetActiveTasks()
                .Where(task =>
                    task.Status == TaskStatusEnum.InProgress &&
                    task.ResourceType == resource.ResourceType &&
                    task.ResourceDeltaPerTick.HasValue);

            foreach (var task in activeTasks)
            {
                var efficiency = GetAssignedCrewEfficiency(task.AssignedCrewMemberId, colonyState.CrewMembers);
                var adjustedDelta = task.ResourceDeltaPerTick.GetValueOrDefault() * efficiency;

                if (!task.StartingResourcePercentage.HasValue)
                    task.StartingResourcePercentage = resource.Percentage;

                if (!task.TargetResourcePercentage.HasValue)
                    task.TargetResourcePercentage = resource.ResourceType == ColonyResourceTypeEnum.Radiation
                        ? 0m
                        : 100m;

                if (adjustedDelta <= 0)
                    continue;

                var targetPercentage = resource.ResourceType == ColonyResourceTypeEnum.Radiation
                    ? 0m
                    : 100m;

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

                resource.Percentage = Math.Clamp(
                    resource.Percentage + taskDelta,
                    0m,
                    100m);

                task.ProgressPercentage = CalculateTaskProgressPercentage(task, resource);
                IncreaseAssignedCrewFatigue(task.AssignedCrewMemberId, task.Id, colonyState.CrewMembers);

                if (!IsResourceFullyRepaired(resource)) continue;

                resource.Percentage = GetFullyRepairedPercentage(resource);
                task.EstimatedTimeRemainingMinutes = 0;
                task.ProgressPercentage = 0;
                task.StartingResourcePercentage = null;
                _taskService.CompleteTask(task.Id, colonyState.CrewMembers);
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
                >= 90 => 0.25m,
                >= 75 => 0.5m,
                >= 50 => 0.75m,
                _ => 1.00m
            };
        }

        private void IncreaseAssignedCrewFatigue(Guid? assignedCrewMemberId, Guid taskId, List<CrewMember> crewMembers)
        {
            if (!assignedCrewMemberId.HasValue) return;

            var crewMember = crewMembers.FirstOrDefault(crew => crew.Id == assignedCrewMemberId.Value);

            if (crewMember == null) return;

            crewMember.Fatigue = Math.Min(100, crewMember.Fatigue + 2);

            if (crewMember.Fatigue >= 100)
                _taskService.ReleaseCrewFromTask(taskId, crewMembers);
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
            {
                return task.ProgressPercentage;
            }

            var start = task.StartingResourcePercentage.Value;
            var target = task.TargetResourcePercentage.Value;

            var totalWork = Math.Abs(target - start);

            if (totalWork <= 0)
            {
                return 100m;
            }

            var completedWork = Math.Abs(resource.Percentage - start);

            return Math.Round(
                Math.Clamp(
                    completedWork / totalWork * 100m,
                    0m,
                    100m),
                2);
        }
    }
}
