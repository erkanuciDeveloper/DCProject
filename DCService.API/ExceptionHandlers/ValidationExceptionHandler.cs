using DCService.API.Models;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;

namespace DCService.API.ExceptionHandlers;

internal sealed class ValidationExceptionHandler : IExceptionHandler
{
    private readonly ILogger<ValidationExceptionHandler> _logger;

    public ValidationExceptionHandler(ILogger<ValidationExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not ValidationException validationException)
            return false;

        var traceId = httpContext.TraceIdentifier;
        _logger.LogWarning(
            "Validation failed. TraceID: {TraceId}",
            traceId);

        var errors = validationException.Errors
            .GroupBy(e => string.IsNullOrEmpty(e.PropertyName) ? "_" : e.PropertyName)
            .Select(g => ValidationError.Create(g.Key, g.Select(x => x.ErrorMessage).ToArray()))
            .ToArray();

        var errorResponse = new ErrorResponse
        {
            Status = StatusCodes.Status400BadRequest,
            Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
            Title = "Validation Failed",
            Detail = "One or more validation errors occurred.",
            Instance = httpContext.Request.Path,
            TraceId = traceId,
            Timestamp = DateTime.UtcNow,
            Errors = errors
        };

        httpContext.Response.StatusCode = errorResponse.Status;
        await httpContext.Response.WriteAsJsonAsync(errorResponse, cancellationToken);
        return true;
    }
}
