using MediatR;
using Payments.Domain.ValueObjects;

namespace Payments.Application.Payments.Commands.CreatePayment;

public sealed record CreatePaymentCommand(
    CustomerId CustomerId,
    ServiceProvider ServiceProvider,
    Money Amount
) : IRequest<CreatePaymentResult>;

public sealed record CreatePaymentResult(
    Guid Id,
    Guid CustomerId,
    string ServiceProvider,
    decimal Amount,
    string Status,
    DateTime CreatedAt
);