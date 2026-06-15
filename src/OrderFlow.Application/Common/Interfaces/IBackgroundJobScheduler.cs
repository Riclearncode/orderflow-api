namespace OrderFlow.Application.Common.Interfaces;

public interface IBackgroundJobScheduler
{
    void EnqueueOrderCreatedNotification(Guid orderId);
}
