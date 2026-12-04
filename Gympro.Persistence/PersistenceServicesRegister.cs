
using Gympro.Application.Contract.Persistence;
using Gympro.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace Gympro.Persistence;

public static class PersistenceServicesRegister
{
 

    public static IServiceCollection AddPersistenceServices(
 
        this IServiceCollection services, IConfiguration configuration)
    {
            services.AddDbContext<GymProDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("GymProConnectionString")));

           
            services.AddScoped<IPlanRepository, PlanRepository>();
            services.AddScoped<IMembershipsRepository, MembershipsRepository>();
            services.AddScoped<IPaymentRepository, PaymentRepository>();
            services.AddScoped<IPaymentStatusRepository, PaymentStatusRepository>();
            services.AddScoped<IWebHookRepository, WebHookRepository>();
            services.AddScoped<IWebhookSignatureVerifierRepository, WebhookSignatureVerifierRepository>();
            return services;
    }
}
