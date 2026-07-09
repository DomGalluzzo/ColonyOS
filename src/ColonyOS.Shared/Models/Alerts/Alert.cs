using ColonyOS.Shared.Enums.Alerts;
using ColonyOS.Shared.Enums.Target;

namespace ColonyOS.Shared.Models.Alerts
{
    public class Alert
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public AlertTypeEnum Type { get; set; }
        public AlertSeverityEnum Severity { get; set; }
        public TargetSystemEnum TargetSystem { get; set; }
        public bool Acknowledged { get; set; }
        public DateTime CreatedUtc { get; set; }
        public DateTime? AcknowledgedAtUtc { get; set; }
        public Guid? RelatedTaskId { get; set; }
    }
}
