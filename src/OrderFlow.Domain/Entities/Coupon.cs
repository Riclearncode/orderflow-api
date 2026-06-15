using OrderFlow.Domain.Common;
using OrderFlow.Domain.Enums;
using OrderFlow.Domain.Exceptions;
using OrderFlow.Domain.ValueObjects;

namespace OrderFlow.Domain.Entities;

public sealed class Coupon : AuditableEntity
{
    public string Code { get; private set; } = string.Empty;
    public DiscountType DiscountType { get; private set; }
    public decimal DiscountValue { get; private set; }
    public DateTimeOffset StartDate { get; private set; }
    public DateTimeOffset EndDate { get; private set; }
    public int UsageLimit { get; private set; }
    public int UsedCount { get; private set; }
    public decimal MinimumOrderAmount { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Coupon()
    {
    }

    public Coupon(
        string code,
        DiscountType discountType,
        decimal discountValue,
        DateTimeOffset startDate,
        DateTimeOffset endDate,
        int usageLimit,
        decimal minimumOrderAmount)
    {
        Code = NormalizeCode(code);
        DiscountType = discountType;
        DiscountValue = ValidateDiscount(discountType, discountValue);
        SetValidityWindow(startDate, endDate);
        UsageLimit = Guard.Positive(usageLimit, nameof(usageLimit));
        MinimumOrderAmount = Money.Round(Guard.NonNegative(minimumOrderAmount, nameof(minimumOrderAmount)));
    }

    public void Update(
        string code,
        DiscountType discountType,
        decimal discountValue,
        DateTimeOffset startDate,
        DateTimeOffset endDate,
        int usageLimit,
        decimal minimumOrderAmount,
        bool isActive)
    {
        var validatedUsageLimit = Guard.Positive(usageLimit, nameof(usageLimit));
        if (validatedUsageLimit < UsedCount)
        {
            throw new DomainException("Coupon usage limit cannot be lower than used count.");
        }

        Code = NormalizeCode(code);
        DiscountType = discountType;
        DiscountValue = ValidateDiscount(discountType, discountValue);
        SetValidityWindow(startDate, endDate);
        UsageLimit = validatedUsageLimit;
        MinimumOrderAmount = Money.Round(Guard.NonNegative(minimumOrderAmount, nameof(minimumOrderAmount)));
        IsActive = isActive;
        MarkUpdated();
    }

    public bool CanApply(decimal orderAmount, DateTimeOffset appliedAt)
    {
        return IsActive
            && appliedAt >= StartDate
            && appliedAt <= EndDate
            && UsedCount < UsageLimit
            && orderAmount >= MinimumOrderAmount;
    }

    public decimal CalculateDiscount(decimal orderAmount, DateTimeOffset appliedAt)
    {
        ValidateCanApply(orderAmount, appliedAt);

        if (DiscountType == DiscountType.FixedAmount && DiscountValue > orderAmount)
        {
            throw new DomainException("Fixed discount cannot exceed order amount.");
        }

        var discountAmount = DiscountType == DiscountType.Percentage
            ? orderAmount * DiscountValue / 100m
            : DiscountValue;

        return Money.Round(discountAmount);
    }

    public void Redeem(decimal orderAmount, DateTimeOffset redeemedAt)
    {
        ValidateCanApply(orderAmount, redeemedAt);
        UsedCount++;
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

    public override void SoftDelete()
    {
        Deactivate();
        base.SoftDelete();
    }

    private void ValidateCanApply(decimal orderAmount, DateTimeOffset appliedAt)
    {
        Guard.NonNegative(orderAmount, nameof(orderAmount));

        if (!IsActive)
        {
            throw new DomainException("Coupon is inactive.");
        }

        if (appliedAt < StartDate)
        {
            throw new DomainException("Coupon is not started.");
        }

        if (appliedAt > EndDate)
        {
            throw new DomainException("Coupon is expired.");
        }

        if (UsedCount >= UsageLimit)
        {
            throw new DomainException("Coupon usage limit has been reached.");
        }

        if (orderAmount < MinimumOrderAmount)
        {
            throw new DomainException("Order amount does not meet coupon minimum.");
        }
    }

    private void SetValidityWindow(DateTimeOffset startDate, DateTimeOffset endDate)
    {
        if (endDate <= startDate)
        {
            throw new DomainException("Coupon end date must be after start date.");
        }

        StartDate = startDate;
        EndDate = endDate;
    }

    private static decimal ValidateDiscount(DiscountType discountType, decimal discountValue)
    {
        if (!Enum.IsDefined(discountType))
        {
            throw new DomainException("Discount type is invalid.");
        }

        var normalizedDiscount = Money.Round(Guard.Positive(discountValue, nameof(discountValue)));
        if (discountType == DiscountType.Percentage && normalizedDiscount > 100m)
        {
            throw new DomainException("Percentage discount cannot exceed 100.");
        }

        return normalizedDiscount;
    }

    private static string NormalizeCode(string code)
    {
        return Guard.RequiredString(code, nameof(code), 50).ToUpperInvariant();
    }
}
