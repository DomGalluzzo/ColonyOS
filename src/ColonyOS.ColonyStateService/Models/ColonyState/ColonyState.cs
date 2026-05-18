using ColonyOS.ColonyStateService.Models.ColonyState.Resources;
using ColonyOS.Contracts.Models.Alerts;
using ColonyOS.Contracts.Models.Crew;
using ColonyOS.Contracts.Models.Tasks;

namespace ColonyOS.ColonyStateService.Models.ColonyState
{
    public class ColonyState
    {
        public List<ColonyResource> Resources { get; set; } = new();
        public List<Alert> Alerts { get; set; } = new();
        public List<TaskItem> Tasks { get; set; } = new();
        public List<CrewMember> CrewMembers { get; set; } = new();
        public DateTime LastUpdatedUtc { get; set; }
    }
}
