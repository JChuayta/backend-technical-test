using FastEndpoints;

namespace Payments.API.Endpoints;

public class GetPaymentsByCustomerIdRequest
{
    public const string Route = "/api/payments";

    [QueryParam]
    public Guid CustomerId { get; set; }
}

