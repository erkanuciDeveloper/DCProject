using DCService.API.ExceptionHandlers;

namespace DCService.API.Middleware;

public static class ExceptionHandlerExtensions
{
        public static IServiceCollection AddExceptionHandlers(this IServiceCollection services)
        {

            // Order matters: first matching handler wins; put specific types before the catch-all.
            services.AddExceptionHandler<ValidationExceptionHandler>();       // 400 - FluentValidation (MediatR pipeline)
            services.AddExceptionHandler<BadRequestExceptionHandler>();       // 400 - BadRequestException
            services.AddExceptionHandler<DomainExceptionHandler>();            // 400 - DomainException
            services.AddExceptionHandler<NotFoundExceptionHandler>();        // 404 - NotFoundException, KeyNotFoundException
            services.AddExceptionHandler<GlobalExceptionHandler>();          // 500 - everything else

            // Configure Problem Details
            services.AddProblemDetails(options =>
            {
                options.CustomizeProblemDetails = context =>
                {
                    // Add security headers to error responses
                    context.HttpContext.Response.Headers.Append(
                        "X-Content-Type-Options", "nosniff");
                    context.HttpContext.Response.Headers.Append(
                        "X-Frame-Options", "DENY");
                };
            });

            return services;
        }
}
