namespace OrderFlow.Application.DTOs.Dashboard;

public sealed record TopSellingProductResponse(
    Guid ProductId,
    string ProductName,
    string ProductSku,
    int TotalQuantitySold,
    decimal TotalRevenue);
