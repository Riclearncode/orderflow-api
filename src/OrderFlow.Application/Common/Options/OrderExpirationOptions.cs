namespace OrderFlow.Application.Common.Options;

public sealed class OrderExpirationOptions
{
    public const string SectionName = "OrderExpiration";

    public int PendingOrderExpirationMinutes { get; init; } = 30;
    public int BatchSize { get; init; } = 50;
}
