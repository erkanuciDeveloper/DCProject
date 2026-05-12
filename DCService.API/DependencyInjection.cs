using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;

namespace DCService.API;

/// <summary>
/// Sunum katmanı (API): MVC, Swagger.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "DC Service API",
                Version = "v1",
                Description = "User Service API endpoints"
            });
        });

        return services;
    }
}
