using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Domain.Entities;
using OrderFlow.Domain.Enums;
using OrderFlow.Infrastructure.Persistence;

namespace OrderFlow.Infrastructure.Repositories;

public sealed class BackgroundJobRepository : IBackgroundJobRepository
{
    private readonly AppDbContext _dbContext;

    public BackgroundJobRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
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

    public Task<User?> GetUserByIdAsync(
        Guid userId,
        bool asNoTracking,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Users
            .Where(user => user.Id == userId && !user.IsDeleted);

        if (asNoTracking)
        {
            query = query.AsNoTracking();
        }

        return query.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<Order>> GetExpiredPendingOrdersAsync(
        DateTimeOffset expiresBefore,
        int batchSize,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Orders
            .AsNoTracking()
            .Include(order => order.Items)
            .Where(order =>
                !order.IsDeleted
                && order.Status == OrderStatus.Pending
                && order.CreatedAt <= expiresBefore)
            .OrderBy(order => order.CreatedAt)
            .Take(batchSize)
            .ToListAsync(cancellationToken);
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
            .Where(product => ids.Contains(product.Id))
            .ToDictionaryAsync(product => product.Id, cancellationToken);
    }

    public async Task AddInventoryTransactionAsync(
        InventoryTransaction transaction,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.InventoryTransactions.AddAsync(transaction, cancellationToken);
    }

    public async Task AddNotificationLogAsync(
        NotificationLog notificationLog,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.NotificationLogs.AddAsync(notificationLog, cancellationToken);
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
}
