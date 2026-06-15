using FluentAssertions;
using OrderFlow.Domain.Entities;
using OrderFlow.Domain.Enums;
using OrderFlow.Domain.Exceptions;
using OrderFlow.Domain.ValueObjects;

namespace OrderFlow.Tests.Domain;

public sealed class OrderDomainTests
{
    [Fact]
    public void Order_Should_Calculate_Total_From_Items()
    {
        var order = CreateOrder();

        order.TotalAmount.Should().Be(450000m);
        order.DiscountAmount.Should().Be(0m);
        order.FinalAmount.Should().Be(450000m);
    }

    [Fact]
    public void ApplyCoupon_Should_Update_Discount_And_Total()
    {
        var now = DateTimeOffset.UtcNow;
        var order = CreateOrder();
        var coupon = new Coupon(
            "order50",
            DiscountType.FixedAmount,
            50000m,
            now.AddDays(-1),
            now.AddDays(1),
            usageLimit: 5,
            minimumOrderAmount: 100000m);

        order.ApplyCoupon(coupon, now);

        order.CouponId.Should().Be(coupon.Id);
        order.DiscountAmount.Should().Be(50000m);
        order.FinalAmount.Should().Be(400000m);
    }

    [Fact]
    public void UpdateStatus_Should_Allow_Valid_Order_Flow()
    {
        var order = CreateOrder();

        order.MarkPaid();
        order.UpdateStatus(OrderStatus.Processing);
        order.UpdateStatus(OrderStatus.Shipping);
        order.UpdateStatus(OrderStatus.Completed);

        order.Status.Should().Be(OrderStatus.Completed);
    }

    [Fact]
    public void UpdateStatus_Should_Throw_For_Invalid_Order_Flow()
    {
        var order = CreateOrder();

        var action = () => order.UpdateStatus(OrderStatus.Completed);

        action.Should().Throw<DomainException>()
            .WithMessage("Cannot change order status from Pending to Completed.");
    }

    private static Order CreateOrder()
    {
        var address = new ShippingAddress(
            "Nguyen Van A",
            "0900000000",
            "123 Nguyen Trai",
            "Ward 1",
            "District 1",
            "Ho Chi Minh City");

        var items = new[]
        {
            new OrderItem(Guid.NewGuid(), "Keyboard", "KEY-001", 150000m, 2),
            new OrderItem(Guid.NewGuid(), "Mouse", "MOU-001", 150000m, 1)
        };

        return new Order(Guid.NewGuid(), address, items);
    }
}
