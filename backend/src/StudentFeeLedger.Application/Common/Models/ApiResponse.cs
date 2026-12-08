namespace StudentFeeLedger.Application.Common.Models;

public sealed record ApiError(string Code, string Message, IDictionary<string, string[]>? Details = null);

public sealed class ApiResponse<T>
{
    public bool Success { get; init; }
    public T? Data { get; init; }
    public ApiError? Error { get; init; }
    public string? TraceId { get; init; }
    public DateTimeOffset Timestamp { get; init; } = DateTimeOffset.UtcNow;

    public static ApiResponse<T> Ok(T data, string? traceId = null) => new()
    {
        Success = true,
        Data = data,
        TraceId = traceId
    };

    public static ApiResponse<T> Fail(string code, string message, IDictionary<string, string[]>? details = null, string? traceId = null) => new()
    {
        Success = false,
        Error = new ApiError(code, message, details),
        TraceId = traceId
    };
}
