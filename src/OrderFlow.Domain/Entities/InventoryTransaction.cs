using OrderFlow.Domain.Common;
using OrderFlow.Domain.Enums;
using OrderFlow.Domain.Exceptions;

namespace OrderFlow.Domain.Entities;

public sealed class InventoryTransaction : BaseEntity
{
    public Guid ProductId { get; private set; }
    public Guid? CreatedByUserId { get; private set; }
    public InventoryTransactionType Type { get; private set; }
    public int QuantityChange { get; private set; }
    public int StockBefore { get; private set; }
    public int StockAfter { get; private set; }
    public string? Reason { get; private set; }

    private InventoryTransaction()
    {
    }

    public InventoryTransaction(
        Guid productId,
        InventoryTransactionType type,
        int quantityChange,
        int stockBefore,
        int stockAfter,
        Guid? createdByUserId = null,
        string? reason = null)
    {
        ProductId = Guard.NotEmpty(productId, nameof(productId));
        Type = type;
        QuantityChange = quantityChange;
        StockBefore = Guard.NonNegative(stockBefore, nameof(stockBefore));
        StockAfter = Guard.NonNegative(stockAfter, nameof(stockAfter));
        CreatedByUserId = createdByUserId;
        Reason = reason?.Trim();

        if (StockBefore + QuantityChange != StockAfter)
        {
            throw new DomainException("Inventory transaction stock calculation is invalid.");
        }
    }
}
