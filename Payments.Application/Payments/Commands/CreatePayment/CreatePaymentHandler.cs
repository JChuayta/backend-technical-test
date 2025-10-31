using MediatR;
using Payments.Domain.Aggregates.PaymentAggregate;
using Payments.Domain.Common;
using Payments.Domain.ValueObjects;

namespace Payments.Application.Payments.Commands.CreatePayment;

public sealed class CreatePaymentHandler : IRequestHandler<CreatePaymentCommand, CreatePaymentResult>
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePaymentHandler(
        IPaymentRepository paymentRepository,
        IUnitOfWork unitOfWork)
    {
        _paymentRepository = paymentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CreatePaymentResult> Handle(
        CreatePaymentCommand request,
        CancellationToken cancellationToken)
    {
        var customerId = CustomerId.Create(request.CustomerId);
        var serviceProvider = ServiceProvider.Create(request.ServiceProvider);
        var amount = Money.Create(request.Amount);

        var payment = Payment.Create(customerId, serviceProvider, amount);

        await _paymentRepository.AddAsync(payment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreatePaymentResult(
            payment.Id,
            payment.CustomerId.Value,
            payment.ServiceProvider.Name,
            payment.Amount.Amount,
            payment.Status.ToString(),
            payment.CreatedAt
        );
    }
}