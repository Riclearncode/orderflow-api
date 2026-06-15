using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.AdminUsers;
using OrderFlow.Domain.Entities;

namespace OrderFlow.Application.Common.Interfaces;

public interface IAdminUserRepository
{
    Task<PagedResult<User>> GetPagedAsync(
        AdminUserQueryParameters queryParameters,
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<User?> GetByIdAsync(
        Guid id,
        bool asNoTracking,
        CancellationToken cancellationToken = default);

    Task<bool> EmailExistsAsync(
        string email,
        Guid? excludedUserId = null,
        CancellationToken cancellationToken = default);

    Task AddAsync(User user, CancellationToken cancellationToken = default);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
