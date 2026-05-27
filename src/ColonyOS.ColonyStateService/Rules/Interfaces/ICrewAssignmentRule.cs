using ColonyOS.Contracts.Models.Crew;
using ColonyOS.Contracts.Models.Tasks;

namespace ColonyOS.ColonyStateService.Rules.Interfaces
{
    public interface ICrewAssignmentRule
    {
        bool CanAssign(TaskItem task, CrewMember crewMember);
    }
}
