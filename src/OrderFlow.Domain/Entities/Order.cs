using OrderFlow.Domain.Common;
using OrderFlow.Domain.Enums;
using OrderFlow.Domain.Exceptions;
using OrderFlow.Domain.ValueObjects;

namespace OrderFlow.Domain.Entities;

public sealed class Order : AuditableEntity
{
    private static readonly IReadOnlyDictionary<OrderStatus, OrderStatus[]> AllowedTransitions =
        new Dictionary<OrderStatus, OrderStatus[]>
        {
            [OrderStatus.Pending] = new[] { OrderStatus.Paid, OrderStatus.Cancelled, OrderStatus.Failed },
            [OrderStatus.Paid] = new[] { OrderStatus.Processing },
            [OrderStatus.Processing] = new[] { OrderStatus.Shipping },
            [OrderStatus.Shipping] = new[] { OrderStatus.Completed },
            [OrderStatus.Completed] = Array.Empty<OrderStatus>(),
            [OrderStatus.Cancelled] = Array.Empty<OrderStatus>(),
            [OrderStatus.Failed] = Array.Empty<OrderStatus>()
        };

    private readonly List<OrderItem> _items = new();

    public Guid UserId { get; private set; }
    public string OrderNumber { get; private set; } = string.Empty;
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;
    public ShippingAddress? ShippingAddress { get; private set; }
    public Guid? CouponId { get; private set; }
    public decimal TotalAmount { get; private set; }
    public decimal DiscountAmount { get; private set; }
    public decimal FinalAmount { get; private set; }
    public string Currency { get; private set; } = "VND";
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    private Order()
    {
    }

    public Order(
        Guid userId,
        ShippingAddress shippingAddress,
        IEnumerable<OrderItem> items,
        string currency = "VND")
    {
        UserId = Guard.NotEmpty(userId, nameof(userId));
        ShippingAddress = shippingAddress;
        Currency = Guard.RequiredString(currency, nameof(currency), 3).ToUpperInvariant();
        OrderNumber = GenerateOrderNumber();

        AddItems(items);
        RecalculateTotals();
    }

    public void ApplyCoupon(Coupon coupon, DateTimeOffset appliedAt)
    {
        var discountAmount = coupon.CalculateDiscount(TotalAmount, appliedAt);
        CouponId = coupon.Id;
        RecalculateTotals(discountAmount);
        MarkUpdated();
    }

    public void ClearCoupon()
    {
        CouponId = null;
        RecalculateTotals();
        MarkUpdated();
    }

    public void MarkPaid()
    {
        UpdateStatus(OrderStatus.Paid);
    }

    public void UpdateStatus(OrderStatus newStatus)
    {
        if (Status == newStatus)
        {
            return;
        }

        if (!AllowedTransitions[Status].Contains(newStatus))
        {
            throw new DomainException($"Cannot change order status from {Status} to {newStatus}.");
        }

        Status = newStatus;
        MarkUpdated();
    }

    public void Cancel()
    {
        if (!CanBeCancelled())
        {
            throw new DomainException("Only pending orders can be cancelled.");
        }

        Status = OrderStatus.Cancelled;
        MarkUpdated();
    }

    public bool CanBeCancelled()
    {
        return Status is OrderStatus.Pending;
    }

    private void AddItems(IEnumerable<OrderItem> items)
    {
        var orderItems = items.ToList();
        if (orderItems.Count == 0)
        {
            throw new DomainException("Order must contain at least one item.");
        }

        foreach (var item in orderItems)
        {
            item.AttachToOrder(Id);
            _items.Add(item);
        }
    }

    private void RecalculateTotals(decimal discountAmount = 0m)
    {
        TotalAmount = Money.Round(_items.Sum(item => item.TotalPrice));
        DiscountAmount = Money.Round(Guard.NonNegative(discountAmount, nameof(discountAmount)));

        if (DiscountAmount > TotalAmount)
        {
            throw new DomainException("Discount cannot exceed order total.");
        }

        FinalAmount = Money.Round(TotalAmount - DiscountAmount);
    }

    private static string GenerateOrderNumber()
    {
        var suffix = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        return $"OF-{DateTimeOffset.UtcNow:yyyyMMddHHmmss}-{suffix}";
    }
}
