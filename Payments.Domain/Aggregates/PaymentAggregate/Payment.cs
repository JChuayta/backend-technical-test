using Payments.Domain.Common;
using Payments.Domain.Enums;
using Payments.Domain.Events;
using Payments.Domain.ValueObjects;

namespace Payments.Domain.Aggregates.PaymentAggregate;

public sealed class Payment : AggregateRoot<Guid>
{
    public CustomerId CustomerId { get; private set; }
    public ServiceProvider ServiceProvider { get; private set; }
    public Money Amount { get; private set; }
    public PaymentStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private Payment() : base() { }

    private Payment(
        CustomerId customerId,
        ServiceProvider serviceProvider,
        Money amount) : base(Guid.NewGuid())
    {
        CustomerId = customerId;
        ServiceProvider = serviceProvider;
        Amount = amount;
        Status = PaymentStatus.Pending;
        CreatedAt = DateTime.UtcNow;

        RaiseDomainEvent(new PaymentCreatedDomainEvent(
            Id,
            CustomerId.Value,
            ServiceProvider.Name,
            Amount.Amount,
            CreatedAt));
    }

    public static Payment Create(
        CustomerId customerId,
        ServiceProvider serviceProvider,
        Money amount)
    {
        return new Payment(customerId, serviceProvider, amount);
    }

}