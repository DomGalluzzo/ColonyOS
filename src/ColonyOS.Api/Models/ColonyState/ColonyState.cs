using ColonyOS.Alerts.Domain;
using ColonyOS.Shared.Models.Crew;
using ColonyOS.Shared.Models.Tasks;
using ColonyOS.State.Domain;

namespace ColonyOS.Server.Models.ColonyState
{
    public class ColonyState
    {
        public List<ColonyResource> Resources { get; set; } = new();
        public List<ColonyAlert> Alerts { get; set; } = new();
        public List<TaskItem> Tasks { get; set; } = new();
        public List<CrewMember> CrewMembers { get; set; } = new();
        public DateTime LastUpdatedUtc { get; set; }
    }
}
