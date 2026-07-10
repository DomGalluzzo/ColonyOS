using ColonyOS.Shared.Enums.Target;
using ColonyOS.Shared.Models.Requests;
using ColonyOS.Shared.Models.Tasks;

namespace ColonyOS.Tasks.Services
{
    public interface ITasksService
    {
        Task<IReadOnlyList<TaskItem>> GetActiveTasksAsync(CancellationToken cancellationToken = default);
        Task<TaskItem?> GetTaskAsync(Guid taskId, CancellationToken cancellationToken = default);
        Task<bool> TaskExistsForSystemAsync(TargetSystemEnum targetSystem, CancellationToken cancellationToken = default);
        Task<TaskItem> CreateTaskAsync(CreateTaskRequest request, CancellationToken cancellationToken = default);
        Task<TaskItem?> UpdateTaskStatusAsync(UpdateTaskStatusRequest request, CancellationToken cancellationToken = default);
        Task<TaskItem?> AssignCrewToTaskAsync(AssignCrewToTaskRequest request, CancellationToken cancellationToken = default);
        Task<TaskItem?> CompleteTaskAsync(Guid taskId, CancellationToken cancellationToken = default);
        Task<Guid?> ReleaseCrewFromTaskAsync(Guid taskId, CancellationToken cancellationToken = default);
        Task SaveTaskAsync(TaskItem task, CancellationToken cancellationToken = default);
    }
}
