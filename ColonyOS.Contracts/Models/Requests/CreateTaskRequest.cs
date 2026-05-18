using ColonyOS.Contracts.Enums.Target;
using ColonyOS.Contracts.Enums.Task;
using ColonyOS.Contracts.Enums.Tasks;

namespace ColonyOS.Contracts.Models.Requests
{
    public class CreateTaskRequest
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public TaskTypeEnum TaskType { get; set; }
        public TargetSystemEnum? TargetSubsystem { get; set; }
        public TaskPriorityEnum TaskPriority { get; set; }
        public int EstimatedDurationMinutes { get; set; }
        public Guid? SourceAlertId { get; set; }
    }
}
