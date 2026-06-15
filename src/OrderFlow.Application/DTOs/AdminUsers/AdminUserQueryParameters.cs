using OrderFlow.Domain.Enums;

namespace OrderFlow.Application.DTOs.AdminUsers;

public sealed class AdminUserQueryParameters
{
    public string? Search { get; set; }
    public UserRole? Role { get; set; }
    public bool? IsActive { get; set; }
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
