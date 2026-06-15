using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderFlow.API.Extensions;
using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.Inventory;
using OrderFlow.Application.Services.Interfaces;

namespace OrderFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "StaffOrAdmin")]
public sealed class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    [HttpPost("products/{productId:guid}/increase")]
    [ProducesResponseType(typeof(ApiResponse<InventoryTransactionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<InventoryTransactionResponse>>> IncreaseStock(
        Guid productId,
        IncreaseStockRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var result = await _inventoryService.IncreaseStockAsync(
            productId,
            request,
            userId,
            cancellationToken);

        return Ok(ApiResponse<InventoryTransactionResponse>.Success(
            result,
            "Stock increased successfully."));
    }

    [HttpPost("products/{productId:guid}/adjust")]
    [ProducesResponseType(typeof(ApiResponse<InventoryTransactionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<InventoryTransactionResponse>>> AdjustStock(
        Guid productId,
        AdjustStockRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var result = await _inventoryService.AdjustStockAsync(
            productId,
            request,
            userId,
            cancellationToken);

        return Ok(ApiResponse<InventoryTransactionResponse>.Success(
            result,
            "Stock adjusted successfully."));
    }

    [HttpGet("products/{productId:guid}/transactions")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<InventoryTransactionResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<InventoryTransactionResponse>>>> GetTransactions(
        Guid productId,
        CancellationToken cancellationToken)
    {
        var result = await _inventoryService.GetTransactionsAsync(productId, cancellationToken);

        return Ok(ApiResponse<IReadOnlyCollection<InventoryTransactionResponse>>.Success(result));
    }
}
