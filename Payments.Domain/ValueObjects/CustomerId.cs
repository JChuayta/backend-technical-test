using Payments.Domain.Common;

namespace Payments.Domain.ValueObjects;

public sealed class CustomerId : ValueObject
{
    public Guid Value { get; private init; }

    private CustomerId(Guid value)
    {
        Value = value;
    }

    public static CustomerId Create(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("CustomerId cannot be empty", nameof(value));

        return new CustomerId(value);
    }

    public static CustomerId CreateNew() => new(Guid.NewGuid());

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString();

    public static implicit operator Guid(CustomerId customerId) => customerId.Value;
    public static explicit operator CustomerId(Guid value) => Create(value);
}