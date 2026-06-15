using OrderFlow.Application.DTOs.Inventory;

namespace OrderFlow.Application.Services.Interfaces;

public interface IInventoryService
{
    Task<InventoryTransactionResponse> IncreaseStockAsync(
        Guid productId,
        IncreaseStockRequest request,
        Guid? performedByUserId,
        CancellationToken cancellationToken = default);

    Task<InventoryTransactionResponse> AdjustStockAsync(
        Guid productId,
        AdjustStockRequest request,
        Guid? performedByUserId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<InventoryTransactionResponse>> GetTransactionsAsync(
        Guid productId,
        CancellationToken cancellationToken = default);
}
