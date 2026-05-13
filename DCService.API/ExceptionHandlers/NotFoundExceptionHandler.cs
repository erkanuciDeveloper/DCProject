using DCService.API.Models;
using Microsoft.AspNetCore.Diagnostics;

namespace DCService.API.ExceptionHandlers
{
    internal sealed class NotFoundExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<NotFoundExceptionHandler> _logger;

        public NotFoundExceptionHandler(ILogger<NotFoundExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            string message;
            if (exception is NotFoundException notFoundException)
                message = notFoundException.Message;
            else if (exception is KeyNotFoundException keyNotFound)
                message = keyNotFound.Message;
            else
                return false;

            var traceId = httpContext.TraceIdentifier;
            _logger.LogWarning(
             "Resource not found. TraceID: {TraceId}, Message: {Message}",
             traceId, message);

            var errorResponse = new ErrorResponse
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.4",
                Title = "Resource Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = message,
                Instance = httpContext.Request.Path,
                TraceId = traceId,
                Timestamp = DateTime.UtcNow
            };

            httpContext.Response.StatusCode = errorResponse.Status;
            await httpContext.Response.WriteAsJsonAsync(errorResponse, cancellationToken);
            return true;
        }
    }
}
