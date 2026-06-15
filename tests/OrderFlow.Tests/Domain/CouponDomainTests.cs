using FluentAssertions;
using OrderFlow.Domain.Entities;
using OrderFlow.Domain.Enums;
using OrderFlow.Domain.Exceptions;

namespace OrderFlow.Tests.Domain;

public sealed class CouponDomainTests
{
    [Fact]
    public void CalculateDiscount_Should_Return_Percentage_Discount_When_Coupon_Is_Valid()
    {
        var now = DateTimeOffset.UtcNow;
        var coupon = new Coupon(
            "save10",
            DiscountType.Percentage,
            10m,
            now.AddDays(-1),
            now.AddDays(1),
            usageLimit: 10,
            minimumOrderAmount: 100000m);

        var discount = coupon.CalculateDiscount(500000m, now);

        discount.Should().Be(50000m);
        coupon.Code.Should().Be("SAVE10");
    }

    [Fact]
    public void CalculateDiscount_Should_Throw_When_Coupon_Is_Expired()
    {
        var now = DateTimeOffset.UtcNow;
        var coupon = new Coupon(
            "old50",
            DiscountType.FixedAmount,
            50000m,
            now.AddDays(-10),
            now.AddDays(-1),
            usageLimit: 10,
            minimumOrderAmount: 100000m);

        var action = () => coupon.CalculateDiscount(500000m, now);

        action.Should().Throw<DomainException>()
            .WithMessage("Coupon is expired.");
    }
}
