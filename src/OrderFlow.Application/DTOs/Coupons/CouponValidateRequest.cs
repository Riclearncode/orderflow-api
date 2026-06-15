namespace OrderFlow.Application.DTOs.Coupons;

public sealed record CouponValidateRequest(
    string Code,
    decimal OrderAmount);
