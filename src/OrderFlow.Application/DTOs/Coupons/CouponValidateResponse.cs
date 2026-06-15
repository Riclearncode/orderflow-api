namespace OrderFlow.Application.DTOs.Coupons;

public sealed record CouponValidateResponse(
    string Code,
    bool IsValid,
    decimal DiscountAmount,
    decimal FinalAmount,
    string Message);
