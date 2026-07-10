using ColonyOS.Shared.Models.Crew;

namespace ColonyOS.Crew.Services
{
    public interface ICrewService
    {
        Task<IReadOnlyList<CrewMember>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<CrewMember?> GetByIdAsync(Guid crewId, CancellationToken cancellationToken = default);
        Task<bool> BeginRecoveryAsync(Guid crewId, CancellationToken cancellationToken = default);
        Task<bool> AssignToTaskAsync(Guid crewId, Guid taskId, CancellationToken cancellationToken = default);
        Task<bool> ReleaseFromTaskAsync(Guid crewId, CancellationToken cancellationToken = default);
        Task SaveCrewMemberAsync(CrewMember crewMember, CancellationToken cancellationToken = default);
        Task SaveCrewMembersAsync(IEnumerable<CrewMember> crewMembers, CancellationToken cancellationToken = default);
    }
}
