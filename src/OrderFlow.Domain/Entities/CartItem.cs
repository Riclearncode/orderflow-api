using OrderFlow.Domain.Common;
using OrderFlow.Domain.ValueObjects;

namespace OrderFlow.Domain.Entities;

public sealed class CartItem : BaseEntity
{
    public Guid CartId { get; private set; }
    public Guid ProductId { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }
    public decimal LineTotal => Money.Round(UnitPrice * Quantity);

    private CartItem()
    {
    }

    public CartItem(Guid cartId, Guid productId, string productName, decimal unitPrice, int quantity)
    {
        CartId = Guard.NotEmpty(cartId, nameof(cartId));
        ProductId = Guard.NotEmpty(productId, nameof(productId));
        ProductName = Guard.RequiredString(productName, nameof(productName), 200);
        UnitPrice = Money.Round(Guard.Positive(unitPrice, nameof(unitPrice)));
        Quantity = Guard.Positive(quantity, nameof(quantity));
    }

    public void IncreaseQuantity(int quantity)
    {
        Quantity += Guard.Positive(quantity, nameof(quantity));
        MarkUpdated();
    }

    public void ChangeQuantity(int quantity)
    {
        Quantity = Guard.Positive(quantity, nameof(quantity));
        MarkUpdated();
    }
}
