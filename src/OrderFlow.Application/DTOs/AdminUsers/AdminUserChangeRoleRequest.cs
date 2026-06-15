using OrderFlow.Domain.Enums;

namespace OrderFlow.Application.DTOs.AdminUsers;

public sealed record AdminUserChangeRoleRequest(UserRole Role);
