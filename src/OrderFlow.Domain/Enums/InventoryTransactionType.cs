namespace OrderFlow.Domain.Enums;

public enum InventoryTransactionType
{
    StockIn = 1,
    Adjustment = 2,
    Sale = 3,
    RestockFromCancellation = 4
}
