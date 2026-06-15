using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.Dashboard;
using OrderFlow.Application.Services.Interfaces;

namespace OrderFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminOnly")]
public sealed class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("summary")]
    [ProducesResponseType(typeof(ApiResponse<DashboardSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ApiResponse<DashboardSummaryResponse>>> GetSummary(
        CancellationToken cancellationToken)
    {
        var result = await _dashboardService.GetSummaryAsync(cancellationToken);

        return Ok(ApiResponse<DashboardSummaryResponse>.Success(result));
    }

    [HttpGet("orders-by-status")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<OrdersByStatusResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<OrdersByStatusResponse>>>> GetOrdersByStatus(
        CancellationToken cancellationToken)
    {
        var result = await _dashboardService.GetOrdersByStatusAsync(cancellationToken);

        return Ok(ApiResponse<IReadOnlyCollection<OrdersByStatusResponse>>.Success(result));
    }

    [HttpGet("top-selling-products")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<TopSellingProductResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<TopSellingProductResponse>>>> GetTopSellingProducts(
        [FromQuery] int? top,
        CancellationToken cancellationToken)
    {
        var result = await _dashboardService.GetTopSellingProductsAsync(top, cancellationToken);

        return Ok(ApiResponse<IReadOnlyCollection<TopSellingProductResponse>>.Success(result));
    }

    [HttpGet("revenue-by-day")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<RevenueByDayResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<RevenueByDayResponse>>>> GetRevenueByDay(
        [FromQuery] DateOnly? fromDate,
        [FromQuery] DateOnly? toDate,
        CancellationToken cancellationToken)
    {
        var result = await _dashboardService.GetRevenueByDayAsync(
            fromDate,
            toDate,
            cancellationToken);

        return Ok(ApiResponse<IReadOnlyCollection<RevenueByDayResponse>>.Success(result));
    }
}
