using FastEndpoints;
using MediatR;
using Payments.Application.Payments.Queries.GetPaymentsByCustomerId;

namespace Payments.API.Endpoints;

public class GetPaymentsByCustomerIdEndpoint(IMediator mediator) : Endpoint<GetPaymentsByCustomerIdRequest, List<GetPaymentsByCustomerIdResult>>
{
    private readonly IMediator _mediator = mediator;

    public override void Configure()
    {
        Get(GetPaymentsByCustomerIdRequest.Route);
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Obtiene los pagos de un cliente específico";
            s.Description = "Endpoint para obtener todos los pagos asociados a un cliente";
            s.Params["customerId"] = "ID del cliente para obtener sus pagos";
            s.Responses[200] = "Lista de pagos del cliente";
        });
        Options(x => x
            .WithTags("Payments"));
    }

    public override async Task HandleAsync(GetPaymentsByCustomerIdRequest req, CancellationToken ct)
    {
        var query = new GetPaymentsByCustomerIdQuery(req.CustomerId);
        var result = await _mediator.Send(query, ct);
        await SendOkAsync(result, ct);
    }
}
