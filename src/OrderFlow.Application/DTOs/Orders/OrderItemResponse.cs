namespace OrderFlow.Application.DTOs.Orders;

public sealed record OrderItemResponse(
    Guid ProductId,
    string ProductName,
    string ProductSku,
    decimal UnitPrice,
    int Quantity,
    decimal TotalPrice);
