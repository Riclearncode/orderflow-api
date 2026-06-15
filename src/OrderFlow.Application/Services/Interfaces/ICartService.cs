using OrderFlow.Application.DTOs.Cart;

namespace OrderFlow.Application.Services.Interfaces;

public interface ICartService
{
    Task<CartResponse> GetCurrentCartAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<CartResponse> AddItemAsync(
        Guid userId,
        AddCartItemRequest request,
        CancellationToken cancellationToken = default);

    Task<CartResponse> UpdateItemAsync(
        Guid userId,
        Guid productId,
        UpdateCartItemRequest request,
        CancellationToken cancellationToken = default);

    Task<CartResponse> RemoveItemAsync(
        Guid userId,
        Guid productId,
        CancellationToken cancellationToken = default);

    Task<CartResponse> ClearAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}
