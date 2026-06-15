namespace OrderFlow.Application.DTOs.Products;

public sealed record ProductUpdateRequest(
    Guid CategoryId,
    string Name,
    string Sku,
    string? Description,
    decimal Price,
    int StockQuantity,
    bool IsActive);
