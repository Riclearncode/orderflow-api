using OrderFlow.Domain.Entities;

namespace OrderFlow.Application.Common.Interfaces;

public interface IInventoryRepository
{
    Task<Product?> GetProductByIdAsync(Guid productId, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<InventoryTransaction>> GetTransactionsByProductIdAsync(
        Guid productId,
        CancellationToken cancellationToken = default);

    Task AddTransactionAsync(
        InventoryTransaction transaction,
        CancellationToken cancellationToken = default);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
