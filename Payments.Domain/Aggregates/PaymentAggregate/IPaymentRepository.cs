namespace Payments.Domain.Aggregates.PaymentAggregate;

public interface IPaymentRepository
{
    Task<IReadOnlyList<Payment>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<Payment> AddAsync(Payment payment, CancellationToken cancellationToken = default);
}