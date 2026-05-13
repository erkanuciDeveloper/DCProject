using DCService.Application.Abstractions;
using Microsoft.Extensions.Logging;

namespace DCService.Infrastructure.Logging;

public sealed class LoggingService : ILoggingService
{
    private readonly ILogger<LoggingService> _logger;

    public LoggingService(ILogger<LoggingService> logger)
    {
        _logger = logger;
    }

    public void LogTrace(string message, params object?[] args) =>
        _logger.LogTrace(message, args);

    public void LogDebug(string message, params object?[] args) =>
        _logger.LogDebug(message, args);

    public void LogInformation(string message, params object?[] args) =>
        _logger.LogInformation(message, args);

    public void LogWarning(string message, params object?[] args) =>
        _logger.LogWarning(message, args);

    public void LogWarning(Exception? exception, string message, params object?[] args)
    {
        if (exception is null)
            _logger.LogWarning(message, args);
        else
            _logger.LogWarning(exception, message, args);
    }

    public void LogError(Exception exception, string? message = null, params object?[] args)
    {
        if (message is null)
            _logger.LogError(exception, exception.Message);
        else
            _logger.LogError(exception, message, args);
    }
}
