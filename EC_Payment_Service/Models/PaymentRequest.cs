namespace EC_Payment_Service.Models
{
    public class PaymentRequest
    {
        public double Amount { get; set; }
        public string Currency { get; set; } = "usd";
        public string StripeToken { get; set; } = string.Empty;
        public string Description { get; set; } = "Paiement via Stripe";
    }
}
