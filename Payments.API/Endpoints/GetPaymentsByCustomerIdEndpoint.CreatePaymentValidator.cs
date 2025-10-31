using FastEndpoints;
using FluentValidation;

namespace Payments.API.Endpoints;

public class CreatePaymentValidator : Validator<PaymentCreateRequest>
{
    public CreatePaymentValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty()
            .WithMessage("Customer ID is required");

        RuleFor(x => x.ServiceProvider)
            .NotEmpty()
            .WithMessage("Service provider is required")
            .MaximumLength(200)
            .WithMessage("Service provider name cannot exceed 200 characters");

        RuleFor(x => x.Amount)
            .GreaterThan(0)
            .WithMessage("Amount must be greater than zero")
            .LessThanOrEqualTo(1500)
            .WithMessage("Amount cannot exceed 1500 Bs.");
    }
}
