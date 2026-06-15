using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.AdminUsers;
using OrderFlow.Domain.Entities;
using OrderFlow.Infrastructure.Persistence;

namespace OrderFlow.Infrastructure.Repositories;

public sealed class AdminUserRepository : IAdminUserRepository
{
    private readonly AppDbContext _dbContext;

    public AdminUserRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PagedResult<User>> GetPagedAsync(
        AdminUserQueryParameters queryParameters,
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Users
            .AsNoTracking()
            .Where(user => !user.IsDeleted);

        if (!string.IsNullOrWhiteSpace(queryParameters.Search))
        {
            var search = queryParameters.Search.Trim();
            query = query.Where(user =>
                user.Email.Contains(search)
                || user.FullName.Contains(search));
        }

        if (queryParameters.Role.HasValue)
        {
            query = query.Where(user => user.Role == queryParameters.Role.Value);
        }

        if (queryParameters.IsActive.HasValue)
        {
            query = query.Where(user => user.IsActive == queryParameters.IsActive.Value);
        }

        query = query.OrderByDescending(user => user.CreatedAt);

        var totalCount = await query.CountAsync(cancellationToken);
        var users = await query
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return PagedResult<User>.Create(users, pageIndex, pageSize, totalCount);
    }

    public Task<User?> GetByIdAsync(
        Guid id,
        bool asNoTracking,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Users
            .Where(user => user.Id == id && !user.IsDeleted);

        if (asNoTracking)
        {
            query = query.AsNoTracking();
        }

        return query.FirstOrDefaultAsync(cancellationToken);
    }

    public Task<bool> EmailExistsAsync(
        string email,
        Guid? excludedUserId = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();

        return _dbContext.Users.AnyAsync(
            user =>
                user.Email == normalizedEmail
                && (!excludedUserId.HasValue || user.Id != excludedUserId.Value),
            cancellationToken);
    }

    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        await _dbContext.Users.AddAsync(user, cancellationToken);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}
