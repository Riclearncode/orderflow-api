namespace OrderFlow.Application.DTOs.Inventory;

public sealed record InventoryTransactionResponse(
    Guid Id,
    Guid ProductId,
    Guid? CreatedByUserId,
    string Type,
    int QuantityChange,
    int StockBefore,
    int StockAfter,
    string? Reason,
    DateTimeOffset CreatedAt);
