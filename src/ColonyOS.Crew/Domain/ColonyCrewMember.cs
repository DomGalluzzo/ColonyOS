using ColonyOS.Shared.Enums.Crew;
using ColonyOS.Shared.Models.Crew;

namespace ColonyOS.Crew.Domain
{
    public class ColonyCrewMember
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public CrewRoleEnum Role { get; set; }
        public double Fatigue { get; set; }
        public CrewRecoveryStateEnum RecoveryState { get; set; } = CrewRecoveryStateEnum.None;
        public CrewRecoveryDynamics? RecoveryDynamics { get; set; }
        public bool IsAvailable { get; set; }
        public int? CurrentTaskId { get; set; }
        public List<CrewSkillEnum> Skills { get; set; } = new();
    }
}
