namespace OrderFlow.Application.DTOs.Products;

public sealed record ProductCreateRequest(
    Guid CategoryId,
    string Name,
    string Sku,
    string? Description,
    decimal Price,
    int StockQuantity);
