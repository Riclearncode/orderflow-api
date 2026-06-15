using OrderFlow.Application.Common.Exceptions;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Application.DTOs.Inventory;
using OrderFlow.Application.Services.Interfaces;
using OrderFlow.Domain.Entities;
using OrderFlow.Domain.Enums;

namespace OrderFlow.Application.Services.Implementations;

public sealed class InventoryService : IInventoryService
{
    private readonly IInventoryRepository _inventoryRepository;

    public InventoryService(IInventoryRepository inventoryRepository)
    {
        _inventoryRepository = inventoryRepository;
    }

    public async Task<InventoryTransactionResponse> IncreaseStockAsync(
        Guid productId,
        IncreaseStockRequest request,
        Guid? performedByUserId,
        CancellationToken cancellationToken = default)
    {
        ValidateProductId(productId);
        ValidateIncreaseRequest(request);

        var product = await GetExistingProductAsync(productId, cancellationToken);
        var stockBefore = product.StockQuantity;

        product.IncreaseStock(request.Quantity);

        var transaction = new InventoryTransaction(
            product.Id,
            InventoryTransactionType.StockIn,
            request.Quantity,
            stockBefore,
            product.StockQuantity,
            performedByUserId,
            request.Reason);

        await _inventoryRepository.AddTransactionAsync(transaction, cancellationToken);
        await _inventoryRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(transaction);
    }

    public async Task<InventoryTransactionResponse> AdjustStockAsync(
        Guid productId,
        AdjustStockRequest request,
        Guid? performedByUserId,
        CancellationToken cancellationToken = default)
    {
        ValidateProductId(productId);
        ValidateAdjustRequest(request);

        var product = await GetExistingProductAsync(productId, cancellationToken);
        var stockBefore = product.StockQuantity;
        var quantityChange = request.NewQuantity - stockBefore;

        product.AdjustStock(request.NewQuantity);

        var transaction = new InventoryTransaction(
            product.Id,
            InventoryTransactionType.Adjustment,
            quantityChange,
            stockBefore,
            product.StockQuantity,
            performedByUserId,
            request.Reason);

        await _inventoryRepository.AddTransactionAsync(transaction, cancellationToken);
        await _inventoryRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(transaction);
    }

    public async Task<IReadOnlyCollection<InventoryTransactionResponse>> GetTransactionsAsync(
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        ValidateProductId(productId);

        _ = await GetExistingProductAsync(productId, cancellationToken);

        var transactions = await _inventoryRepository.GetTransactionsByProductIdAsync(
            productId,
            cancellationToken);

        return transactions
            .Select(MapToResponse)
            .ToArray();
    }

    private async Task<Product> GetExistingProductAsync(
        Guid productId,
        CancellationToken cancellationToken)
    {
        var product = await _inventoryRepository.GetProductByIdAsync(productId, cancellationToken);
        if (product is null)
        {
            throw new NotFoundException("Product was not found.");
        }

        return product;
    }

    private static void ValidateProductId(Guid productId)
    {
        if (productId == Guid.Empty)
        {
            throw new ValidationAppException("ProductId is required.");
        }
    }

    private static void ValidateIncreaseRequest(IncreaseStockRequest request)
    {
        if (request.Quantity <= 0)
        {
            throw new ValidationAppException("Quantity must be greater than zero.");
        }

        ValidateReason(request.Reason);
    }

    private static void ValidateAdjustRequest(AdjustStockRequest request)
    {
        if (request.NewQuantity < 0)
        {
            throw new ValidationAppException("New quantity cannot be negative.");
        }

        ValidateReason(request.Reason);
    }

    private static void ValidateReason(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ValidationAppException("Reason is required.");
        }

        if (reason.Trim().Length > 500)
        {
            throw new ValidationAppException("Reason must be at most 500 characters.");
        }
    }

    private static InventoryTransactionResponse MapToResponse(InventoryTransaction transaction)
    {
        return new InventoryTransactionResponse(
            transaction.Id,
            transaction.ProductId,
            transaction.CreatedByUserId,
            transaction.Type.ToString(),
            transaction.QuantityChange,
            transaction.StockBefore,
            transaction.StockAfter,
            transaction.Reason,
            transaction.CreatedAt);
    }
}
