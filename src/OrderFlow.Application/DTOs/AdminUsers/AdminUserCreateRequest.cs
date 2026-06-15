using OrderFlow.Domain.Enums;

namespace OrderFlow.Application.DTOs.AdminUsers;

public sealed record AdminUserCreateRequest(
    string Email,
    string Password,
    string FullName,
    UserRole Role,
    bool IsActive = true);
