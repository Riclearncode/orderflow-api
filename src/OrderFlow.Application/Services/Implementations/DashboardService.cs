using Microsoft.Extensions.Options;
using OrderFlow.Application.Common.Exceptions;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Application.Common.Options;
using OrderFlow.Application.DTOs.Dashboard;
using OrderFlow.Application.Services.Interfaces;
using OrderFlow.Domain.Enums;

namespace OrderFlow.Application.Services.Implementations;

public sealed class DashboardService : IDashboardService
{
    private static readonly OrderStatus[] RevenueStatuses =
    {
        OrderStatus.Paid,
        OrderStatus.Processing,
        OrderStatus.Shipping,
        OrderStatus.Completed
    };

    private readonly IDashboardRepository _dashboardRepository;
    private readonly DashboardOptions _options;

    public DashboardService(
        IDashboardRepository dashboardRepository,
        IOptions<DashboardOptions> options)
    {
        _dashboardRepository = dashboardRepository;
        _options = options.Value;
    }

    public async Task<DashboardSummaryResponse> GetSummaryAsync(
        CancellationToken cancellationToken = default)
    {
        var lowStockThreshold = Math.Max(0, _options.LowStockThreshold);
        var summary = await _dashboardRepository.GetSummaryAsync(
            lowStockThreshold,
            RevenueStatuses,
            cancellationToken);

        return new DashboardSummaryResponse(
            summary.TotalOrders,
            summary.TotalRevenue,
            summary.CustomerCount,
            summary.ActiveProductCount,
            summary.LowStockProductCount);
    }

    public async Task<IReadOnlyCollection<OrdersByStatusResponse>> GetOrdersByStatusAsync(
        CancellationToken cancellationToken = default)
    {
        var counts = await _dashboardRepository.GetOrdersByStatusAsync(cancellationToken);

        return Enum.GetValues<OrderStatus>()
            .Select(status => new OrdersByStatusResponse(
                status.ToString(),
                counts.GetValueOrDefault(status)))
            .ToArray();
    }

    public Task<IReadOnlyCollection<TopSellingProductResponse>> GetTopSellingProductsAsync(
        int? top,
        CancellationToken cancellationToken = default)
    {
        var normalizedTop = top.GetValueOrDefault(_options.DefaultTopSellingProducts);
        if (normalizedTop <= 0)
        {
            throw new ValidationAppException("Top must be greater than zero.");
        }

        normalizedTop = Math.Min(normalizedTop, 50);

        return _dashboardRepository.GetTopSellingProductsAsync(
            normalizedTop,
            RevenueStatuses,
            cancellationToken);
    }

    public async Task<IReadOnlyCollection<RevenueByDayResponse>> GetRevenueByDayAsync(
        DateOnly? fromDate,
        DateOnly? toDate,
        CancellationToken cancellationToken = default)
    {
        var (normalizedFromDate, normalizedToDate) = NormalizeRevenueDateRange(fromDate, toDate);

        var revenueRows = await _dashboardRepository.GetRevenueByDayAsync(
            normalizedFromDate,
            normalizedToDate,
            RevenueStatuses,
            cancellationToken);

        var revenueByDate = revenueRows.ToDictionary(item => item.Date, item => item.Revenue);
        var result = new List<RevenueByDayResponse>();

        for (var date = normalizedFromDate; date <= normalizedToDate; date = date.AddDays(1))
        {
            result.Add(new RevenueByDayResponse(
                date,
                revenueByDate.GetValueOrDefault(date)));
        }

        return result;
    }

    private static (DateOnly FromDate, DateOnly ToDate) NormalizeRevenueDateRange(
        DateOnly? fromDate,
        DateOnly? toDate)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var normalizedToDate = toDate ?? today;
        var normalizedFromDate = fromDate ?? normalizedToDate.AddDays(-29);

        if (normalizedFromDate > normalizedToDate)
        {
            throw new ValidationAppException("FromDate cannot be later than ToDate.");
        }

        if (normalizedToDate.DayNumber - normalizedFromDate.DayNumber > 366)
        {
            throw new ValidationAppException("Revenue date range cannot exceed 366 days.");
        }

        return (normalizedFromDate, normalizedToDate);
    }
}
