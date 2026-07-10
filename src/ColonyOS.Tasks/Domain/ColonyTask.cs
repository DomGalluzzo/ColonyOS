using ColonyOS.Shared.Enums.ColonyResources;
using ColonyOS.Shared.Enums.Target;
using ColonyOS.Shared.Enums.Task;
using ColonyOS.Shared.Enums.Tasks;

namespace ColonyOS.Tasks.Domain
{
    public class ColonyTask
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TaskTypeEnum TaskType { get; set; }
        public TargetSystemEnum? TargetSystem { get; set; }
        public ColonyResourceTypeEnum ResourceType { get; set; }
        public double? ResourceDeltaPerTick { get; set; }
        public TaskPriorityEnum TaskPriority { get; set; }
        public TaskStatusEnum Status { get; set; }
        public int EstimatedTimeRemainingMinutes { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public DateTime? StartedAtUtc { get; set; }
        public DateTime? CompletedAtUtc { get; set; }
        public DateTime? AssignedAtUtc { get; set; }
        public int? SourceAlertId { get; set; }
        public int? AssignedCrewMemberId { get; set; }
        public double ProgressPercentage { get; set; }
        public double? StartingResourcePercentage { get; set; }
        public double? TargetResourcePercentage { get; set; }
    }
}
