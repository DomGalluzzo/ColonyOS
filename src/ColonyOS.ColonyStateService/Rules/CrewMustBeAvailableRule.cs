using ColonyOS.ColonyStateService.Rules.Interfaces;
using ColonyOS.Contracts.Models.Crew;
using ColonyOS.Contracts.Models.Tasks;

namespace ColonyOS.ColonyStateService.Rules
{
    public class CrewMustBeAvailableRule : ICrewAssignmentRule
    {
        public bool CanAssign(TaskItem task, CrewMember crewMember)
        {
            return crewMember.IsAvailable && !crewMember.CurrentTaskId.HasValue;
        }
    }
}
