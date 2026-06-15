using OrderFlow.Domain.Entities;

namespace OrderFlow.Application.Common.Interfaces;

public interface IBackgroundJobRepository
{
    Task<Order?> GetOrderByIdWithItemsAsync(
        Guid orderId,
        bool asNoTracking,
        CancellationToken cancellationToken = default);

    Task<User?> GetUserByIdAsync(
        Guid userId,
        bool asNoTracking,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<Order>> GetExpiredPendingOrdersAsync(
        DateTimeOffset expiresBefore,
        int batchSize,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyDictionary<Guid, Product>> GetTrackedProductsByIdsAsync(
        IEnumerable<Guid> productIds,
        CancellationToken cancellationToken = default);

    Task AddInventoryTransactionAsync(
        InventoryTransaction transaction,
        CancellationToken cancellationToken = default);

    Task AddNotificationLogAsync(
        NotificationLog notificationLog,
        CancellationToken cancellationToken = default);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<Task<TResult>> operation,
        CancellationToken cancellationToken = default);
}
