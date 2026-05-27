using ColonyOS.Contracts.Enums.ColonyResources;
using ColonyOS.Contracts.Enums.Crew;
using ColonyOS.Contracts.Enums.Target;
using ColonyOS.Contracts.Enums.Task;
using ColonyOS.Contracts.Enums.Tasks;

namespace ColonyOS.Contracts.Models.Tasks
{
    public class TaskItem
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TaskTypeEnum TaskType { get; set; }
        public TargetSystemEnum? TargetSystem { get; set; }
        public ColonyResourceTypeEnum ResourceType { get; set; }
        public decimal? ResourceDeltaPerTick { get; set; }
        public TaskPriorityEnum TaskPriority { get; set; }
        public TaskStatusEnum Status { get; set; }
        public int EstimatedTimeRemainingMinutes { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public DateTime? StartedAtUtc { get; set; }
        public DateTime? CompletedAtUtc { get; set; }
        public DateTime? AssignedAtUtc { get; set; }
        public Guid? SourceAlertId { get; set; }
        public Guid? AssignedCrewMemberId { get; set; }
        public decimal ProgressPercentage { get; set; }
        public decimal? StartingResourcePercentage { get; set; }
        public decimal? TargetResourcePercentage { get; set; }
        public List<CrewSkillEnum>? RequiredSkills { get; set; }
    }
}
