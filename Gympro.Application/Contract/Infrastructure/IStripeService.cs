

namespace Gympro.Application.Contract.Infrastructure;

public interface IStripeService
{
    Task<string> CreateCheckoutSessionAsync(Guid membershipId, string planName, decimal price);
}
