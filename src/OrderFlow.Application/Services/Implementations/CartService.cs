using OrderFlow.Application.Common.Exceptions;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Application.DTOs.Cart;
using OrderFlow.Application.Services.Interfaces;
using OrderFlow.Domain.Entities;
using OrderFlow.Domain.ValueObjects;

namespace OrderFlow.Application.Services.Implementations;

public sealed class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;

    public CartService(ICartRepository cartRepository)
    {
        _cartRepository = cartRepository;
    }

    public async Task<CartResponse> GetCurrentCartAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var cart = await GetOrCreateCartAsync(userId, cancellationToken);

        return await MapToResponseAsync(cart, cancellationToken);
    }

    public async Task<CartResponse> AddItemAsync(
        Guid userId,
        AddCartItemRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);
        ValidateProductId(request.ProductId);
        ValidateQuantity(request.Quantity);

        var product = await GetActiveProductAsync(request.ProductId, cancellationToken);
        var cart = await GetOrCreateCartAsync(userId, cancellationToken);
        var existingItem = cart.Items.FirstOrDefault(item => item.ProductId == request.ProductId);
        var newQuantity = (existingItem?.Quantity ?? 0) + request.Quantity;

        EnsureStockAvailable(product, newQuantity);

        cart.AddItem(product.Id, product.Name, product.Price, request.Quantity);

        await _cartRepository.SaveChangesAsync(cancellationToken);

        return await MapToResponseAsync(cart, cancellationToken);
    }

    public async Task<CartResponse> UpdateItemAsync(
        Guid userId,
        Guid productId,
        UpdateCartItemRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);
        ValidateProductId(productId);
        ValidateQuantity(request.Quantity);

        var product = await GetActiveProductAsync(productId, cancellationToken);
        EnsureStockAvailable(product, request.Quantity);

        var cart = await GetOrCreateCartAsync(userId, cancellationToken);
        var cartItem = GetExistingCartItem(cart, productId);

        cartItem.ChangeQuantity(request.Quantity);

        await _cartRepository.SaveChangesAsync(cancellationToken);

        return await MapToResponseAsync(cart, cancellationToken);
    }

    public async Task<CartResponse> RemoveItemAsync(
        Guid userId,
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);
        ValidateProductId(productId);

        var cart = await GetOrCreateCartAsync(userId, cancellationToken);
        var cartItem = GetExistingCartItem(cart, productId);

        cart.RemoveItem(productId);
        _cartRepository.RemoveCartItem(cartItem);

        await _cartRepository.SaveChangesAsync(cancellationToken);

        return await MapToResponseAsync(cart, cancellationToken);
    }

    public async Task<CartResponse> ClearAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);

        var cart = await GetOrCreateCartAsync(userId, cancellationToken);
        var cartItems = cart.Items.ToArray();

        if (cartItems.Length > 0)
        {
            cart.Clear();
            _cartRepository.RemoveCartItems(cartItems);
            await _cartRepository.SaveChangesAsync(cancellationToken);
        }

        return await MapToResponseAsync(cart, cancellationToken);
    }

    private async Task<Cart> GetOrCreateCartAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        ValidateUserId(userId);

        var cart = await _cartRepository.GetCartByUserIdAsync(userId, cancellationToken);
        if (cart is not null)
        {
            return cart;
        }

        cart = new Cart(userId);
        await _cartRepository.AddCartAsync(cart, cancellationToken);
        await _cartRepository.SaveChangesAsync(cancellationToken);

        return cart;
    }

    private async Task<Product> GetActiveProductAsync(
        Guid productId,
        CancellationToken cancellationToken)
    {
        var product = await _cartRepository.GetProductByIdAsync(productId, cancellationToken);
        if (product is null)
        {
            throw new NotFoundException("Product was not found.");
        }

        if (!product.IsActive)
        {
            throw new ValidationAppException("Product is inactive.");
        }

        return product;
    }

    private static CartItem GetExistingCartItem(Cart cart, Guid productId)
    {
        var cartItem = cart.Items.FirstOrDefault(item => item.ProductId == productId);
        if (cartItem is null)
        {
            throw new NotFoundException("Cart item was not found.");
        }

        return cartItem;
    }

    private async Task<CartResponse> MapToResponseAsync(
        Cart cart,
        CancellationToken cancellationToken)
    {
        var cartItems = cart.Items.ToArray();
        var productIds = cartItems.Select(item => item.ProductId).Distinct().ToArray();
        var products = await _cartRepository.GetProductsByIdsAsync(productIds, cancellationToken);

        var itemResponses = cartItems
            .Select(item =>
            {
                products.TryGetValue(item.ProductId, out var product);

                var productName = product?.Name ?? item.ProductName;
                var unitPrice = product?.Price ?? item.UnitPrice;
                var stockQuantity = product?.StockQuantity ?? 0;
                var totalPrice = Money.Round(unitPrice * item.Quantity);

                return new CartItemResponse(
                    item.ProductId,
                    productName,
                    unitPrice,
                    item.Quantity,
                    stockQuantity,
                    totalPrice);
            })
            .ToArray();

        var totalAmount = Money.Round(itemResponses.Sum(item => item.TotalPrice));

        return new CartResponse(cart.Id, cart.UserId, itemResponses, totalAmount);
    }

    private static void EnsureStockAvailable(Product product, int requestedQuantity)
    {
        if (requestedQuantity > product.StockQuantity)
        {
            throw new ValidationAppException("Requested quantity exceeds current stock.");
        }
    }

    private static void ValidateUserId(Guid userId)
    {
        if (userId == Guid.Empty)
        {
            throw new UnauthorizedAppException("User id claim is missing or invalid.");
        }
    }

    private static void ValidateProductId(Guid productId)
    {
        if (productId == Guid.Empty)
        {
            throw new ValidationAppException("ProductId is required.");
        }
    }

    private static void ValidateQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ValidationAppException("Quantity must be greater than zero.");
        }
    }
}
