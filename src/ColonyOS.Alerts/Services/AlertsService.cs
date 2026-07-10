using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ColonyOS.Alerts.Data;
using ColonyOS.EventBus;
using Microsoft.Extensions.Logging;

namespace ColonyOS.Alerts.Services
{
    internal class AlertsService : IAlertsService
    {
        private readonly ILogger<AlertsService> _logger;
        private readonly AlertsDbContext _alertsDbContext;
        private readonly IEventPublisher _eventPublisher;

        public AlertsService(ILogger<AlertsService> logger,
            AlertsDbContext alertsDbContext,
            IEventPublisher eventPublisher)
        {
            _logger = logger;
            _alertsDbContext = alertsDbContext;
            _eventPublisher = eventPublisher;
        }
    }
}
