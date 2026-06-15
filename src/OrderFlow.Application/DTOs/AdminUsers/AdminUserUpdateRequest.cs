namespace OrderFlow.Application.DTOs.AdminUsers;

public sealed record AdminUserUpdateRequest(
    string Email,
    string FullName);
