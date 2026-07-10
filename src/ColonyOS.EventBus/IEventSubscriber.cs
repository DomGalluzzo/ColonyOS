namespace ColonyOS.EventBus
{
    public interface IEventSubscriber<T> where T : class
    {
        Task HandleAsync(T domainEvent, CancellationToken cancellationToken = default);
    }
}
