using ColonyOS.Shared.Enums.ColonyResources;
using ColonyOS.State.Data;
using ColonyOS.State.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ColonyOS.State.Services
{
    internal class StateService : IStateService
    {
        private readonly ILogger<StateService> _logger;
        private readonly StateDbContext _stateDbContext;

        public StateService(
            ILogger<StateService> logger,
            StateDbContext stateDbContext)
        {
            _logger = logger;
            _stateDbContext = stateDbContext;
        }

        public async Task<IReadOnlyList<ColonyResource>> GetResourcesAsync(CancellationToken cancellationToken = default)
        {
            return await _stateDbContext.Resources
                .AsNoTracking()
                .OrderBy(resource => resource.Id)
                .ToListAsync(cancellationToken);
        }

        public async Task SaveResourcesAsync(IEnumerable<ColonyResource> resources, CancellationToken cancellationToken = default)
        {
            foreach (var resource in resources)
            {
                var entity = await _stateDbContext.Resources.FindAsync([resource.Id], cancellationToken);
                if (entity is null)
                    continue;

                entity.ResourceType = resource.ResourceType;
                entity.Title = resource.Title;
                entity.Percentage = resource.Percentage;
                entity.MinThreshold = resource.MinThreshold;
                entity.MaxThreshold = resource.MaxThreshold;
                entity.IsBreached = resource.IsBreached;
                entity.ResourceDynamics = resource.ResourceDynamics;
            }

            await _stateDbContext.SaveChangesAsync(cancellationToken);
        }

    }
}
