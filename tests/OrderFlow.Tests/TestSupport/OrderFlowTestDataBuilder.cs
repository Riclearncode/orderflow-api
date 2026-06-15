using OrderFlow.Application.DTOs.Orders;
using OrderFlow.Domain.Entities;
using OrderFlow.Domain.Enums;
using OrderFlow.Infrastructure.Persistence;

namespace OrderFlow.Tests.TestSupport;

internal static class OrderFlowTestDataBuilder
{
    public static User CreateCustomer(string? email = null)
    {
        return new User(
            email ?? $"customer-{Guid.NewGuid():N}@test.local",
            "hashed-password",
            "Test Customer",
            UserRole.Customer);
    }

    public static Category CreateCategory()
    {
        return new Category($"Category {Guid.NewGuid():N}");
    }

    public static Product CreateProduct(
        Guid categoryId,
        string name,
        string sku,
        decimal price,
        int stockQuantity)
    {
        return new Product(
            categoryId,
            name,
            sku,
            price,
            stockQuantity,
            "Test product");
    }

    public static Cart CreateCartWithItem(
        Guid userId,
        Product product,
        int quantity)
    {
        var cart = new Cart(userId);
        cart.AddItem(product.Id, product.Name, product.Price, quantity);

        return cart;
    }

    public static Coupon CreateCoupon(
        string code,
        DateTimeOffset startDate,
        DateTimeOffset endDate)
    {
        return new Coupon(
            code,
            DiscountType.Percentage,
            10m,
            startDate,
            endDate,
            usageLimit: 10,
            minimumOrderAmount: 1m);
    }

    public static CreateOrderRequest CreateOrderRequest(string? couponCode = null)
    {
        return new CreateOrderRequest(
            "Nguyen Van A",
            "0900000000",
            "123 Nguyen Trai",
            "Ward 1",
            "District 1",
            "Ho Chi Minh City",
            "Vietnam",
            couponCode);
    }

    public static async Task SaveAsync(
        AppDbContext dbContext,
        params object[] entities)
    {
        await dbContext.AddRangeAsync(entities);
        await dbContext.SaveChangesAsync();
    }
}
