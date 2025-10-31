using FastEndpoints;
using MediatR;
using Payments.Application.Payments.Commands.CreatePayment;
using Payments.Domain.ValueObjects;

namespace Payments.API.Endpoints;

public class CreatePaymentEndpoint(IMediator mediator) : Endpoint<PaymentCreateRequest, PaymentCreateResponse>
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
        Options(x => x.WithTags("Payments"));
    }

    public override async Task HandleAsync(PaymentCreateRequest req, CancellationToken ct)
    {
        var command = new CreatePaymentCommand(
            CustomerId.Create(req.CustomerId),
            Domain.ValueObjects.ServiceProvider.Create(req.ServiceProvider),
            Money.Create(req.Amount)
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
}

