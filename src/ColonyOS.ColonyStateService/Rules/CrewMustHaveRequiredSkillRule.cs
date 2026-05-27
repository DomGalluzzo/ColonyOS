using ColonyOS.ColonyStateService.Rules.Interfaces;
using ColonyOS.Contracts.Mappers;
using ColonyOS.Contracts.Models.Crew;
using ColonyOS.Contracts.Models.Tasks;

namespace ColonyOS.ColonyStateService.Rules
{
    public class CrewMustHaveRequiredSkillRule : ICrewAssignmentRule
    {
        public bool CanAssign(TaskItem task, CrewMember crewMember)
        {
            if (task.RequiredSkills == null || task.RequiredSkills.Count == 0) return true;

            var requiredSkills = ResourceToCrewSkillMapper.Map(task.ResourceType);
            if (!requiredSkills.Any()) return true;

            return crewMember.Skills.Any(requiredSkills.Contains);
        }
    }
}
