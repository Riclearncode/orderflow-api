using OrderFlow.Domain.Common;
using OrderFlow.Domain.Exceptions;

namespace OrderFlow.Domain.ValueObjects;

public sealed class Money : IEquatable<Money>
{
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = "VND";

    private Money()
    {
    }

    public Money(decimal amount, string currency = "VND")
    {
        Amount = Round(Guard.NonNegative(amount, nameof(amount)));
        Currency = Guard.RequiredString(currency, nameof(currency), 3).ToUpperInvariant();
    }

    public static Money Zero(string currency = "VND")
    {
        return new Money(0m, currency);
    }

    public static decimal Round(decimal amount)
    {
        return Math.Round(amount, 2, MidpointRounding.AwayFromZero);
    }

    public Money Add(Money other)
    {
        EnsureSameCurrency(other);
        return new Money(Amount + other.Amount, Currency);
    }

    public Money Subtract(Money other)
    {
        EnsureSameCurrency(other);
        return new Money(Amount - other.Amount, Currency);
    }

    public Money Multiply(int quantity)
    {
        Guard.Positive(quantity, nameof(quantity));
        return new Money(Amount * quantity, Currency);
    }

    public bool Equals(Money? other)
    {
        return other is not null
            && Amount == other.Amount
            && Currency == other.Currency;
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as Money);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Amount, Currency);
    }

    public override string ToString()
    {
        return $"{Amount:0.##} {Currency}";
    }

    private void EnsureSameCurrency(Money other)
    {
        if (Currency != other.Currency)
        {
            throw new DomainException("Money currency must match.");
        }
    }
}
