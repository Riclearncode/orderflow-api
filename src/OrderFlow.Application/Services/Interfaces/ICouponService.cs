using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.Coupons;

namespace OrderFlow.Application.Services.Interfaces;

public interface ICouponService
{
    Task<PagedResult<CouponResponse>> GetCouponsAsync(
        CouponQueryParameters queryParameters,
        CancellationToken cancellationToken = default);

    Task<CouponResponse> GetCouponByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<CouponResponse> CreateCouponAsync(
        CouponCreateRequest request,
        CancellationToken cancellationToken = default);

    Task<CouponResponse> UpdateCouponAsync(
        Guid id,
        CouponUpdateRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteCouponAsync(Guid id, CancellationToken cancellationToken = default);

    Task<CouponValidateResponse> ValidateCouponAsync(
        CouponValidateRequest request,
        CancellationToken cancellationToken = default);
}
