using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.Dashboard;
using OrderFlow.Domain.Enums;
using OrderFlow.Infrastructure.Persistence;

namespace OrderFlow.Infrastructure.Repositories;

public sealed class DashboardRepository : IDashboardRepository
{
    private readonly AppDbContext _dbContext;

    public DashboardRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<DashboardSummaryData> GetSummaryAsync(
        int lowStockThreshold,
        IReadOnlyCollection<OrderStatus> revenueStatuses,
        CancellationToken cancellationToken = default)
    {
        var totalOrders = await _dbContext.Orders
            .AsNoTracking()
            .CountAsync(order => !order.IsDeleted, cancellationToken);

        var totalRevenue = await _dbContext.Orders
            .AsNoTracking()
            .Where(order => !order.IsDeleted && revenueStatuses.Contains(order.Status))
            .Select(order => (decimal?)order.FinalAmount)
            .SumAsync(cancellationToken) ?? 0m;

        var customerCount = await _dbContext.Users
            .AsNoTracking()
            .CountAsync(user =>
                !user.IsDeleted
                && user.IsActive
                && user.Role == UserRole.Customer,
                cancellationToken);

        var activeProductCount = await _dbContext.Products
            .AsNoTracking()
            .CountAsync(product =>
                !product.IsDeleted
                && product.IsActive,
                cancellationToken);

        var lowStockProductCount = await _dbContext.Products
            .AsNoTracking()
            .CountAsync(product =>
                !product.IsDeleted
                && product.IsActive
                && product.StockQuantity <= lowStockThreshold,
                cancellationToken);

        return new DashboardSummaryData(
            totalOrders,
            totalRevenue,
            customerCount,
            activeProductCount,
            lowStockProductCount);
    }

    public async Task<IReadOnlyDictionary<OrderStatus, int>> GetOrdersByStatusAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Orders
            .AsNoTracking()
            .Where(order => !order.IsDeleted)
            .GroupBy(order => order.Status)
            .Select(group => new
            {
                Status = group.Key,
                Count = group.Count()
            })
            .ToDictionaryAsync(
                item => item.Status,
                item => item.Count,
                cancellationToken);
    }

    public async Task<IReadOnlyCollection<TopSellingProductResponse>> GetTopSellingProductsAsync(
        int top,
        IReadOnlyCollection<OrderStatus> revenueStatuses,
        CancellationToken cancellationToken = default)
    {
        var query =
            from item in _dbContext.OrderItems.AsNoTracking()
            join order in _dbContext.Orders.AsNoTracking()
                on item.OrderId equals order.Id
            where !order.IsDeleted && revenueStatuses.Contains(order.Status)
            group item by new
            {
                item.ProductId,
                item.ProductName,
                item.ProductSku
            }
            into groupItem
            select new TopSellingProductResponse(
                groupItem.Key.ProductId,
                groupItem.Key.ProductName,
                groupItem.Key.ProductSku,
                groupItem.Sum(item => item.Quantity),
                groupItem.Sum(item => item.TotalPrice));

        return await query
            .OrderByDescending(item => item.TotalQuantitySold)
            .ThenByDescending(item => item.TotalRevenue)
            .Take(top)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<RevenueByDayResponse>> GetRevenueByDayAsync(
        DateOnly fromDate,
        DateOnly toDate,
        IReadOnlyCollection<OrderStatus> revenueStatuses,
        CancellationToken cancellationToken = default)
    {
        var fromDateTime = new DateTimeOffset(
            fromDate.ToDateTime(TimeOnly.MinValue),
            TimeSpan.Zero);
        var toDateExclusive = new DateTimeOffset(
            toDate.AddDays(1).ToDateTime(TimeOnly.MinValue),
            TimeSpan.Zero);

        var rows = await _dbContext.Orders
            .AsNoTracking()
            .Where(order =>
                !order.IsDeleted
                && revenueStatuses.Contains(order.Status)
                && order.CreatedAt >= fromDateTime
                && order.CreatedAt < toDateExclusive)
            .GroupBy(order => new
            {
                order.CreatedAt.Year,
                order.CreatedAt.Month,
                order.CreatedAt.Day
            })
            .Select(group => new
            {
                group.Key.Year,
                group.Key.Month,
                group.Key.Day,
                Revenue = group.Sum(order => order.FinalAmount)
            })
            .OrderBy(item => item.Year)
            .ThenBy(item => item.Month)
            .ThenBy(item => item.Day)
            .ToListAsync(cancellationToken);

        return rows
            .Select(item => new RevenueByDayResponse(
                new DateOnly(item.Year, item.Month, item.Day),
                item.Revenue))
            .ToArray();
    }
}
