using Gympro.Application.Contract.Infrastructure;
using Gympro.Application.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace Gympro.Infrastructure;

public static class InfrastructureServicesRegistration
{
    public static IServiceCollection ConfigureInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<StripeService>(configuration.GetSection("EmailSettings"));
        services.AddTransient<IStripeService, StripeService>();
        services.Configure<StripeSettings>(configuration.GetSection("Stripe"));
        services.AddScoped<IStripeService, StripeService>();

        return services;
    }
}
