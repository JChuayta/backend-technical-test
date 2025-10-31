using FastEndpoints;
using FluentValidation;
using MediatR;
using Payments.Application.Payments.Commands.CreatePayment;

namespace Payments.API.Endpoints;

public  class CreatePaymentEndpoint(IMediator mediator) : Endpoint<PaymentCreateRequest, PaymentCreateResponse>
{
    private readonly IMediator _mediator = mediator;

    public override void Configure()
    {
        Post(PaymentCreateRequest.Route);
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Crea un nuevo pago";
            s.Description = "Endpoint para registrar un nuevo pago en el sistema";
            s.Responses[201] = "Pago creado exitosamente";
            s.Responses[400] = "Error de validación o solicitud inválida";
        });
    }

    public override async Task HandleAsync(PaymentCreateRequest req, CancellationToken ct)
    {
        try
        {
            var command = new CreatePaymentCommand(
                req.CustomerId,
                req.ServiceProvider,
                req.Amount
            );

            var result = await _mediator.Send(command, ct);
            
            var response = new PaymentCreateResponse
            {
                Id = result.Id,
                CustomerId = result.CustomerId,
                ServiceProvider = result.ServiceProvider,
                Amount = result.Amount,
                Status = result.Status,
                CreatedAt = result.CreatedAt
            };
            
            await SendAsync(response, StatusCodes.Status201Created, ct);
        }
        catch (ValidationException ex)
        {
            foreach (var error in ex.Errors)
            {
                AddError(error.ErrorMessage, error.PropertyName);
            }
            ThrowIfAnyErrors();
        }
        catch (InvalidOperationException ex)
        {
            AddError(ex.Message);
            ThrowIfAnyErrors();
        }
        catch (ArgumentException ex)
        {
            AddError(ex.Message);
            ThrowIfAnyErrors();
        }
    }
}

