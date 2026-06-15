using OrderFlow.Application.DTOs.Dashboard;

namespace OrderFlow.Application.Services.Interfaces;

public interface IDashboardService
{
    Task<DashboardSummaryResponse> GetSummaryAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<OrdersByStatusResponse>> GetOrdersByStatusAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<TopSellingProductResponse>> GetTopSellingProductsAsync(
        int? top,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<RevenueByDayResponse>> GetRevenueByDayAsync(
        DateOnly? fromDate,
        DateOnly? toDate,
        CancellationToken cancellationToken = default);
}
