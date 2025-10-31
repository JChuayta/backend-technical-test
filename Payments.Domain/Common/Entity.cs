namespace Payments.Domain.Common;

public abstract class Entity<T> : IEquatable<Entity<T>> where T : notnull
{
    public T Id { get; protected init; }
    
    private readonly List<IDomainEvent> _domainEvents = new();
    
    protected Entity(T id)
    {
        Id = id;
    }

    protected Entity() { }

    public IReadOnlyList<IDomainEvent> GetDomainEvents() => _domainEvents.AsReadOnly();

    public void ClearDomainEvents() => _domainEvents.Clear();

    protected void RaiseDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

    public override bool Equals(object? obj)
    {
        return obj is Entity<T> entity && Id.Equals(entity.Id);
    }

    public bool Equals(Entity<T>? other)
    {
        return Equals((object?)other);
    }

    public static bool operator ==(Entity<T>? left, Entity<T>? right)
    {
        return Equals(left, right);
    }

    public static bool operator !=(Entity<T>? left, Entity<T>? right)
    {
        return !Equals(left, right);
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}