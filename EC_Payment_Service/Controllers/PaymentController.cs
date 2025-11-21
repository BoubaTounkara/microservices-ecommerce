using Microsoft.AspNetCore.Mvc;
using Stripe;
using EC_Payment_Service.Models;

namespace EC_Payment_Service.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        public PaymentController(IConfiguration config)
        {
            StripeConfiguration.ApiKey = config["Stripe:SecretKey"];
        }

        [HttpPost("charge")]
        public IActionResult CreateCharge([FromBody] PaymentRequest request)
        {
            var options = new ChargeCreateOptions
            {
                Amount = (long)(request.Amount * 100), // en cents
                Currency = request.Currency,
                Description = request.Description,
                Source = request.StripeToken
            };

            var service = new ChargeService();
            Charge charge = service.Create(options);

            if (charge.Status == "succeeded")
            {
                return Ok(new { message = "Paiement réussi", charge.Id });
            }

            return BadRequest(new { message = "Échec du paiement" });
        }
    }
}
