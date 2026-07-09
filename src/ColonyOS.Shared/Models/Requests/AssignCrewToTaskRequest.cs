namespace ColonyOS.Shared.Models.Requests
{
    public class AssignCrewToTaskRequest
    {
        public Guid TaskId { get; set; }
        public Guid CrewMemberId { get; set; }
    }
}
