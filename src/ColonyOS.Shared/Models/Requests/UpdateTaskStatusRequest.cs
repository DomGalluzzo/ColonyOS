using ColonyOS.Shared.Enums.Tasks;

namespace ColonyOS.Shared.Models.Requests
{
    public class UpdateTaskStatusRequest
    {
        public Guid TaskId { get; set; }
        public TaskStatusEnum Status { get; set; }
    }
}
