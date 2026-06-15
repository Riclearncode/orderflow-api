using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.Coupons;
using OrderFlow.Domain.Entities;

namespace OrderFlow.Application.Common.Interfaces;

public interface ICouponRepository
{
    Task<PagedResult<Coupon>> GetPagedAsync(
        CouponQueryParameters queryParameters,
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<Coupon?> GetByIdAsync(
        Guid id,
        bool asNoTracking,
        CancellationToken cancellationToken = default);

    Task<Coupon?> GetByCodeAsync(
        string code,
        bool asNoTracking,
        CancellationToken cancellationToken = default);

    Task<bool> CodeExistsAsync(
        string code,
        Guid? excludedCouponId = null,
        CancellationToken cancellationToken = default);

    Task AddAsync(Coupon coupon, CancellationToken cancellationToken = default);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
