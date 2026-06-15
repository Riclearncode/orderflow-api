using FluentAssertions;
using OrderFlow.Application.Common.Exceptions;
using OrderFlow.Application.DTOs.Payments;
using OrderFlow.Application.Services.Implementations;
using OrderFlow.Domain.Enums;
using OrderFlow.Infrastructure.Repositories;
using OrderFlow.Tests.TestSupport;

namespace OrderFlow.Tests.Application;

public sealed class PaymentServiceTests
{
    [Fact]
    public async Task SimulatePaymentAsync_Should_Throw_When_Order_Is_Cancelled()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var customer = OrderFlowTestDataBuilder.CreateCustomer();
        var category = OrderFlowTestDataBuilder.CreateCategory();
        var product = OrderFlowTestDataBuilder.CreateProduct(
            category.Id,
            "Cancelled Payment Product",
            $"PAY-{Guid.NewGuid():N}"[..12],
            150000m,
            stockQuantity: 5);
        var cart = OrderFlowTestDataBuilder.CreateCartWithItem(customer.Id, product, quantity: 1);
        await OrderFlowTestDataBuilder.SaveAsync(database.DbContext, customer, category, product, cart);
        var orderService = new OrderService(
            new OrderRepository(database.DbContext),
            new CouponRepository(database.DbContext),
            new NoOpBackgroundJobScheduler());
        var order = await orderService.CreateOrderFromCartAsync(
            customer.Id,
            OrderFlowTestDataBuilder.CreateOrderRequest());
        await orderService.CancelMyPendingOrderAsync(customer.Id, order.Id);
        var paymentService = new PaymentService(new PaymentRepository(database.DbContext));

        var action = async () => await paymentService.SimulatePaymentAsync(
            order.Id,
            new SimulatePaymentRequest("success"),
            customer.Id);

        await action.Should().ThrowAsync<ValidationAppException>()
            .WithMessage("Only pending orders can be paid.");
        var cancelledOrder = await database.DbContext.Orders.FindAsync(order.Id);
        cancelledOrder!.Status.Should().Be(OrderStatus.Cancelled);
    }
}
