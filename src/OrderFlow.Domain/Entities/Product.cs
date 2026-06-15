using OrderFlow.Domain.Common;
using OrderFlow.Domain.Exceptions;
using OrderFlow.Domain.ValueObjects;

namespace OrderFlow.Domain.Entities;

public sealed class Product : AuditableEntity
{
    public Guid CategoryId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Sku { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Product()
    {
    }

    public Product(
        Guid categoryId,
        string name,
        string sku,
        decimal price,
        int stockQuantity,
        string? description = null)
    {
        CategoryId = Guard.NotEmpty(categoryId, nameof(categoryId));
        Name = Guard.RequiredString(name, nameof(name), 200);
        Sku = Guard.RequiredString(sku, nameof(sku), 80).ToUpperInvariant();
        Price = Money.Round(Guard.Positive(price, nameof(price)));
        StockQuantity = Guard.NonNegative(stockQuantity, nameof(stockQuantity));
        Description = description?.Trim();
    }

    public void UpdateDetails(
        Guid categoryId,
        string name,
        string sku,
        decimal price,
        string? description)
    {
        CategoryId = Guard.NotEmpty(categoryId, nameof(categoryId));
        Name = Guard.RequiredString(name, nameof(name), 200);
        Sku = Guard.RequiredString(sku, nameof(sku), 80).ToUpperInvariant();
        Price = Money.Round(Guard.Positive(price, nameof(price)));
        Description = description?.Trim();
        MarkUpdated();
    }

    public void IncreaseStock(int quantity)
    {
        Guard.Positive(quantity, nameof(quantity));
        StockQuantity += quantity;
        MarkUpdated();
    }

    public void DecreaseStock(int quantity)
    {
        Guard.Positive(quantity, nameof(quantity));
        if (StockQuantity < quantity)
        {
            throw new DomainException("Product stock is not enough.");
        }

        StockQuantity -= quantity;
        MarkUpdated();
    }

    public void AdjustStock(int newQuantity)
    {
        StockQuantity = Guard.NonNegative(newQuantity, nameof(newQuantity));
        MarkUpdated();
    }

    public void Activate()
    {
        IsActive = true;
        MarkUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        MarkUpdated();
    }
}
