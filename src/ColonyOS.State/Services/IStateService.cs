using ColonyOS.State.Domain;

namespace ColonyOS.State.Services
{
    public interface IStateService
    {
        Task<IReadOnlyList<ColonyResource>> GetResourcesAsync(CancellationToken cancellationToken = default);
        Task SaveResourcesAsync(IEnumerable<ColonyResource> resources, CancellationToken cancellationToken = default);
    }
}
