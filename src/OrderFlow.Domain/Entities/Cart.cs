using OrderFlow.Domain.Common;

namespace OrderFlow.Domain.Entities;

public sealed class Cart : AuditableEntity
{
    private readonly List<CartItem> _items = new();

    public Guid UserId { get; private set; }
    public IReadOnlyCollection<CartItem> Items => _items.AsReadOnly();

    private Cart()
    {
    }

    public Cart(Guid userId)
    {
        UserId = Guard.NotEmpty(userId, nameof(userId));
    }

    public void AddItem(Guid productId, string productName, decimal unitPrice, int quantity)
    {
        var existingItem = _items.FirstOrDefault(item => item.ProductId == productId);
        if (existingItem is not null)
        {
            existingItem.IncreaseQuantity(quantity);
            MarkUpdated();
            return;
        }

        _items.Add(new CartItem(Id, productId, productName, unitPrice, quantity));
        MarkUpdated();
    }

    public void UpdateItemQuantity(Guid productId, int quantity)
    {
        var item = _items.FirstOrDefault(cartItem => cartItem.ProductId == productId);
        if (item is null)
        {
            return;
        }

        item.ChangeQuantity(quantity);
        MarkUpdated();
    }

    public void RemoveItem(Guid productId)
    {
        _items.RemoveAll(item => item.ProductId == productId);
        MarkUpdated();
    }

    public void Clear()
    {
        _items.Clear();
        MarkUpdated();
    }

    public decimal CalculateTotal()
    {
        return _items.Sum(item => item.LineTotal);
    }
}
