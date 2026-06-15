using System.Text.Json.Serialization;

namespace OrderFlow.Application.Common.Models;

public sealed record ApiResponse<T>(
    [property: JsonPropertyName("success")] bool Succeeded,
    string Message,
    T? Data,
    IReadOnlyCollection<ApiError>? Errors = null)
{
    public static ApiResponse<T> Success(T data, string message = "Request completed successfully.")
    {
        return new ApiResponse<T>(true, message, data);
    }

    public static ApiResponse<T> Failure(string message, params string[] errors)
    {
        var responseErrors = errors
            .Where(error => !string.IsNullOrWhiteSpace(error))
            .Select(error => new ApiError(null, error))
            .ToArray();

        return Failure(message, responseErrors);
    }

    public static ApiResponse<T> Failure(string message, IReadOnlyCollection<ApiError> errors)
    {
        return new ApiResponse<T>(false, message, default, errors);
    }
}

public sealed record ApiError(
    string? Field,
    string Message);
