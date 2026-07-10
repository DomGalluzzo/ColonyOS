namespace ColonyOS.EventBus
{
    public interface IEventSubscriber<T> where T : IDomainEvent
    {
        Task HandleAsync(T domainEvent, CancellationToken cancellationToken = default);
    }
}
