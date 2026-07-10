using ColonyOS.Alerts.Services;
using ColonyOS.EventBus;
using ColonyOS.Shared.Models.Events;
using Microsoft.Extensions.Logging;

namespace ColonyOS.Alerts.Events
{
    internal class ResourceThresholdBreachedAlertSubscriber : IEventSubscriber<ResourceThresholdBreachedEvent>
    {
        private const int DefaultColonyId = 1;

        private readonly ILogger<ResourceThresholdBreachedAlertSubscriber> _logger;
        private readonly IAlertsService _alertsService;

        public ResourceThresholdBreachedAlertSubscriber(
            ILogger<ResourceThresholdBreachedAlertSubscriber> logger,
            IAlertsService alertsService)
        {
            _logger = logger;
            _alertsService = alertsService;
        }

        public async Task HandleAsync(ResourceThresholdBreachedEvent domainEvent, CancellationToken cancellationToken = default)
        {
            var alert = await _alertsService.CreateAlertIfNeededAsync(
                DefaultColonyId,
                domainEvent,
                cancellationToken);

            if (alert is not null)
            {
                _logger.LogInformation(
                    "Alert {AlertId} created by threshold event {EventId}.",
                    alert.Id,
                    domainEvent.EventId);
            }
        }
    }
}
