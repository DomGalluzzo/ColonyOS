using ColonyOS.Shared.UnitOfWork;

namespace ColonyOS.Alerts.Data
{
    public interface IAlertsUnitOfWork : IUnitOfWork<AlertsDbContext>
    {
    }
}
