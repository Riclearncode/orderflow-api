using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderFlow.API.Extensions;
using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.Cart;
using OrderFlow.Application.Services.Interfaces;

namespace OrderFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "CustomerOnly")]
public sealed class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<CartResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ApiResponse<CartResponse>>> GetCurrentCart(
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var result = await _cartService.GetCurrentCartAsync(userId, cancellationToken);

        return Ok(ApiResponse<CartResponse>.Success(result));
    }

    [HttpPost("items")]
    [ProducesResponseType(typeof(ApiResponse<CartResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<CartResponse>>> AddItem(
        AddCartItemRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var result = await _cartService.AddItemAsync(userId, request, cancellationToken);

        return Ok(ApiResponse<CartResponse>.Success(result, "Cart item added successfully."));
    }

    [HttpPut("items/{productId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<CartResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<CartResponse>>> UpdateItem(
        Guid productId,
        UpdateCartItemRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var result = await _cartService.UpdateItemAsync(userId, productId, request, cancellationToken);

        return Ok(ApiResponse<CartResponse>.Success(result, "Cart item updated successfully."));
    }

    [HttpDelete("items/{productId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<CartResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<CartResponse>>> RemoveItem(
        Guid productId,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var result = await _cartService.RemoveItemAsync(userId, productId, cancellationToken);

        return Ok(ApiResponse<CartResponse>.Success(result, "Cart item removed successfully."));
    }

    [HttpDelete("clear")]
    [ProducesResponseType(typeof(ApiResponse<CartResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ApiResponse<CartResponse>>> Clear(
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var result = await _cartService.ClearAsync(userId, cancellationToken);

        return Ok(ApiResponse<CartResponse>.Success(result, "Cart cleared successfully."));
    }
}
