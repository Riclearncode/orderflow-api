namespace OrderFlow.Application.DTOs.Dashboard;

public sealed record DashboardSummaryResponse(
    int TotalOrders,
    decimal TotalRevenue,
    int CustomerCount,
    int ActiveProductCount,
    int LowStockProductCount);
