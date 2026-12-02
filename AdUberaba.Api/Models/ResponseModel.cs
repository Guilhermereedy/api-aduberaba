namespace AdUberaba.Api.Models;

public enum ResponseType
{
    Success = 0,
    Info = 1,
    Warning = 2,
    Error = 3
}

public sealed class ResponseModel
{
    public object? Data { get; init; }
    public string? Message { get; init; }
    public string? ErrorCode { get; init; }
    public ResponseType Type { get; init; }
    public bool Success { get; init; }

    public static ResponseModel Complete(string? message = null, object? data = null) =>
        new()
        {
            Success = true,
            Type = ResponseType.Success,
            Message = message,
            Data = data
        };

    public static ResponseModel Fail(string? message = null, object? data = null, string? error = null) =>
        new()
        {
            Success = false,
            Type = ResponseType.Error,
            ErrorCode = error,
            Message = message,
            Data = data
        };

    public static ResponseModel Info(string? message = null, object? data = null) =>
        new()
        {
            Success = false,
            Type = ResponseType.Info,
            Message = message,
            Data = data
        };

    public static ResponseModel Warning(string? message = null, object? data = null) =>
        new()
        {
            Success = false,
            Type = ResponseType.Warning,
            Message = message,
            Data = data
        };
}
