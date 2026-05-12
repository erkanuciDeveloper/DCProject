using DCService.Application.Abstractions;
using DCService.Domain.Interfaces;
using DCService.Infrastructure.Data;
using DCService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace DCService.Infrastructure;

/// <summary>
/// Altyapı katmanı: EF Core, repository implementasyonları, seed.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        if (environment.IsEnvironment("Testing"))
        {
            services.AddDbContext<DcServiceDbContext>(options =>
                options.UseInMemoryDatabase("IntegrationTests"));
        }
        else
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' is not configured.");

            services.AddDbContext<DcServiceDbContext>(options =>
                options.UseSqlServer(connectionString));
        }

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<DcServiceDbContext>());
        services.AddScoped<IDatabaseSeeder, DatabaseSeeder>();

        return services;
    }
}
