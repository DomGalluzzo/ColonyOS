using Microsoft.Extensions.DependencyInjection;

namespace ColonyOS.EventBus
{
    public static class EventBusModule
    {
        public static IServiceCollection AddEventBus(this IServiceCollection services)
        {
            services.AddSingleton<IEventPublisher, InMemoryEventBus>();

            return services;
        }
    }
}
