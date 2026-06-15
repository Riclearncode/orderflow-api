using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderFlow.API.Extensions;
using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.Orders;
using OrderFlow.Application.Services.Interfaces;

namespace OrderFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    /// <summary>
    /// Create an order from the current customer's cart.
    /// </summary>
    /// <remarks>
    /// The service checks stock, snapshots product name/price into order items,
    /// applies an optional coupon, decreases stock, and clears the cart in one database transaction.
    ///
    ///     POST /api/orders
    ///     {
    ///       "shippingFullName": "OrderFlow Customer",
    ///       "shippingPhoneNumber": "0900000000",
    ///       "shippingAddressLine": "123 Nguyen Trai",
    ///       "shippingWard": "Ward 1",
    ///       "shippingDistrict": "District 1",
    ///       "shippingCity": "Ho Chi Minh City",
    ///       "shippingCountry": "Vietnam",
    ///       "couponCode": "WELCOME10"
    ///     }
    /// </remarks>
    [Authorize(Policy = "CustomerOnly")]
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<OrderResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<OrderResponse>>> CreateOrder(
        CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var result = await _orderService.CreateOrderFromCartAsync(userId, request, cancellationToken);
        var response = ApiResponse<OrderResponse>.Success(result, "Order created successfully.");

        return CreatedAtAction(nameof(GetMyOrderById), new { id = result.Id }, response);
    }

    /// <summary>
    /// Get the current customer's orders.
    /// </summary>
    [Authorize(Policy = "CustomerOnly")]
    [HttpGet("my")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<OrderResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<PagedResult<OrderResponse>>>> GetMyOrders(
        [FromQuery] OrderQueryParameters queryParameters,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var result = await _orderService.GetMyOrdersAsync(userId, queryParameters, cancellationToken);

        return Ok(ApiResponse<PagedResult<OrderResponse>>.Success(result));
    }

    /// <summary>
    /// Get one order that belongs to the current customer.
    /// </summary>
    [Authorize(Policy = "CustomerOnly")]
    [HttpGet("my/{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<OrderResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<OrderResponse>>> GetMyOrderById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var result = await _orderService.GetMyOrderByIdAsync(userId, id, cancellationToken);

        return Ok(ApiResponse<OrderResponse>.Success(result));
    }

    /// <summary>
    /// Get all orders for staff and admin users.
    /// </summary>
    [Authorize(Policy = "StaffOrAdmin")]
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<OrderResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<PagedResult<OrderResponse>>>> GetOrders(
        [FromQuery] OrderQueryParameters queryParameters,
        CancellationToken cancellationToken)
    {
        var result = await _orderService.GetOrdersAsync(queryParameters, cancellationToken);

        return Ok(ApiResponse<PagedResult<OrderResponse>>.Success(result));
    }

    /// <summary>
    /// Get any order by id for staff and admin users.
    /// </summary>
    [Authorize(Policy = "StaffOrAdmin")]
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<OrderResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<OrderResponse>>> GetOrderById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _orderService.GetOrderByIdAsync(id, cancellationToken);

        return Ok(ApiResponse<OrderResponse>.Success(result));
    }

    /// <summary>
    /// Update an order status using the allowed status flow.
    /// </summary>
    /// <remarks>
    /// Allowed flow:
    /// Pending -> Paid, Cancelled, Failed;
    /// Paid -> Processing;
    /// Processing -> Shipping;
    /// Shipping -> Completed.
    /// Completed, Cancelled, and Failed are terminal.
    /// </remarks>
    [Authorize(Policy = "StaffOrAdmin")]
    [HttpPut("{id:guid}/status")]
    [ProducesResponseType(typeof(ApiResponse<OrderResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<OrderResponse>>> UpdateOrderStatus(
        Guid id,
        UpdateOrderStatusRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _orderService.UpdateOrderStatusAsync(id, request, cancellationToken);

        return Ok(ApiResponse<OrderResponse>.Success(result, "Order status updated successfully."));
    }

    /// <summary>
    /// Cancel the current customer's pending order.
    /// </summary>
    [Authorize(Policy = "CustomerOnly")]
    [HttpPut("{id:guid}/cancel")]
    [ProducesResponseType(typeof(ApiResponse<OrderResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<OrderResponse>>> CancelMyOrder(
        Guid id,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var result = await _orderService.CancelMyPendingOrderAsync(userId, id, cancellationToken);

        return Ok(ApiResponse<OrderResponse>.Success(result, "Order cancelled successfully."));
    }
}
