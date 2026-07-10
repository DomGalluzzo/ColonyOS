using ColonyOS.Shared.Enums.Alerts;
using ColonyOS.Shared.Enums.Target;

namespace ColonyOS.Alerts.Domain
{
    public class ColonyAlert
    {
        public Guid Id { get; set; }
        public int ColonyId { get; set; }
        public required string Title { get; set; }
        public required string Message { get; set; }
        public AlertTypeEnum Type { get; set; }
        public AlertSeverityEnum Severity { get; set; }
        public TargetSystemEnum TargetSystem { get; set; }
        public bool Acknowledged { get; set; }
        public DateTime CreatedUtc { get; set; }
        public DateTime? AcknowledgedAtUtc { get; set; }
        public Guid? RelatedTaskId { get; set; }
    }
}
