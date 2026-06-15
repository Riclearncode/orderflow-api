namespace OrderFlow.Application.Services.Interfaces;

public interface IOrderExpirationJobService
{
    Task CancelExpiredPendingOrdersAsync();
}
