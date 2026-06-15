using OrderFlow.Domain.Enums;

namespace OrderFlow.Application.DTOs.Coupons;

public sealed record CouponCreateRequest(
    string Code,
    DiscountType DiscountType,
    decimal DiscountValue,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate,
    int UsageLimit,
    decimal MinimumOrderAmount,
    bool IsActive = true);
