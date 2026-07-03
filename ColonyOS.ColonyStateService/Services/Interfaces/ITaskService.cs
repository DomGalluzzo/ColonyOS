using ColonyOS.Shared.Models.Requests;
using ColonyOS.Shared.Enums.Target;
using ColonyOS.Shared.Models.Tasks;
using ColonyOS.Shared.Models.Crew;

namespace ColonyOS.ColonyStateService.Services.Interfaces
{
    public interface ITaskService
    {
        IReadOnlyList<TaskItem> GetActiveTasks(CancellationToken cancellationToken = default);
        bool TaskExistsForSystem(TargetSystemEnum targetSystem);
        TaskItem CreateTask(CreateTaskRequest request);
        TaskItem? UpdateTaskStatus(UpdateTaskStatusRequest taskStatusRequest, List<CrewMember> crewMembers);
        TaskItem? AssignCrewToTask(AssignCrewToTaskRequest request, List<CrewMember> crewMembers);
        TaskItem? CompleteTask(Guid taskId, List<CrewMember> crewMembers);
        bool ReleaseCrewFromTask(Guid taskId, List<CrewMember> crewMembers);
    }
}
