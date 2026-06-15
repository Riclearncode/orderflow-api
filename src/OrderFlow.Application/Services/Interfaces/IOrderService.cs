using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.Orders;

namespace OrderFlow.Application.Services.Interfaces;

public interface IOrderService
{
    Task<OrderResponse> CreateOrderFromCartAsync(
        Guid userId,
        CreateOrderRequest request,
        CancellationToken cancellationToken = default);

    Task<PagedResult<OrderResponse>> GetMyOrdersAsync(
        Guid userId,
        OrderQueryParameters queryParameters,
        CancellationToken cancellationToken = default);

    Task<OrderResponse> GetMyOrderByIdAsync(
        Guid userId,
        Guid orderId,
        CancellationToken cancellationToken = default);

    Task<PagedResult<OrderResponse>> GetOrdersAsync(
        OrderQueryParameters queryParameters,
        CancellationToken cancellationToken = default);

    Task<OrderResponse> GetOrderByIdAsync(
        Guid orderId,
        CancellationToken cancellationToken = default);

    Task<OrderResponse> UpdateOrderStatusAsync(
        Guid orderId,
        UpdateOrderStatusRequest request,
        CancellationToken cancellationToken = default);

    Task<OrderResponse> CancelMyPendingOrderAsync(
        Guid userId,
        Guid orderId,
        CancellationToken cancellationToken = default);
}
