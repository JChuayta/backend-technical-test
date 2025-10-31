using MediatR;

namespace Payments.Application.Payments.Queries.GetPaymentsByCustomerId;

public sealed record GetPaymentsByCustomerIdQuery(Guid CustomerId) : IRequest<List<GetPaymentsByCustomerIdResult>>;

public sealed record GetPaymentsByCustomerIdResult(
    Guid PaymentId,
    string ServiceProvider,
    decimal Amount,
    string Status,
    DateTime CreatedAt
);
