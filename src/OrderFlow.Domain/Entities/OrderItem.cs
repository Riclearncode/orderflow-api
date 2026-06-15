using OrderFlow.Domain.Common;
using OrderFlow.Domain.ValueObjects;

namespace OrderFlow.Domain.Entities;

public sealed class OrderItem : BaseEntity
{
    public Guid OrderId { get; private set; }
    public Guid ProductId { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public string ProductSku { get; private set; } = string.Empty;
    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }
    public decimal TotalPrice { get; private set; }

    private OrderItem()
    {
    }

    public OrderItem(Guid productId, string productName, string productSku, decimal unitPrice, int quantity)
    {
        ProductId = Guard.NotEmpty(productId, nameof(productId));
        ProductName = Guard.RequiredString(productName, nameof(productName), 200);
        ProductSku = Guard.RequiredString(productSku, nameof(productSku), 80).ToUpperInvariant();
        UnitPrice = Money.Round(Guard.Positive(unitPrice, nameof(unitPrice)));
        Quantity = Guard.Positive(quantity, nameof(quantity));
        TotalPrice = Money.Round(UnitPrice * Quantity);
    }

    internal void AttachToOrder(Guid orderId)
    {
        OrderId = Guard.NotEmpty(orderId, nameof(orderId));
    }
}
