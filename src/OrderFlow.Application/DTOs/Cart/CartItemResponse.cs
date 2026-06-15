namespace OrderFlow.Application.DTOs.Cart;

public sealed record CartItemResponse(
    Guid ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity,
    int StockQuantity,
    decimal TotalPrice);
