using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.AdminUsers;

namespace OrderFlow.Application.Services.Interfaces;

public interface IAdminUserService
{
    Task<PagedResult<AdminUserResponse>> GetUsersAsync(
        AdminUserQueryParameters queryParameters,
        CancellationToken cancellationToken = default);

    Task<AdminUserResponse> GetUserByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<AdminUserResponse> CreateUserAsync(
        AdminUserCreateRequest request,
        CancellationToken cancellationToken = default);

    Task<AdminUserResponse> UpdateUserAsync(
        Guid id,
        AdminUserUpdateRequest request,
        CancellationToken cancellationToken = default);

    Task<AdminUserResponse> ChangeRoleAsync(
        Guid id,
        AdminUserChangeRoleRequest request,
        CancellationToken cancellationToken = default);

    Task<AdminUserResponse> ChangeStatusAsync(
        Guid id,
        Guid currentAdminUserId,
        AdminUserChangeStatusRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteUserAsync(
        Guid id,
        Guid currentAdminUserId,
        CancellationToken cancellationToken = default);
}
