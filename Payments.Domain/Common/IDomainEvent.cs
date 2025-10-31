namespace Payments.Domain.Common;

public interface IDomainEvent
{
    DateTime OccurredOn { get; }
    Guid EventId { get; }
}

public abstract record DomainEvent(DateTime OccurredOn, Guid EventId) : IDomainEvent
{
    protected DomainEvent() : this(DateTime.UtcNow, Guid.NewGuid()) { }
}