using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.Coupons;
using OrderFlow.Application.Services.Interfaces;

namespace OrderFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CouponsController : ControllerBase
{
    private readonly ICouponService _couponService;

    public CouponsController(ICouponService couponService)
    {
        _couponService = couponService;
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<CouponResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ApiResponse<PagedResult<CouponResponse>>>> GetCoupons(
        [FromQuery] CouponQueryParameters queryParameters,
        CancellationToken cancellationToken)
    {
        var result = await _couponService.GetCouponsAsync(queryParameters, cancellationToken);

        return Ok(ApiResponse<PagedResult<CouponResponse>>.Success(result));
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<CouponResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<CouponResponse>>> GetCouponById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _couponService.GetCouponByIdAsync(id, cancellationToken);

        return Ok(ApiResponse<CouponResponse>.Success(result));
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<CouponResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<CouponResponse>>> CreateCoupon(
        CouponCreateRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _couponService.CreateCouponAsync(request, cancellationToken);
        var response = ApiResponse<CouponResponse>.Success(result, "Coupon created successfully.");

        return CreatedAtAction(nameof(GetCouponById), new { id = result.Id }, response);
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<CouponResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<CouponResponse>>> UpdateCoupon(
        Guid id,
        CouponUpdateRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _couponService.UpdateCouponAsync(id, request, cancellationToken);

        return Ok(ApiResponse<CouponResponse>.Success(result, "Coupon updated successfully."));
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object>>> DeleteCoupon(
        Guid id,
        CancellationToken cancellationToken)
    {
        await _couponService.DeleteCouponAsync(id, cancellationToken);

        return Ok(ApiResponse<object>.Success(new { id }, "Coupon deactivated successfully."));
    }

    [Authorize(Policy = "CustomerOnly")]
    [HttpPost("validate")]
    [ProducesResponseType(typeof(ApiResponse<CouponValidateResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ApiResponse<CouponValidateResponse>>> ValidateCoupon(
        CouponValidateRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _couponService.ValidateCouponAsync(request, cancellationToken);

        return Ok(ApiResponse<CouponValidateResponse>.Success(result, "Coupon validation completed."));
    }
}
