namespace OrderFlow.Application.DTOs.Auth;

public sealed record CurrentUserResponse(
    Guid UserId,
    string Email,
    string FullName,
    string Role);
