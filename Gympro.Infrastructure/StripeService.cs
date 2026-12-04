using Gympro.Application.Contract.Infrastructure;
using Gympro.Application.Models;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Checkout;

namespace Gympro.Infrastructure;

public class StripeService : IStripeService
{
    private readonly StripeSettings _settings;

    public StripeService(IOptions<StripeSettings> options)
    {
        _settings = options.Value;
        StripeConfiguration.ApiKey = _settings.SecretKey;  
    }

    public async Task<string> CreateCheckoutSessionAsync(
        Guid membershipId, string planName, decimal price)
    {
        var options = new SessionCreateOptions
        {
            Mode = "payment",
            SuccessUrl = _settings.SuccessUrl,
            CancelUrl = _settings.CancelUrl,
            LineItems = new List<SessionLineItemOptions>
            {
                new()
                {
                    Quantity = 1,
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = "usd",
                        UnitAmount = (long)(price * 100),   
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = planName
                        }
                    }
                }
            },
            Metadata = new Dictionary<string, string>
            {
                ["membershipId"] = membershipId.ToString()
            }
        };

        var session = await new SessionService().CreateAsync(options);
        return session.Url;
    }


}