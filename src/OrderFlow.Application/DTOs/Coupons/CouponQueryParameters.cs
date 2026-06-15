namespace OrderFlow.Application.DTOs.Coupons;

public sealed record CouponQueryParameters
{
    public string? Search { get; init; }
    public bool? IsActive { get; init; }
    public int PageIndex { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}
