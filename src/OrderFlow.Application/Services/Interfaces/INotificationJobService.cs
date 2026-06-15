namespace OrderFlow.Application.Services.Interfaces;

public interface INotificationJobService
{
    Task SendOrderCreatedNotificationAsync(Guid orderId);
}
