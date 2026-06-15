namespace OrderFlow.Application.Common.Models;

public sealed record TokenResult(string AccessToken, DateTimeOffset ExpiresAt);
