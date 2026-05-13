using DCService.API.Models;
using Microsoft.AspNetCore.Diagnostics;

namespace DCService.API.ExceptionHandlers
{
    internal sealed class BadRequestExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<BadRequestExceptionHandler> _logger;

        /// <summary>
        /// BadRequestExceptionHandler constructor.
        /// </summary>
        /// <param name="logger"></param>
        public BadRequestExceptionHandler(ILogger<BadRequestExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            if (exception is not BadRequestException badRequestException)
            {
                return false; // This handler doesn't handle this exception type
            }
            var traceId = httpContext.TraceIdentifier;
            _logger.LogWarning(
          "Bad request occurred. TraceID: {TraceId}, Message: {Message}",
          traceId, badRequestException.Message);
            // Convert validation errors to the expected format
            var errorResponse = new ErrorResponse
            {
                Status = StatusCodes.Status400BadRequest,
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                Title = "Bad Request",
                Detail = badRequestException.Message,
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
