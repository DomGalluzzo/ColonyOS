using ColonyOS.Shared.Enums.Target;
using ColonyOS.Shared.Enums.Task;
using ColonyOS.Shared.Enums.Tasks;

namespace ColonyOS.Shared.Models.Requests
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
