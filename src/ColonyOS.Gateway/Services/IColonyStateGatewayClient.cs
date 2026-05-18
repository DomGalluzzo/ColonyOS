using ColonyOS.ColonyStateService.Models.ColonyState;
using ColonyOS.Contracts.Models.Requests;
using ColonyOS.Contracts.Models.Alerts;
using ColonyOS.Contracts.Models.Tasks;

namespace ColonyOS.Gateway.Services
{
    public interface IColonyStateGatewayClient
    {
        Task<ColonyState> GetCurrentStateAsync(CancellationToken cancellationToken = default);
        Task<IReadOnlyCollection<Alert>> GetAlertsAsync(CancellationToken cancellationToken = default);
        Task<bool> AcknowledgeAlertAsync(Guid alertId, CancellationToken cancellationToken = default);
        Task<TaskItem> CreateTaskAsync(CreateTaskRequest request, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<TaskItem>> GetActiveTasksAsync(CancellationToken cancellationToken = default);
        Task<TaskItem?> UpdateTaskStatusAsync(UpdateTaskStatusRequest taskStatusRequest, CancellationToken cancellationToken = default);
        Task<TaskItem?> AssignCrewToTaskAsync(AssignCrewToTaskRequest request, CancellationToken cancellationToken = default);
        Task<bool> ReleaseCrewFromTaskAsync(Guid taskId, CancellationToken cancellationToken = default);
        Task<bool> BeginCrewRecoveryAsync(Guid crewId, CancellationToken cancellationToken = default);
    }
}
