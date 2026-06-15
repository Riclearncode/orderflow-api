using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Application.Common.Options;
using OrderFlow.Application.Services.Interfaces;
using OrderFlow.Domain.Entities;
using OrderFlow.Domain.Enums;

namespace OrderFlow.Application.Services.Implementations;

public sealed class OrderExpirationJobService : IOrderExpirationJobService
{
    private readonly IBackgroundJobRepository _backgroundJobRepository;
    private readonly OrderExpirationOptions _options;
    private readonly ILogger<OrderExpirationJobService> _logger;

    public OrderExpirationJobService(
        IBackgroundJobRepository backgroundJobRepository,
        IOptions<OrderExpirationOptions> options,
        ILogger<OrderExpirationJobService> logger)
    {
        _backgroundJobRepository = backgroundJobRepository;
        _options = options.Value;
        _logger = logger;
    }

    public async Task CancelExpiredPendingOrdersAsync()
    {
        var expirationMinutes = Math.Max(1, _options.PendingOrderExpirationMinutes);
        var batchSize = Math.Clamp(_options.BatchSize, 1, 200);
        var expiresBefore = DateTimeOffset.UtcNow.AddMinutes(-expirationMinutes);

        IReadOnlyCollection<Order> expiredOrders;
        try
        {
            expiredOrders = await _backgroundJobRepository.GetExpiredPendingOrdersAsync(
                expiresBefore,
                batchSize,
                CancellationToken.None);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Failed to query expired pending orders.");
            throw;
        }

        if (expiredOrders.Count == 0)
        {
            _logger.LogInformation(
                "No pending orders older than {ExpirationMinutes} minutes were found.",
                expirationMinutes);
            return;
        }

        var cancelledCount = 0;

        foreach (var expiredOrder in expiredOrders)
        {
            try
            {
                var cancelled = await CancelOrderIfStillExpiredAsync(
                    expiredOrder.Id,
                    expiresBefore);

                if (cancelled)
                {
                    cancelledCount++;
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Failed to auto-cancel expired order {OrderId}.",
                    expiredOrder.Id);
            }
        }

        _logger.LogInformation(
            "Auto-cancelled {CancelledCount}/{ExpiredCount} expired pending orders.",
            cancelledCount,
            expiredOrders.Count);
    }

    private Task<bool> CancelOrderIfStillExpiredAsync(
        Guid orderId,
        DateTimeOffset expiresBefore)
    {
        return _backgroundJobRepository.ExecuteInTransactionAsync(async () =>
        {
            var order = await _backgroundJobRepository.GetOrderByIdWithItemsAsync(
                orderId,
                asNoTracking: false,
                CancellationToken.None);

            if (order is null
                || order.Status != OrderStatus.Pending
                || order.CreatedAt > expiresBefore)
            {
                return false;
            }

            var products = await _backgroundJobRepository.GetTrackedProductsByIdsAsync(
                order.Items.Select(item => item.ProductId),
                CancellationToken.None);

            order.Cancel();

            foreach (var item in order.Items)
            {
                if (!products.TryGetValue(item.ProductId, out var product))
                {
                    _logger.LogWarning(
                        "Could not restore stock for product {ProductId} because it was not found.",
                        item.ProductId);
                    continue;
                }

                var stockBefore = product.StockQuantity;
                product.IncreaseStock(item.Quantity);

                await _backgroundJobRepository.AddInventoryTransactionAsync(
                    new InventoryTransaction(
                        product.Id,
                        InventoryTransactionType.RestockFromCancellation,
                        item.Quantity,
                        stockBefore,
                        product.StockQuantity,
                        createdByUserId: null,
                        $"Order {order.OrderNumber} auto-cancelled because payment timeout expired."),
                    CancellationToken.None);
            }

            var actionMessage = $"Order {order.OrderNumber} was auto-cancelled because it was not paid before the timeout.";
            _logger.LogInformation(actionMessage);

            var notificationLog = new NotificationLog(
                "System",
                $"user:{order.UserId}",
                "Order auto-cancelled",
                actionMessage,
                order.UserId,
                order.Id);

            notificationLog.MarkSent();

            await _backgroundJobRepository.AddNotificationLogAsync(notificationLog, CancellationToken.None);
            await _backgroundJobRepository.SaveChangesAsync(CancellationToken.None);

            return true;
        }, CancellationToken.None);
    }
}
