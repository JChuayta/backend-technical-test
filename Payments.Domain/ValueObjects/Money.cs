using Payments.Domain.Common;

namespace Payments.Domain.ValueObjects;

public sealed class Money : ValueObject
{
    public decimal Amount { get; private init; }
    public Currency Currency { get; private init; }

    private Money(decimal amount, Currency currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public static Money Create(decimal amount, Currency currency = Currency.BOB)
    {
        if (amount < 0)
            throw new ArgumentException("Amount cannot be negative", nameof(amount));

        if (currency != Currency.BOB)
            throw new InvalidOperationException("Only BOB (Bolivianos) currency is accepted");

        if (amount > 1500)
            throw new InvalidOperationException("Amount cannot exceed 1500 Bs.");

        return new Money(amount, currency);
    }

    public static Money CreateBOB(decimal amount)
    {
        return Create(amount, Currency.BOB);
    }

    public static Money Zero => new(0, Currency.BOB);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }

    public override string ToString() => $"{Amount:F2} {Currency}";
}

public enum Currency
{
    BOB = 1
}