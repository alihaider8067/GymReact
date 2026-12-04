using Gympro.Application.Contract.Identity;
using Gympro.Application.Models;
using GymPro.Identity.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymPro.Identity;

public static class IdentityServiceRegistration
{
    public static IServiceCollection ConfigureIdentityServices(
       this IServiceCollection services,
       IConfiguration configuration)
    {
        // JWT Settings
        services.Configure<JwtSetting>(
            configuration.GetSection("JwtSettings"));

        // Database Connection
        var connectionString =
            configuration.GetConnectionString("ConnectionGymProIdentity")
            ?? throw new InvalidOperationException(
               "ConnectionStrings:ConnectionGymProIdentity is missing.");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                connectionString,
                sql => sql.MigrationsAssembly(
                    typeof(ApplicationDbContext).Assembly.GetName().Name)));

        // ASP.NET Core Identity
        services.AddIdentityCore<ApplicationUser>(o =>
        {
            o.Password.RequiredLength = 8;
            o.User.RequireUniqueEmail = true;
        })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

        // Dependency Injection
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();

        return services;
    }

   
}
