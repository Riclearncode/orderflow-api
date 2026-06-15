using OrderFlow.Domain.Entities;

namespace OrderFlow.Application.Common.Interfaces;

public interface ICartRepository
{
    Task<Cart?> GetCartByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<Product?> GetProductByIdAsync(
        Guid productId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyDictionary<Guid, Product>> GetProductsByIdsAsync(
        IEnumerable<Guid> productIds,
        CancellationToken cancellationToken = default);

    Task AddCartAsync(Cart cart, CancellationToken cancellationToken = default);

    void RemoveCartItem(CartItem cartItem);

    void RemoveCartItems(IEnumerable<CartItem> cartItems);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
