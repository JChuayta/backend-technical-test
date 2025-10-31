namespace Payments.API.Endpoints
{
    public class PaymentCreateRequest
    {
        public const string Route = "/api/payments";
        public Guid CustomerId { get; set; }
        public string ServiceProvider { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
}
