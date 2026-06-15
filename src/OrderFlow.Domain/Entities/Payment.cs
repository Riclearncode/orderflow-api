using OrderFlow.Domain.Common;
using OrderFlow.Domain.Enums;
using OrderFlow.Domain.Exceptions;
using OrderFlow.Domain.ValueObjects;

namespace OrderFlow.Domain.Entities;

public sealed class Payment : BaseEntity
{
    public Guid OrderId { get; private set; }
    public decimal Amount { get; private set; }
    public string Method { get; private set; } = "Simulation";
    public PaymentStatus Status { get; private set; } = PaymentStatus.Pending;
    public string? TransactionCode { get; private set; }
    public string? FailureReason { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }

    private Payment()
    {
    }

    public Payment(Guid orderId, decimal amount, string method = "Simulation")
    {
        OrderId = Guard.NotEmpty(orderId, nameof(orderId));
        Amount = Money.Round(Guard.Positive(amount, nameof(amount)));
        Method = Guard.RequiredString(method, nameof(method), 100);
    }

    public void MarkSuccess(string transactionCode)
    {
        EnsurePending();
        Status = PaymentStatus.Success;
        TransactionCode = Guard.RequiredString(transactionCode, nameof(transactionCode), 120);
        CompletedAt = DateTimeOffset.UtcNow;
        MarkUpdated();
    }

    public void MarkFailed(string reason)
    {
        EnsurePending();
        Status = PaymentStatus.Failed;
        FailureReason = Guard.RequiredString(reason, nameof(reason), 500);
        CompletedAt = DateTimeOffset.UtcNow;
        MarkUpdated();
    }

    private void EnsurePending()
    {
        if (Status != PaymentStatus.Pending)
        {
            throw new DomainException("Only pending payments can be completed.");
        }
    }
}
