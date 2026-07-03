using ColonyOS.Shared.Models.Crew;

namespace ColonyOS.Server.Services.Interfaces
{
    public interface ICrewMemberService
    {
        List<CrewMember> GetAll();
        bool BeginRecovery(Guid crewId);
    }
}
