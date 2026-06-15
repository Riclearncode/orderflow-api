using OrderFlow.Application.Common.Exceptions;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.Coupons;
using OrderFlow.Application.Services.Interfaces;
using OrderFlow.Domain.Entities;
using OrderFlow.Domain.Enums;
using OrderFlow.Domain.Exceptions;
using OrderFlow.Domain.ValueObjects;

namespace OrderFlow.Application.Services.Implementations;

public sealed class CouponService : ICouponService
{
    private const int DefaultPageIndex = 1;
    private const int DefaultPageSize = 10;
    private const int MaxPageSize = 100;

    private readonly ICouponRepository _couponRepository;

    public CouponService(ICouponRepository couponRepository)
    {
        _couponRepository = couponRepository;
    }

    public async Task<PagedResult<CouponResponse>> GetCouponsAsync(
        CouponQueryParameters queryParameters,
        CancellationToken cancellationToken = default)
    {
        var (pageIndex, pageSize) = NormalizePaging(queryParameters);
        var coupons = await _couponRepository.GetPagedAsync(
            queryParameters,
            pageIndex,
            pageSize,
            cancellationToken);

        return PagedResult<CouponResponse>.Create(
            coupons.Items.Select(MapToResponse).ToArray(),
            coupons.PageIndex,
            coupons.PageSize,
            coupons.TotalCount);
    }

    public async Task<CouponResponse> GetCouponByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        ValidateCouponId(id);
        var coupon = await _couponRepository.GetByIdAsync(id, asNoTracking: true, cancellationToken);

        if (coupon is null)
        {
            throw new NotFoundException("Coupon was not found.");
        }

        return MapToResponse(coupon);
    }

    public async Task<CouponResponse> CreateCouponAsync(
        CouponCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        await ValidateCreateOrUpdateAsync(
            request.Code,
            request.DiscountType,
            request.DiscountValue,
            request.StartDate,
            request.EndDate,
            request.UsageLimit,
            request.MinimumOrderAmount,
            excludedCouponId: null,
            cancellationToken);

        var coupon = new Coupon(
            request.Code,
            request.DiscountType,
            request.DiscountValue,
            request.StartDate,
            request.EndDate,
            request.UsageLimit,
            request.MinimumOrderAmount);

        if (!request.IsActive)
        {
            coupon.Deactivate();
        }

        await _couponRepository.AddAsync(coupon, cancellationToken);
        await _couponRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(coupon);
    }

    public async Task<CouponResponse> UpdateCouponAsync(
        Guid id,
        CouponUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateCouponId(id);
        var coupon = await GetExistingCouponAsync(id, cancellationToken);

        await ValidateCreateOrUpdateAsync(
            request.Code,
            request.DiscountType,
            request.DiscountValue,
            request.StartDate,
            request.EndDate,
            request.UsageLimit,
            request.MinimumOrderAmount,
            excludedCouponId: id,
            cancellationToken);

        coupon.Update(
            request.Code,
            request.DiscountType,
            request.DiscountValue,
            request.StartDate,
            request.EndDate,
            request.UsageLimit,
            request.MinimumOrderAmount,
            request.IsActive);

        await _couponRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(coupon);
    }

    public async Task DeleteCouponAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ValidateCouponId(id);
        var coupon = await GetExistingCouponAsync(id, cancellationToken);

        coupon.SoftDelete();
        await _couponRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task<CouponValidateResponse> ValidateCouponAsync(
        CouponValidateRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Code))
        {
            throw new ValidationAppException("Coupon code is required.");
        }

        if (request.OrderAmount <= 0)
        {
            throw new ValidationAppException("Order amount must be greater than zero.");
        }

        var normalizedCode = request.Code.Trim().ToUpperInvariant();
        var roundedOrderAmount = Money.Round(request.OrderAmount);
        var coupon = await _couponRepository.GetByCodeAsync(
            normalizedCode,
            asNoTracking: true,
            cancellationToken);

        if (coupon is null)
        {
            return new CouponValidateResponse(
                normalizedCode,
                false,
                0m,
                roundedOrderAmount,
                "Coupon was not found.");
        }

        try
        {
            var discountAmount = coupon.CalculateDiscount(roundedOrderAmount, DateTimeOffset.UtcNow);
            return new CouponValidateResponse(
                coupon.Code,
                true,
                discountAmount,
                Money.Round(roundedOrderAmount - discountAmount),
                "Coupon is valid.");
        }
        catch (DomainException exception)
        {
            return new CouponValidateResponse(
                coupon.Code,
                false,
                0m,
                roundedOrderAmount,
                exception.Message);
        }
    }

    private async Task<Coupon> GetExistingCouponAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var coupon = await _couponRepository.GetByIdAsync(id, asNoTracking: false, cancellationToken);

        if (coupon is null)
        {
            throw new NotFoundException("Coupon was not found.");
        }

        return coupon;
    }

    private async Task ValidateCreateOrUpdateAsync(
        string code,
        DiscountType discountType,
        decimal discountValue,
        DateTimeOffset startDate,
        DateTimeOffset endDate,
        int usageLimit,
        decimal minimumOrderAmount,
        Guid? excludedCouponId,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ValidationAppException("Coupon code is required.");
        }

        if (!Enum.IsDefined(discountType))
        {
            throw new ValidationAppException("Discount type is invalid.");
        }

        if (discountValue <= 0)
        {
            throw new ValidationAppException("Discount value must be greater than zero.");
        }

        if (discountType == DiscountType.Percentage && discountValue > 100m)
        {
            throw new ValidationAppException("Percentage discount cannot exceed 100.");
        }

        if (endDate <= startDate)
        {
            throw new ValidationAppException("Coupon end date must be after start date.");
        }

        if (usageLimit <= 0)
        {
            throw new ValidationAppException("Usage limit must be greater than zero.");
        }

        if (minimumOrderAmount < 0)
        {
            throw new ValidationAppException("Minimum order amount cannot be negative.");
        }

        if (await _couponRepository.CodeExistsAsync(
                code,
                excludedCouponId,
                cancellationToken))
        {
            throw new ConflictException("Coupon code already exists.");
        }
    }

    private static (int PageIndex, int PageSize) NormalizePaging(CouponQueryParameters queryParameters)
    {
        var pageIndex = queryParameters.PageIndex <= 0
            ? DefaultPageIndex
            : queryParameters.PageIndex;

        var pageSize = queryParameters.PageSize <= 0
            ? DefaultPageSize
            : Math.Min(queryParameters.PageSize, MaxPageSize);

        return (pageIndex, pageSize);
    }

    private static CouponResponse MapToResponse(Coupon coupon)
    {
        return new CouponResponse(
            coupon.Id,
            coupon.Code,
            coupon.DiscountType.ToString(),
            coupon.DiscountValue,
            coupon.StartDate,
            coupon.EndDate,
            coupon.UsageLimit,
            coupon.UsedCount,
            coupon.MinimumOrderAmount,
            coupon.IsActive,
            coupon.CreatedAt,
            coupon.UpdatedAt);
    }

    private static void ValidateCouponId(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new ValidationAppException("CouponId is required.");
        }
    }
}
