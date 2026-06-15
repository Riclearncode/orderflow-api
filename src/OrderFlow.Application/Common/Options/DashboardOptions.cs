namespace OrderFlow.Application.Common.Options;

public sealed class DashboardOptions
{
    public const string SectionName = "Dashboard";

    public int LowStockThreshold { get; init; } = 5;
    public int DefaultTopSellingProducts { get; init; } = 5;
}
