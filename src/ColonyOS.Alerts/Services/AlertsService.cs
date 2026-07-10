using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using ColonyOS.Alerts.Builders;
using ColonyOS.Alerts.Data;
using ColonyOS.Alerts.Domain;
using ColonyOS.Shared.Enums.Alerts;
using ColonyOS.Shared.Enums.ColonyResources;
using ColonyOS.Shared.Models.Events;

namespace ColonyOS.Alerts.Services
{
    public class AlertsService : IAlertsService
    {
        private readonly ILogger<AlertsService> _logger;
        private readonly AlertsDbContext _alertsDbContext;

        private static readonly IReadOnlyCollection<ResourceAlertRule> ResourceAlertRules =
        [
            new(ColonyResourceTypeEnum.Oxygen, AlertTypeEnum.OxygenCritical, AlertSeverityEnum.Critical),
            new(ColonyResourceTypeEnum.Power, AlertTypeEnum.PowerCritical, AlertSeverityEnum.Critical),
            new(ColonyResourceTypeEnum.StructuralIntegrity, AlertTypeEnum.StructuralDamage, AlertSeverityEnum.Critical),
            new(ColonyResourceTypeEnum.Food, AlertTypeEnum.FoodLow, AlertSeverityEnum.Critical),
            new(ColonyResourceTypeEnum.Water, AlertTypeEnum.WaterCritical, AlertSeverityEnum.Critical),
            new(ColonyResourceTypeEnum.Radiation, AlertTypeEnum.RadiationCritical, AlertSeverityEnum.Critical)
        ];

        public AlertsService(
            ILogger<AlertsService> logger,
            AlertsDbContext alertsDbContext)
        {
            _logger = logger;
            _alertsDbContext = alertsDbContext;
        }

        public async Task<IReadOnlyCollection<ColonyAlert>> GetAllColonyAlertsAsync(int colonyId,
            CancellationToken cancellationToken = default)
        {
            return await _alertsDbContext.ColonyAlerts
                .AsNoTracking()
                .Where(alert => alert.ColonyId == colonyId)
                .OrderBy(alert => alert.Acknowledged)
                .ThenByDescending(alert => alert.Severity)
                .ThenByDescending(alert => alert.CreatedUtc)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> AcknowledgeAsync(Guid alertId, CancellationToken cancellationToken = default)
        {
            var alert = await _alertsDbContext.ColonyAlerts.FindAsync([alertId], cancellationToken);
            if (alert is null)
                return false;

            alert.Acknowledged = true;
            alert.AcknowledgedAtUtc = DateTime.UtcNow;

            await _alertsDbContext.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<ColonyAlert?> CreateAlertIfNeededAsync(int colonyId,
            ResourceThresholdBreachedEvent breachEvent,
            CancellationToken cancellationToken = default)
        {
            if (breachEvent.BreachDirection == ColonyResourceBreachDirectionEnum.Normal)
                return null;

            var rule = ResourceAlertRules.FirstOrDefault(rule => rule.ResourceType == breachEvent.ColonyResourceType);
            if (rule is null)
                return null;

            var existingActiveAlert = await _alertsDbContext.ColonyAlerts.AnyAsync(
                alert =>
                    alert.ColonyId == colonyId &&
                    alert.Type == rule.AlertType &&
                    !alert.Acknowledged,
                cancellationToken);

            if (existingActiveAlert)
                return null;

            var alert = new ColonyAlert
            {
                Id = Guid.NewGuid(),
                ColonyId = colonyId,
                Title = rule.AlertType.ToString(),
                Type = rule.AlertType,
                Severity = rule.AlertSeverity,
                TargetSystem = breachEvent.TargetSystem,
                Message = AlertMessageBuilder.Build(rule.AlertType),
                CreatedUtc = DateTime.UtcNow,
                Acknowledged = false
            };

            _alertsDbContext.ColonyAlerts.Add(alert);
            await _alertsDbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "Created alert {AlertId} from resource threshold event {EventId}.",
                alert.Id,
                breachEvent.EventId);

            return alert;
        }

    }
}
