using ColonyOS.Shared.Enums.Alerts;
using ColonyOS.Shared.Enums.ColonyResources;

namespace ColonyOS.Alerts.Domain
{
    internal sealed record ResourceAlertRule(
            ColonyResourceTypeEnum ResourceType,
            AlertTypeEnum AlertType,
            AlertSeverityEnum AlertSeverity)
    {
    }
}
