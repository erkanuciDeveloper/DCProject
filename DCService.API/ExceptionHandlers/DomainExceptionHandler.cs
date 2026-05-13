using DCService.API.Models;
using Microsoft.AspNetCore.Diagnostics;

namespace DCService.API.ExceptionHandlers
{
    public class DomainExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<DomainExceptionHandler> _logger;

        public DomainExceptionHandler(ILogger<DomainExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            if (exception is not DomainException domainException)
            {
                return false;
            }

            var traceId = httpContext.TraceIdentifier;

            _logger.LogWarning(
                "Domain exception occurred. TraceID: {TraceId}, Message: {Message}",
                traceId, domainException.Message);

            var errorResponse = new ErrorResponse
            {
                Status = StatusCodes.Status400BadRequest,
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                Title = "Domain Error",
                Detail = domainException.Message,
                Instance = httpContext.Request.Path,
                TraceId = traceId,
                Timestamp = DateTime.UtcNow,
                Errors = Array.Empty<ValidationError>()
            };

            httpContext.Response.StatusCode = errorResponse.Status;
            await httpContext.Response.WriteAsJsonAsync(errorResponse, cancellationToken);

            return true;
        }
    }
}
