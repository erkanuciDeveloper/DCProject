using DCService.Application.Abstractions;
using DCService.Domain.Interfaces;
using DCService.Infrastructure.Data;
using DCService.Infrastructure.Logging;
using DCService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace DCService.Infrastructure;

/// <summary>
/// app dependency injection for infrastructure layer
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
            var provider = (configuration["Database:Provider"] ?? "Auto").Trim();

            var useSqlite = string.Equals(provider, "Sqlite", StringComparison.OrdinalIgnoreCase)
                || (string.Equals(provider, "Auto", StringComparison.OrdinalIgnoreCase)
                    && !OperatingSystem.IsWindows());

            if (useSqlite)
            {
                var sqliteConnection = ResolveSqliteConnection(
                    configuration.GetConnectionString("Sqlite"),
                    environment.ContentRootPath);

                services.AddDbContext<DcServiceDbContext>(options =>
                    options.UseSqlite(sqliteConnection));
            }
            else if (string.Equals(provider, "SqlServer", StringComparison.OrdinalIgnoreCase)
                     || string.Equals(provider, "Auto", StringComparison.OrdinalIgnoreCase))
            {
                var connectionString = configuration.GetConnectionString("DefaultConnection")
                    ?? throw new InvalidOperationException(
                        "Connection string 'DefaultConnection' is not configured.");

                services.AddDbContext<DcServiceDbContext>(options =>
                    options.UseSqlServer(connectionString));
            }
            else
            {
                throw new InvalidOperationException(
                    $"Unknown Database:Provider '{provider}'. Use Auto, SqlServer, or Sqlite.");
            }
        }

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<DcServiceDbContext>());
        services.AddScoped<IDatabaseSeeder, DatabaseSeeder>();
        services.AddScoped<ILoggingService, LoggingService>();

        return services;
    }

    private static string ResolveSqliteConnection(string? configured, string contentRoot)
    {
        if (string.IsNullOrWhiteSpace(configured))
            return $"Data Source={Path.Combine(contentRoot, "Data", "dcservice.db")}";

        var trimmed = configured.Trim();
        if (!trimmed.StartsWith("Data Source=", StringComparison.OrdinalIgnoreCase))
            return configured;

        var pathPart = trimmed["Data Source=".Length..].Trim();
        if (Path.IsPathRooted(pathPart))
            return $"Data Source={pathPart}";

        var absolute = Path.GetFullPath(Path.Combine(contentRoot, pathPart.Replace('/', Path.DirectorySeparatorChar)));
        return $"Data Source={absolute}";
    }
}
