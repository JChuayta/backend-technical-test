using MediatR;
using Payments.Domain.Aggregates.PaymentAggregate;

namespace Payments.Application.Payments.Queries.GetPaymentsByCustomerId;

public sealed class GetPaymentsByCustomerIdHandler : IRequestHandler<GetPaymentsByCustomerIdQuery, List<GetPaymentsByCustomerIdResult>>
{
    private readonly IPaymentRepository _paymentRepository;

    public GetPaymentsByCustomerIdHandler(IPaymentRepository paymentRepository)
    {
        _paymentRepository = paymentRepository;
    }

    public async Task<List<GetPaymentsByCustomerIdResult>> Handle(
        GetPaymentsByCustomerIdQuery request,
        CancellationToken cancellationToken)
    {
        var payments = await _paymentRepository.GetByCustomerIdAsync(request.CustomerId, cancellationToken);

        return payments
            .Select(p => new GetPaymentsByCustomerIdResult(
                p.Id,
                p.ServiceProvider.Name,
                p.Amount.Amount,
                p.Status.ToString(),
                p.CreatedAt))
            .ToList();
    }
}
