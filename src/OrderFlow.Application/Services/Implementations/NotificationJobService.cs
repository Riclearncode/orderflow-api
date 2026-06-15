using Microsoft.Extensions.Logging;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Application.Services.Interfaces;
using OrderFlow.Domain.Entities;

namespace OrderFlow.Application.Services.Implementations;

public sealed class NotificationJobService : INotificationJobService
{
    private readonly IBackgroundJobRepository _backgroundJobRepository;
    private readonly ILogger<NotificationJobService> _logger;

    public NotificationJobService(
        IBackgroundJobRepository backgroundJobRepository,
        ILogger<NotificationJobService> logger)
    {
        _backgroundJobRepository = backgroundJobRepository;
        _logger = logger;
    }

    public async Task SendOrderCreatedNotificationAsync(Guid orderId)
    {
        if (orderId == Guid.Empty)
        {
            _logger.LogWarning("Skipped order-created notification because order id is empty.");
            return;
        }

        try
        {
            var order = await _backgroundJobRepository.GetOrderByIdWithItemsAsync(
                orderId,
                asNoTracking: true,
                CancellationToken.None);

            if (order is null)
            {
                _logger.LogWarning("Skipped order-created notification because order {OrderId} was not found.", orderId);
                return;
            }

            var user = await _backgroundJobRepository.GetUserByIdAsync(
                order.UserId,
                asNoTracking: true,
                CancellationToken.None);

            var recipient = user?.Email ?? $"user:{order.UserId}";
            var message = $"Order {order.OrderNumber} was created successfully. Final amount: {order.FinalAmount:0.##} {order.Currency}.";

            _logger.LogInformation(
                "Simulated notification to {Recipient}: {Message}",
                recipient,
                message);

            var notificationLog = new NotificationLog(
                "Console",
                recipient,
                "Order created",
                message,
                order.UserId,
                order.Id);

            notificationLog.MarkSent();

            await _backgroundJobRepository.AddNotificationLogAsync(notificationLog, CancellationToken.None);
            await _backgroundJobRepository.SaveChangesAsync(CancellationToken.None);
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Failed to send simulated order-created notification for order {OrderId}.",
                orderId);
            throw;
        }
    }
}
