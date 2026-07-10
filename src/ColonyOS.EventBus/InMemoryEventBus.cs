using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ColonyOS.EventBus
{
    internal class InMemoryEventBus : IEventPublisher
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<InMemoryEventBus> _logger;

        public InMemoryEventBus(IServiceProvider serviceProvider, ILogger<InMemoryEventBus> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        public async Task PublishAsync<T>(T domainEvent, CancellationToken cancellationToken = default) where T : IDomainEvent
        {
            // Scoped resolve, since subscribers may need scoped services (e.g. DbContext)
            using var scope = _serviceProvider.CreateScope();
            var subscribers = scope.ServiceProvider.GetServices<IEventSubscriber<T>>();

            foreach (var subscriber in subscribers)
            {
                try
                {
                    await subscriber.HandleAsync(domainEvent, cancellationToken);
                }
                catch (Exception ex)
                {
                    // Don't break others if one subscriber fails.
                    // Possibly add retry or dead-letter logic later.
                    _logger.LogError(ex,
                        "Subscriber {Subscriber} failed handling {Event}",
                        subscriber.GetType().Name, typeof(T).Name);
                }
            }
        }
    }
}
