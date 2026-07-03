using ColonyOS.Server.Models.ColonyState;
using ColonyOS.Shared.Models.Alerts;

namespace ColonyOS.Server.Services.Interfaces
{
    public interface IAlertsService
    {
        IReadOnlyCollection<Alert> GetAll();
        void EvaluateAlerts(ColonyState colonyState);
        bool Acknowledge(Guid id);
    }
}
