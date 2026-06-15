namespace OrderFlow.Application.DTOs.Inventory;

public sealed record AdjustStockRequest(
    int NewQuantity,
    string Reason);
