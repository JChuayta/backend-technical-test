namespace Payments.API.Endpoints
{
    public class PaymentCreateResponse
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public string ServiceProvider { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
