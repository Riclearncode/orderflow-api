using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.Orders;
using OrderFlow.Domain.Entities;
using OrderFlow.Infrastructure.Persistence;

namespace OrderFlow.Infrastructure.Repositories;

public sealed class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _dbContext;

    public OrderRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Cart?> GetCartByUserIdWithItemsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Carts
            .Include(cart => cart.Items)
            .FirstOrDefaultAsync(
                cart => cart.UserId == userId && !cart.IsDeleted,
                cancellationToken);
    }

    public async Task<IReadOnlyDictionary<Guid, Product>> GetTrackedProductsByIdsAsync(
        IEnumerable<Guid> productIds,
        CancellationToken cancellationToken = default)
    {
        var ids = productIds.Distinct().ToArray();

        if (ids.Length == 0)
        {
            return new Dictionary<Guid, Product>();
        }

        return await _dbContext.Products
            .Where(product => ids.Contains(product.Id) && !product.IsDeleted)
            .ToDictionaryAsync(product => product.Id, cancellationToken);
    }

    public Task<Order?> GetOrderByIdWithItemsAsync(
        Guid orderId,
        bool asNoTracking,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Orders
            .Include(order => order.Items)
            .Where(order => !order.IsDeleted);

        if (asNoTracking)
        {
            query = query.AsNoTracking();
        }

        return query.FirstOrDefaultAsync(order => order.Id == orderId, cancellationToken);
    }

    public async Task<PagedResult<Order>> GetOrdersByUserIdAsync(
        Guid userId,
        OrderQueryParameters queryParameters,
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = BaseOrderQuery()
            .Where(order => order.UserId == userId);

        query = ApplyFilters(query, queryParameters);

        return await ToPagedResultAsync(query, pageIndex, pageSize, cancellationToken);
    }

    public async Task<PagedResult<Order>> GetOrdersAsync(
        OrderQueryParameters queryParameters,
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = ApplyFilters(BaseOrderQuery(), queryParameters);

        return await ToPagedResultAsync(query, pageIndex, pageSize, cancellationToken);
    }

    public async Task AddOrderAsync(Order order, CancellationToken cancellationToken = default)
    {
        await _dbContext.Orders.AddAsync(order, cancellationToken);
    }

    public async Task AddInventoryTransactionAsync(
        InventoryTransaction transaction,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.InventoryTransactions.AddAsync(transaction, cancellationToken);
    }

    public void RemoveCartItems(IEnumerable<CartItem> cartItems)
    {
        _dbContext.CartItems.RemoveRange(cartItems);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<Task<TResult>> operation,
        CancellationToken cancellationToken = default)
    {
        var executionStrategy = _dbContext.Database.CreateExecutionStrategy();

        return await executionStrategy.ExecuteAsync(async () =>
        {
            await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var result = await operation();
                await transaction.CommitAsync(cancellationToken);
                return result;
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        });
    }

    private IQueryable<Order> BaseOrderQuery()
    {
        return _dbContext.Orders
            .AsNoTracking()
            .Include(order => order.Items)
            .Where(order => !order.IsDeleted)
            .OrderByDescending(order => order.CreatedAt);
    }

    private static IQueryable<Order> ApplyFilters(
        IQueryable<Order> query,
        OrderQueryParameters queryParameters)
    {
        if (queryParameters.Status.HasValue)
        {
            query = query.Where(order => order.Status == queryParameters.Status.Value);
        }

        return query;
    }

    private static async Task<PagedResult<Order>> ToPagedResultAsync(
        IQueryable<Order> query,
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return PagedResult<Order>.Create(items, pageIndex, pageSize, totalCount);
    }
}
