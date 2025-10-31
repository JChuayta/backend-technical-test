using MediatR;

namespace Payments.Application.Payments.Commands.CreatePayment;

public sealed record CreatePaymentCommand(
    Guid CustomerId,
    string ServiceProvider,
    decimal Amount
) : IRequest<CreatePaymentResult>;

public sealed record CreatePaymentResult(
    Guid Id,
    Guid CustomerId,
    string ServiceProvider,
    decimal Amount,
    string Status,
    DateTime CreatedAt
);