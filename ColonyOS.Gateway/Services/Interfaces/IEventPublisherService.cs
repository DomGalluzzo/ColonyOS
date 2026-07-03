namespace ColonyOS.Server.Services.Interfaces
{
    public interface IEventPublisherService
    {
        Task PublishAsync<TEvent>(TEvent @event)
            where TEvent : class;
    }
}
