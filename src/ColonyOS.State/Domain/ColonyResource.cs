using ColonyOS.Shared.Enums.ColonyResources;

namespace ColonyOS.State.Domain
{
    public class ColonyResource
    {
        public int Id { get; set; }
        public ColonyResourceTypeEnum ResourceType { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Percentage { get; set; }
        public decimal? MinThreshold { get; set; }
        public decimal? MaxThreshold { get; set; }
        public bool IsBreached { get; set; }
        public ColonyResourceDynamics ResourceDynamics { get; set; } = new();
    }
}
