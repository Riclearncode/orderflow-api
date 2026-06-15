using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Domain.Entities;
using OrderFlow.Infrastructure.Persistence;

namespace OrderFlow.Infrastructure.Repositories;

public sealed class CartRepository : ICartRepository
{
    private readonly AppDbContext _dbContext;

    public CartRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Cart?> GetCartByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Carts
            .Include(cart => cart.Items)
            .FirstOrDefaultAsync(
                cart => cart.UserId == userId && !cart.IsDeleted,
                cancellationToken);
    }

    public Task<Product?> GetProductByIdAsync(
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(
                product => product.Id == productId && !product.IsDeleted,
                cancellationToken);
    }

    public async Task<IReadOnlyDictionary<Guid, Product>> GetProductsByIdsAsync(
        IEnumerable<Guid> productIds,
        CancellationToken cancellationToken = default)
    {
        var ids = productIds.Distinct().ToArray();

        if (ids.Length == 0)
        {
            return new Dictionary<Guid, Product>();
        }

        return await _dbContext.Products
            .AsNoTracking()
            .Where(product => ids.Contains(product.Id) && !product.IsDeleted)
            .ToDictionaryAsync(product => product.Id, cancellationToken);
    }

    public async Task AddCartAsync(Cart cart, CancellationToken cancellationToken = default)
    {
        await _dbContext.Carts.AddAsync(cart, cancellationToken);
    }

    public void RemoveCartItem(CartItem cartItem)
    {
        _dbContext.CartItems.Remove(cartItem);
    }

    public void RemoveCartItems(IEnumerable<CartItem> cartItems)
    {
        _dbContext.CartItems.RemoveRange(cartItems);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}
