namespace OrderFlow.Application.DTOs.Inventory;

public sealed record IncreaseStockRequest(
    int Quantity,
    string Reason);
