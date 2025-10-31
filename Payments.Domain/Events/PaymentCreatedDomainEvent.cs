using Payments.Domain.Common;

namespace Payments.Domain.Events;

public sealed record PaymentCreatedDomainEvent(
    Guid PaymentId,
    Guid CustomerId,
    string ServiceProvider,
    decimal Amount,
    DateTime CreatedAt) : DomainEvent;