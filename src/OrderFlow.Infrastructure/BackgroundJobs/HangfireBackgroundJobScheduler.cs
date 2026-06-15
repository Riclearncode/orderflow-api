using Hangfire;
using Microsoft.Extensions.Logging;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Application.Services.Interfaces;

namespace OrderFlow.Infrastructure.BackgroundJobs;

public sealed class HangfireBackgroundJobScheduler : IBackgroundJobScheduler
{
    private readonly IBackgroundJobClient _backgroundJobClient;
    private readonly ILogger<HangfireBackgroundJobScheduler> _logger;

    public HangfireBackgroundJobScheduler(
        IBackgroundJobClient backgroundJobClient,
        ILogger<HangfireBackgroundJobScheduler> logger)
    {
        _backgroundJobClient = backgroundJobClient;
        _logger = logger;
    }

    public void EnqueueOrderCreatedNotification(Guid orderId)
    {
        if (orderId == Guid.Empty)
        {
            _logger.LogWarning("Skipped notification job enqueue because order id is empty.");
            return;
        }

        try
        {
            var jobId = _backgroundJobClient.Enqueue<INotificationJobService>(
                service => service.SendOrderCreatedNotificationAsync(orderId));

            _logger.LogInformation(
                "Enqueued order-created notification job {JobId} for order {OrderId}.",
                jobId,
                orderId);
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Could not enqueue order-created notification job for order {OrderId}.",
                orderId);
        }
    }
}
