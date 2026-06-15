namespace OrderFlow.Application.DTOs.Coupons;

public sealed record CouponResponse(
    Guid Id,
    string Code,
    string DiscountType,
    decimal DiscountValue,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate,
    int UsageLimit,
    int UsedCount,
    decimal MinimumOrderAmount,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);
