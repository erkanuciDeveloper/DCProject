namespace DCService.API.Models
{
    /// <summary>
    /// Format for error response
    /// </summary>
    public class ErrorResponse
    {
        public string Type { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Detail { get; set; } = string.Empty;
        public int Status { get; set; }
        public string Instance { get; set; } = string.Empty;
        public string TraceId { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public ValidationError[]? Errors { get; set; }
        public DebugInfo? Debug { get; set; }

        public ErrorResponse() { }

        public ErrorResponse(string type, string title, int status, string detail = "")
        {
            Type = type;
            Title = title;
            Status = status;
            Detail = detail;
        }
    }

    public record ValidationError
    {
        public required string Field { get; init; }
        public required string[] Messages { get; init; }

        public static ValidationError Create(string field, params string[] messages)
            => new() { Field = field, Messages = messages };
    }

    public record DebugInfo
    {
        public required string Message { get; init; }
        public string? StackTrace { get; init; }
        public required string ExceptionType { get; init; }

        public static DebugInfo Create(string message, string? stackTrace, string exceptionType)
            => new() { Message = message, StackTrace = stackTrace, ExceptionType = exceptionType };
    }
}
