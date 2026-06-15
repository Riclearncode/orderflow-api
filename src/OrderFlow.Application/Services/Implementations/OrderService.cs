using OrderFlow.Application.Common.Exceptions;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.Orders;
using OrderFlow.Application.Services.Interfaces;
using OrderFlow.Domain.Entities;
using OrderFlow.Domain.Enums;
using OrderFlow.Domain.ValueObjects;

namespace OrderFlow.Application.Services.Implementations;

public sealed class OrderService : IOrderService
{
    private const int DefaultPageIndex = 1;
    private const int DefaultPageSize = 10;
    private const int MaxPageSize = 100;

    private readonly IOrderRepository _orderRepository;
    private readonly ICouponRepository _couponRepository;
    private readonly IBackgroundJobScheduler _backgroundJobScheduler;

    public OrderService(
        IOrderRepository orderRepository,
        ICouponRepository couponRepository,
        IBackgroundJobScheduler backgroundJobScheduler)
    {
        _orderRepository = orderRepository;
        _couponRepository = couponRepository;
        _backgroundJobScheduler = backgroundJobScheduler;
    }

    public async Task<OrderResponse> CreateOrderFromCartAsync(
        Guid userId,
        CreateOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);
        var shippingAddress = CreateShippingAddress(request);

        var result = await _orderRepository.ExecuteInTransactionAsync(async () =>
        {
            var cart = await _orderRepository.GetCartByUserIdWithItemsAsync(userId, cancellationToken);
            if (cart is null || cart.Items.Count == 0)
            {
                throw new ValidationAppException("Cart is empty.");
            }

            var cartItems = cart.Items.ToArray();
            var products = await _orderRepository.GetTrackedProductsByIdsAsync(
                cartItems.Select(item => item.ProductId),
                cancellationToken);

            var orderItems = new List<OrderItem>();

            foreach (var cartItem in cartItems)
            {
                if (!products.TryGetValue(cartItem.ProductId, out var product))
                {
                    throw new ValidationAppException($"Product '{cartItem.ProductName}' no longer exists.");
                }

                if (!product.IsActive)
                {
                    throw new ValidationAppException($"Product '{product.Name}' is inactive.");
                }

                if (cartItem.Quantity > product.StockQuantity)
                {
                    throw new ValidationAppException($"Product '{product.Name}' does not have enough stock.");
                }

                orderItems.Add(new OrderItem(
                    product.Id,
                    product.Name,
                    product.Sku,
                    product.Price,
                    cartItem.Quantity));
            }

            var order = new Order(userId, shippingAddress, orderItems);
            await ApplyCouponIfRequestedAsync(order, request.CouponCode, cancellationToken);

            foreach (var cartItem in cartItems)
            {
                var product = products[cartItem.ProductId];
                var stockBefore = product.StockQuantity;

                product.DecreaseStock(cartItem.Quantity);

                await _orderRepository.AddInventoryTransactionAsync(
                    new InventoryTransaction(
                        product.Id,
                        InventoryTransactionType.Sale,
                        -cartItem.Quantity,
                        stockBefore,
                        product.StockQuantity,
                        userId,
                        $"Order {order.OrderNumber} created."),
                    cancellationToken);
            }

            await _orderRepository.AddOrderAsync(order, cancellationToken);

            cart.Clear();
            _orderRepository.RemoveCartItems(cartItems);

            await _orderRepository.SaveChangesAsync(cancellationToken);

            return MapToResponse(order);
        }, cancellationToken);

        _backgroundJobScheduler.EnqueueOrderCreatedNotification(result.Id);

        return result;
    }

    public async Task<PagedResult<OrderResponse>> GetMyOrdersAsync(
        Guid userId,
        OrderQueryParameters queryParameters,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);
        var (pageIndex, pageSize) = NormalizePaging(queryParameters);

        var result = await _orderRepository.GetOrdersByUserIdAsync(
            userId,
            queryParameters,
            pageIndex,
            pageSize,
            cancellationToken);

        return MapPagedResult(result);
    }

    public async Task<OrderResponse> GetMyOrderByIdAsync(
        Guid userId,
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);
        ValidateOrderId(orderId);

        var order = await _orderRepository.GetOrderByIdWithItemsAsync(
            orderId,
            asNoTracking: true,
            cancellationToken);

        if (order is null || order.UserId != userId)
        {
            throw new NotFoundException("Order was not found.");
        }

        return MapToResponse(order);
    }

    public async Task<PagedResult<OrderResponse>> GetOrdersAsync(
        OrderQueryParameters queryParameters,
        CancellationToken cancellationToken = default)
    {
        var (pageIndex, pageSize) = NormalizePaging(queryParameters);

        var result = await _orderRepository.GetOrdersAsync(
            queryParameters,
            pageIndex,
            pageSize,
            cancellationToken);

        return MapPagedResult(result);
    }

    public async Task<OrderResponse> GetOrderByIdAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        ValidateOrderId(orderId);

        var order = await _orderRepository.GetOrderByIdWithItemsAsync(
            orderId,
            asNoTracking: true,
            cancellationToken);

        if (order is null)
        {
            throw new NotFoundException("Order was not found.");
        }

        return MapToResponse(order);
    }

    public Task<OrderResponse> UpdateOrderStatusAsync(
        Guid orderId,
        UpdateOrderStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateOrderId(orderId);

        return _orderRepository.ExecuteInTransactionAsync(async () =>
        {
            var order = await GetTrackedOrderAsync(orderId, cancellationToken);
            var oldStatus = order.Status;

            order.UpdateStatus(request.Status);

            if (oldStatus == OrderStatus.Pending
                && request.Status is OrderStatus.Cancelled or OrderStatus.Failed)
            {
                await RestoreStockForClosedPendingOrderAsync(
                    order,
                    null,
                    request.Status.ToString().ToLowerInvariant(),
                    cancellationToken);
            }

            await _orderRepository.SaveChangesAsync(cancellationToken);

            return MapToResponse(order);
        }, cancellationToken);
    }

    public Task<OrderResponse> CancelMyPendingOrderAsync(
        Guid userId,
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);
        ValidateOrderId(orderId);

        return _orderRepository.ExecuteInTransactionAsync(async () =>
        {
            var order = await GetTrackedOrderAsync(orderId, cancellationToken);
            if (order.UserId != userId)
            {
                throw new NotFoundException("Order was not found.");
            }

            order.Cancel();
            await RestoreStockForClosedPendingOrderAsync(
                order,
                userId,
                "cancelled",
                cancellationToken);

            await _orderRepository.SaveChangesAsync(cancellationToken);

            return MapToResponse(order);
        }, cancellationToken);
    }

    private async Task<Order> GetTrackedOrderAsync(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetOrderByIdWithItemsAsync(
            orderId,
            asNoTracking: false,
            cancellationToken);

        if (order is null)
        {
            throw new NotFoundException("Order was not found.");
        }

        return order;
    }

    private async Task RestoreStockForClosedPendingOrderAsync(
        Order order,
        Guid? performedByUserId,
        string reason,
        CancellationToken cancellationToken)
    {
        var products = await _orderRepository.GetTrackedProductsByIdsAsync(
            order.Items.Select(item => item.ProductId),
            cancellationToken);

        foreach (var item in order.Items)
        {
            if (!products.TryGetValue(item.ProductId, out var product))
            {
                continue;
            }

            var stockBefore = product.StockQuantity;
            product.IncreaseStock(item.Quantity);

            await _orderRepository.AddInventoryTransactionAsync(
                new InventoryTransaction(
                    product.Id,
                    InventoryTransactionType.RestockFromCancellation,
                    item.Quantity,
                        stockBefore,
                        product.StockQuantity,
                        performedByUserId,
                        $"Order {order.OrderNumber} {reason}."),
                cancellationToken);
        }
    }

    private async Task ApplyCouponIfRequestedAsync(
        Order order,
        string? couponCode,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(couponCode))
        {
            return;
        }

        var coupon = await _couponRepository.GetByCodeAsync(
            couponCode,
            asNoTracking: false,
            cancellationToken);

        if (coupon is null)
        {
            throw new ValidationAppException("Coupon was not found.");
        }

        var appliedAt = DateTimeOffset.UtcNow;
        order.ApplyCoupon(coupon, appliedAt);
        coupon.Redeem(order.TotalAmount, appliedAt);
    }

    private static ShippingAddress CreateShippingAddress(CreateOrderRequest request)
    {
        return new ShippingAddress(
            request.ShippingFullName,
            request.ShippingPhoneNumber,
            request.ShippingAddressLine,
            request.ShippingWard,
            request.ShippingDistrict,
            request.ShippingCity,
            string.IsNullOrWhiteSpace(request.ShippingCountry) ? "Vietnam" : request.ShippingCountry);
    }

    private static (int PageIndex, int PageSize) NormalizePaging(OrderQueryParameters queryParameters)
    {
        var pageIndex = queryParameters.PageIndex <= 0
            ? DefaultPageIndex
            : queryParameters.PageIndex;

        var pageSize = queryParameters.PageSize <= 0
            ? DefaultPageSize
            : Math.Min(queryParameters.PageSize, MaxPageSize);

        return (pageIndex, pageSize);
    }

    private static PagedResult<OrderResponse> MapPagedResult(PagedResult<Order> result)
    {
        var items = result.Items.Select(MapToResponse).ToArray();

        return PagedResult<OrderResponse>.Create(
            items,
            result.PageIndex,
            result.PageSize,
            result.TotalCount);
    }

    private static OrderResponse MapToResponse(Order order)
    {
        var address = order.ShippingAddress
            ?? new ShippingAddress("Unknown", "Unknown", "Unknown", "Unknown", "Unknown", "Unknown");

        return new OrderResponse(
            order.Id,
            order.OrderNumber,
            order.UserId,
            order.CouponId,
            order.Status.ToString(),
            order.TotalAmount,
            order.DiscountAmount,
            order.FinalAmount,
            order.Currency,
            address.FullName,
            address.PhoneNumber,
            address.AddressLine,
            address.Ward,
            address.District,
            address.City,
            address.Country,
            order.CreatedAt,
            order.UpdatedAt,
            order.Items
                .Select(item => new OrderItemResponse(
                    item.ProductId,
                    item.ProductName,
                    item.ProductSku,
                    item.UnitPrice,
                    item.Quantity,
                    item.TotalPrice))
                .ToArray());
    }

    private static void ValidateUserId(Guid userId)
    {
        if (userId == Guid.Empty)
        {
            throw new UnauthorizedAppException("User id claim is missing or invalid.");
        }
    }

    private static void ValidateOrderId(Guid orderId)
    {
        if (orderId == Guid.Empty)
        {
            throw new ValidationAppException("OrderId is required.");
        }
    }
}
