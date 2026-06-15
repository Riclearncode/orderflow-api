using OrderFlow.Application.Common.Interfaces;

namespace OrderFlow.Tests.TestSupport;

internal sealed class NoOpBackgroundJobScheduler : IBackgroundJobScheduler
{
    public List<Guid> EnqueuedOrderIds { get; } = new();

    public void EnqueueOrderCreatedNotification(Guid orderId)
    {
        EnqueuedOrderIds.Add(orderId);
    }
}
