using ColonyOS.Shared.Models.Crew;

namespace ColonyOS.Server.Services.Interfaces
{
    public interface ICrewService
    {
        List<CrewMember> GetAll();
        bool BeginRecovery(Guid crewId);
    }
}
