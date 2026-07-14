using ColonyOS.Shared.UnitOfWork;

namespace ColonyOS.Alerts.Data
{
    public class AlertsUnitOfWork : UnitOfWork<AlertsDbContext>, IAlertsUnitOfWork
    {

        public AlertsUnitOfWork(AlertsDbContext context) : base(context)
        {
        }
    }
}
