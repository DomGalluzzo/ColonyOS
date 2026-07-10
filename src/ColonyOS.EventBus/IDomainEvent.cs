namespace ColonyOS.EventBus
{
    public interface IDomainEvent
    {
        DateTime OccurredUtc { get; }
    }
}
