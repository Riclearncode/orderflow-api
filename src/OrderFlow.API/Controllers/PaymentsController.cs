using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderFlow.API.Extensions;
using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.Payments;
using OrderFlow.Application.Services.Interfaces;

namespace OrderFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [Authorize(Policy = "CustomerOnly")]
    [HttpPost("orders/{orderId:guid}/simulate")]
    [ProducesResponseType(typeof(ApiResponse<PaymentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<PaymentResponse>>> SimulatePayment(
        Guid orderId,
        SimulatePaymentRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var result = await _paymentService.SimulatePaymentAsync(
            orderId,
            request,
            userId,
            cancellationToken);

        return Ok(ApiResponse<PaymentResponse>.Success(result, "Payment simulated successfully."));
    }

    [Authorize]
    [HttpGet("orders/{orderId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<PaymentResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<PaymentResponse>>>> GetPaymentsForOrder(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var role = User.GetRole();
        var result = await _paymentService.GetPaymentsForOrderAsync(
            orderId,
            userId,
            role,
            cancellationToken);

        return Ok(ApiResponse<IReadOnlyCollection<PaymentResponse>>.Success(result));
    }

    [Authorize(Policy = "StaffOrAdmin")]
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<PaymentResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ApiResponse<PagedResult<PaymentResponse>>>> GetPayments(
        [FromQuery] PaymentQueryParameters queryParameters,
        CancellationToken cancellationToken)
    {
        var result = await _paymentService.GetPaymentsAsync(queryParameters, cancellationToken);

        return Ok(ApiResponse<PagedResult<PaymentResponse>>.Success(result));
    }
}
