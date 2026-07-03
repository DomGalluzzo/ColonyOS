using ColonyOS.Shared.Models.Events;

namespace ColonyOS.ColonyStateService.Services.Interfaces
{
    public interface IResourceThresholdBreachTaskHandler
    {
        Task HandleAsync(ResourceThresholdBreachedEvent breachEvent);
    }
}
