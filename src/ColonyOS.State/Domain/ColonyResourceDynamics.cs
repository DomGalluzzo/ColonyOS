using ColonyOS.Shared.Enums.ColonyResources;

namespace ColonyOS.State.Domain
{
    public class ColonyResourceDynamics
    {
        public double BaseRatePerTick { get; set; }
        public ColonyResourceTrendEnum Trend { get; set; }
        public double Modifier { get; set; } = 1.0;
        public bool IsPaused { get; set; }
        public TimeSpan TickInterval { get; set; } = TimeSpan.FromSeconds(5);
        public DateTime LastTickUtc { get; set; } = DateTime.UtcNow;
    }
}
