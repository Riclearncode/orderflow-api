using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.Orders;
using OrderFlow.Domain.Entities;

namespace OrderFlow.Application.Common.Interfaces;

public interface IOrderRepository
{
    Task<Cart?> GetCartByUserIdWithItemsAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyDictionary<Guid, Product>> GetTrackedProductsByIdsAsync(
        IEnumerable<Guid> productIds,
        CancellationToken cancellationToken = default);

    Task<Order?> GetOrderByIdWithItemsAsync(
        Guid orderId,
        bool asNoTracking,
        CancellationToken cancellationToken = default);

    Task<PagedResult<Order>> GetOrdersByUserIdAsync(
        Guid userId,
        OrderQueryParameters queryParameters,
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<PagedResult<Order>> GetOrdersAsync(
        OrderQueryParameters queryParameters,
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task AddOrderAsync(Order order, CancellationToken cancellationToken = default);

    Task AddInventoryTransactionAsync(
        InventoryTransaction transaction,
        CancellationToken cancellationToken = default);

    void RemoveCartItems(IEnumerable<CartItem> cartItems);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<Task<TResult>> operation,
        CancellationToken cancellationToken = default);
}
