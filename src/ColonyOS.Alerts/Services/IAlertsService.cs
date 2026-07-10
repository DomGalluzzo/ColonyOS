using ColonyOS.Alerts.Domain;
using ColonyOS.Shared.Models.Events;

namespace ColonyOS.Alerts.Services
{
    public interface IAlertsService
    {
        Task<IReadOnlyCollection<ColonyAlert>> GetAllColonyAlertsAsync(int colonyId, CancellationToken cancellationToken = default);
        Task<bool> AcknowledgeAsync(Guid alertId, CancellationToken cancellationToken = default);
        Task<ColonyAlert?> CreateAlertIfNeededAsync(
            int colonyId,
            ResourceThresholdBreachedEvent breachEvent,
            CancellationToken cancellationToken = default);
    }
}
