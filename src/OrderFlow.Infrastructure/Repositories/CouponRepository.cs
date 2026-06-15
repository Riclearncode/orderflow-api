using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.Coupons;
using OrderFlow.Domain.Entities;
using OrderFlow.Infrastructure.Persistence;

namespace OrderFlow.Infrastructure.Repositories;

public sealed class CouponRepository : ICouponRepository
{
    private readonly AppDbContext _dbContext;

    public CouponRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PagedResult<Coupon>> GetPagedAsync(
        CouponQueryParameters queryParameters,
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Coupons
            .AsNoTracking()
            .Where(coupon => !coupon.IsDeleted);

        if (!string.IsNullOrWhiteSpace(queryParameters.Search))
        {
            var search = queryParameters.Search.Trim().ToUpperInvariant();
            query = query.Where(coupon => coupon.Code.Contains(search));
        }

        if (queryParameters.IsActive.HasValue)
        {
            query = query.Where(coupon => coupon.IsActive == queryParameters.IsActive.Value);
        }

        query = query.OrderByDescending(coupon => coupon.CreatedAt);

        var totalCount = await query.CountAsync(cancellationToken);
        var coupons = await query
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return PagedResult<Coupon>.Create(coupons, pageIndex, pageSize, totalCount);
    }

    public Task<Coupon?> GetByIdAsync(
        Guid id,
        bool asNoTracking,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Coupons
            .Where(coupon => coupon.Id == id && !coupon.IsDeleted);

        if (asNoTracking)
        {
            query = query.AsNoTracking();
        }

        return query.FirstOrDefaultAsync(cancellationToken);
    }

    public Task<Coupon?> GetByCodeAsync(
        string code,
        bool asNoTracking,
        CancellationToken cancellationToken = default)
    {
        var normalizedCode = NormalizeCode(code);
        var query = _dbContext.Coupons
            .Where(coupon => coupon.Code == normalizedCode && !coupon.IsDeleted);

        if (asNoTracking)
        {
            query = query.AsNoTracking();
        }

        return query.FirstOrDefaultAsync(cancellationToken);
    }

    public Task<bool> CodeExistsAsync(
        string code,
        Guid? excludedCouponId = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedCode = NormalizeCode(code);

        return _dbContext.Coupons.AnyAsync(
            coupon =>
                !coupon.IsDeleted
                && coupon.Code == normalizedCode
                && (!excludedCouponId.HasValue || coupon.Id != excludedCouponId.Value),
            cancellationToken);
    }

    public async Task AddAsync(Coupon coupon, CancellationToken cancellationToken = default)
    {
        await _dbContext.Coupons.AddAsync(coupon, cancellationToken);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }

    private static string NormalizeCode(string code)
    {
        return code.Trim().ToUpperInvariant();
    }
}
