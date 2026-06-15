namespace OrderFlow.Application.DTOs.Products;

public sealed record ProductResponse(
    Guid Id,
    Guid CategoryId,
    string Name,
    string Sku,
    string? Description,
    decimal Price,
    int StockQuantity,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);
