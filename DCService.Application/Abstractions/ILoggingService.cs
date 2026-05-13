namespace DCService.Application.Abstractions;

/// <summary>
/// Application-facing logging; implemented in Infrastructure using Microsoft.Extensions.Logging.
/// </summary>
public interface ILoggingService
{
    /// <summary>Most verbose; use for step-by-step flow (usually filtered out unless log level is Trace).</summary>
    void LogTrace(string message, params object?[] args);

    void LogDebug(string message, params object?[] args);

    void LogInformation(string message, params object?[] args);

    void LogWarning(string message, params object?[] args);

    /// <summary>Expected problems or client mistakes; optional exception for context (not sent as Error).</summary>
    void LogWarning(Exception? exception, string message, params object?[] args);

    void LogError(Exception exception, string? message = null, params object?[] args);
}
