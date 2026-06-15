using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.Dashboard;
using OrderFlow.Domain.Enums;

namespace OrderFlow.Application.Common.Interfaces;

public interface IDashboardRepository
{
    Task<DashboardSummaryData> GetSummaryAsync(
        int lowStockThreshold,
        IReadOnlyCollection<OrderStatus> revenueStatuses,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyDictionary<OrderStatus, int>> GetOrdersByStatusAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<TopSellingProductResponse>> GetTopSellingProductsAsync(
        int top,
        IReadOnlyCollection<OrderStatus> revenueStatuses,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<RevenueByDayResponse>> GetRevenueByDayAsync(
        DateOnly fromDate,
        DateOnly toDate,
        IReadOnlyCollection<OrderStatus> revenueStatuses,
        CancellationToken cancellationToken = default);
}
