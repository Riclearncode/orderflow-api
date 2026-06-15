namespace OrderFlow.Application.DTOs.Payments;

public sealed record PaymentResponse(
    Guid Id,
    Guid OrderId,
    decimal Amount,
    string Method,
    string Status,
    string? TransactionCode,
    string? FailureReason,
    DateTimeOffset CreatedAt,
    DateTimeOffset? CompletedAt);
