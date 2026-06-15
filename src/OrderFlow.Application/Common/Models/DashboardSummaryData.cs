namespace OrderFlow.Application.Common.Models;

public sealed record DashboardSummaryData(
    int TotalOrders,
    decimal TotalRevenue,
    int CustomerCount,
    int ActiveProductCount,
    int LowStockProductCount);
