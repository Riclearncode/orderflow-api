using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Exceptions;
using OrderFlow.Application.Services.Implementations;
using OrderFlow.Domain.Enums;
using OrderFlow.Domain.Exceptions;
using OrderFlow.Infrastructure.Repositories;
using OrderFlow.Tests.TestSupport;

namespace OrderFlow.Tests.Application;

public sealed class OrderServiceTests
{
    [Fact]
    public async Task CreateOrderFromCartAsync_Should_Create_Order_When_Stock_Is_Enough()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var customer = OrderFlowTestDataBuilder.CreateCustomer();
        var category = OrderFlowTestDataBuilder.CreateCategory();
        var product = OrderFlowTestDataBuilder.CreateProduct(
            category.Id,
            "Test Keyboard",
            $"KEY-{Guid.NewGuid():N}"[..12],
            150000m,
            stockQuantity: 10);
        var cart = OrderFlowTestDataBuilder.CreateCartWithItem(customer.Id, product, quantity: 2);
        await OrderFlowTestDataBuilder.SaveAsync(database.DbContext, customer, category, product, cart);
        var scheduler = new NoOpBackgroundJobScheduler();
        var service = CreateOrderService(database, scheduler);

        var result = await service.CreateOrderFromCartAsync(
            customer.Id,
            OrderFlowTestDataBuilder.CreateOrderRequest());

        result.Status.Should().Be(OrderStatus.Pending.ToString());
        result.TotalAmount.Should().Be(300000m);
        result.FinalAmount.Should().Be(300000m);
        result.Items.Should().ContainSingle();
        scheduler.EnqueuedOrderIds.Should().Equal(result.Id);

        var updatedProduct = await database.DbContext.Products.FindAsync(product.Id);
        updatedProduct!.StockQuantity.Should().Be(8);

        var cartItems = await database.DbContext.CartItems
            .Where(item => item.CartId == cart.Id)
            .ToListAsync();
        cartItems.Should().BeEmpty();
    }

    [Fact]
    public async Task CreateOrderFromCartAsync_Should_Throw_When_Stock_Is_Not_Enough()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var customer = OrderFlowTestDataBuilder.CreateCustomer();
        var category = OrderFlowTestDataBuilder.CreateCategory();
        var product = OrderFlowTestDataBuilder.CreateProduct(
            category.Id,
            "Low Stock Mouse",
            $"MOU-{Guid.NewGuid():N}"[..12],
            100000m,
            stockQuantity: 1);
        var cart = OrderFlowTestDataBuilder.CreateCartWithItem(customer.Id, product, quantity: 2);
        await OrderFlowTestDataBuilder.SaveAsync(database.DbContext, customer, category, product, cart);
        var scheduler = new NoOpBackgroundJobScheduler();
        var service = CreateOrderService(database, scheduler);

        var action = async () => await service.CreateOrderFromCartAsync(
            customer.Id,
            OrderFlowTestDataBuilder.CreateOrderRequest());

        await action.Should().ThrowAsync<ValidationAppException>()
            .WithMessage("Product 'Low Stock Mouse' does not have enough stock.");
        scheduler.EnqueuedOrderIds.Should().BeEmpty();
        database.DbContext.Orders.Should().BeEmpty();
    }

    [Fact]
    public async Task CreateOrderFromCartAsync_Should_Throw_When_Coupon_Is_Expired()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var now = DateTimeOffset.UtcNow;
        var customer = OrderFlowTestDataBuilder.CreateCustomer();
        var category = OrderFlowTestDataBuilder.CreateCategory();
        var product = OrderFlowTestDataBuilder.CreateProduct(
            category.Id,
            "Coupon Product",
            $"COU-{Guid.NewGuid():N}"[..12],
            200000m,
            stockQuantity: 5);
        var cart = OrderFlowTestDataBuilder.CreateCartWithItem(customer.Id, product, quantity: 1);
        var expiredCoupon = OrderFlowTestDataBuilder.CreateCoupon(
            "OLD10",
            now.AddDays(-10),
            now.AddDays(-1));
        await OrderFlowTestDataBuilder.SaveAsync(database.DbContext, customer, category, product, cart, expiredCoupon);
        var scheduler = new NoOpBackgroundJobScheduler();
        var service = CreateOrderService(database, scheduler);

        var action = async () => await service.CreateOrderFromCartAsync(
            customer.Id,
            OrderFlowTestDataBuilder.CreateOrderRequest(expiredCoupon.Code));

        await action.Should().ThrowAsync<DomainException>()
            .WithMessage("Coupon is expired.");
        scheduler.EnqueuedOrderIds.Should().BeEmpty();
        database.DbContext.Orders.Should().BeEmpty();
    }

    [Fact]
    public async Task GetMyOrderByIdAsync_Should_Not_Return_Other_Customers_Order()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var owner = OrderFlowTestDataBuilder.CreateCustomer();
        var otherCustomer = OrderFlowTestDataBuilder.CreateCustomer();
        var category = OrderFlowTestDataBuilder.CreateCategory();
        var product = OrderFlowTestDataBuilder.CreateProduct(
            category.Id,
            "Private Product",
            $"PRI-{Guid.NewGuid():N}"[..12],
            120000m,
            stockQuantity: 5);
        var cart = OrderFlowTestDataBuilder.CreateCartWithItem(owner.Id, product, quantity: 1);
        await OrderFlowTestDataBuilder.SaveAsync(database.DbContext, owner, otherCustomer, category, product, cart);
        var service = CreateOrderService(database, new NoOpBackgroundJobScheduler());
        var order = await service.CreateOrderFromCartAsync(
            owner.Id,
            OrderFlowTestDataBuilder.CreateOrderRequest());

        var action = async () => await service.GetMyOrderByIdAsync(otherCustomer.Id, order.Id);

        await action.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Order was not found.");
    }

    [Fact]
    public async Task CreateOrderFromCartAsync_Should_Calculate_Total_Amount_Correctly()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var customer = OrderFlowTestDataBuilder.CreateCustomer();
        var category = OrderFlowTestDataBuilder.CreateCategory();
        var keyboard = OrderFlowTestDataBuilder.CreateProduct(
            category.Id,
            "Keyboard Total",
            $"KBT-{Guid.NewGuid():N}"[..12],
            150000m,
            stockQuantity: 10);
        var mouse = OrderFlowTestDataBuilder.CreateProduct(
            category.Id,
            "Mouse Total",
            $"MST-{Guid.NewGuid():N}"[..12],
            90000m,
            stockQuantity: 10);
        var cart = OrderFlowTestDataBuilder.CreateCartWithItem(customer.Id, keyboard, quantity: 2);
        cart.AddItem(mouse.Id, mouse.Name, mouse.Price, quantity: 3);
        await OrderFlowTestDataBuilder.SaveAsync(database.DbContext, customer, category, keyboard, mouse, cart);
        var service = CreateOrderService(database, new NoOpBackgroundJobScheduler());

        var result = await service.CreateOrderFromCartAsync(
            customer.Id,
            OrderFlowTestDataBuilder.CreateOrderRequest());

        result.TotalAmount.Should().Be(570000m);
        result.DiscountAmount.Should().Be(0m);
        result.FinalAmount.Should().Be(570000m);
    }

    private static OrderService CreateOrderService(
        SqliteTestDatabase database,
        NoOpBackgroundJobScheduler scheduler)
    {
        return new OrderService(
            new OrderRepository(database.DbContext),
            new CouponRepository(database.DbContext),
            scheduler);
    }
}
