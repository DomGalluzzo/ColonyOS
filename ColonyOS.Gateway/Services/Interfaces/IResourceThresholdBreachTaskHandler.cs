using ColonyOS.Shared.Models.Events;

namespace ColonyOS.Server.Services.Interfaces
{
    public interface IResourceThresholdBreachTaskHandler
    {
        Task HandleAsync(ResourceThresholdBreachedEvent breachEvent);
    }
}
