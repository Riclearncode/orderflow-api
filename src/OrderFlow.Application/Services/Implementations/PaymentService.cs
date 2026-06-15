using OrderFlow.Application.Common.Exceptions;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Application.Common.Models;
using OrderFlow.Application.Common.Security;
using OrderFlow.Application.DTOs.Payments;
using OrderFlow.Application.Services.Interfaces;
using OrderFlow.Domain.Entities;
using OrderFlow.Domain.Enums;

namespace OrderFlow.Application.Services.Implementations;

public sealed class PaymentService : IPaymentService
{
    private const int DefaultPageIndex = 1;
    private const int DefaultPageSize = 10;
    private const int MaxPageSize = 100;

    private readonly IPaymentRepository _paymentRepository;

    public PaymentService(IPaymentRepository paymentRepository)
    {
        _paymentRepository = paymentRepository;
    }

    public Task<PaymentResponse> SimulatePaymentAsync(
        Guid orderId,
        SimulatePaymentRequest request,
        Guid currentUserId,
        CancellationToken cancellationToken = default)
    {
        ValidateOrderId(orderId);
        ValidateUserId(currentUserId);
        var simulationResult = ParseSimulationResult(request.SimulateResult);

        return _paymentRepository.ExecuteInTransactionAsync(async () =>
        {
            var order = await _paymentRepository.GetTrackedOrderByIdAsync(orderId, cancellationToken);
            if (order is null || order.UserId != currentUserId)
            {
                throw new NotFoundException("Order was not found.");
            }

            if (order.Status != OrderStatus.Pending)
            {
                throw new ValidationAppException("Only pending orders can be paid.");
            }

            var payment = new Payment(order.Id, order.FinalAmount);

            if (simulationResult == PaymentSimulationResult.Success)
            {
                payment.MarkSuccess(CreateTransactionCode());
                order.MarkPaid();
            }
            else
            {
                payment.MarkFailed("Simulated payment failure.");
            }

            await _paymentRepository.AddPaymentAsync(payment, cancellationToken);
            await _paymentRepository.SaveChangesAsync(cancellationToken);

            return MapToResponse(payment);
        }, cancellationToken);
    }

    public async Task<IReadOnlyCollection<PaymentResponse>> GetPaymentsForOrderAsync(
        Guid orderId,
        Guid currentUserId,
        string? currentUserRole,
        CancellationToken cancellationToken = default)
    {
        ValidateOrderId(orderId);
        ValidateUserId(currentUserId);

        var order = await _paymentRepository.GetOrderByIdAsync(orderId, cancellationToken);
        if (order is null)
        {
            throw new NotFoundException("Order was not found.");
        }

        if (!CanAccessOrderPayments(order, currentUserId, currentUserRole))
        {
            throw new NotFoundException("Order was not found.");
        }

        var payments = await _paymentRepository.GetPaymentsByOrderIdAsync(orderId, cancellationToken);

        return payments.Select(MapToResponse).ToArray();
    }

    public async Task<PagedResult<PaymentResponse>> GetPaymentsAsync(
        PaymentQueryParameters queryParameters,
        CancellationToken cancellationToken = default)
    {
        var (pageIndex, pageSize) = NormalizePaging(queryParameters);

        var result = await _paymentRepository.GetPaymentsAsync(
            queryParameters,
            pageIndex,
            pageSize,
            cancellationToken);

        var items = result.Items.Select(MapToResponse).ToArray();

        return PagedResult<PaymentResponse>.Create(
            items,
            result.PageIndex,
            result.PageSize,
            result.TotalCount);
    }

    private static bool CanAccessOrderPayments(
        Order order,
        Guid currentUserId,
        string? currentUserRole)
    {
        if (currentUserRole is AppRoles.Admin or AppRoles.Staff)
        {
            return true;
        }

        return order.UserId == currentUserId;
    }

    private static PaymentSimulationResult ParseSimulationResult(string simulateResult)
    {
        if (simulateResult.Equals("success", StringComparison.OrdinalIgnoreCase))
        {
            return PaymentSimulationResult.Success;
        }

        if (simulateResult.Equals("failed", StringComparison.OrdinalIgnoreCase))
        {
            return PaymentSimulationResult.Failed;
        }

        throw new ValidationAppException("SimulateResult must be success or failed.");
    }

    private static (int PageIndex, int PageSize) NormalizePaging(PaymentQueryParameters queryParameters)
    {
        var pageIndex = queryParameters.PageIndex <= 0
            ? DefaultPageIndex
            : queryParameters.PageIndex;

        var pageSize = queryParameters.PageSize <= 0
            ? DefaultPageSize
            : Math.Min(queryParameters.PageSize, MaxPageSize);

        return (pageIndex, pageSize);
    }

    private static PaymentResponse MapToResponse(Payment payment)
    {
        return new PaymentResponse(
            payment.Id,
            payment.OrderId,
            payment.Amount,
            payment.Method,
            payment.Status.ToString(),
            payment.TransactionCode,
            payment.FailureReason,
            payment.CreatedAt,
            payment.CompletedAt);
    }

    private static string CreateTransactionCode()
    {
        return $"SIM-{DateTimeOffset.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid():N}"[..36].ToUpperInvariant();
    }

    private static void ValidateOrderId(Guid orderId)
    {
        if (orderId == Guid.Empty)
        {
            throw new ValidationAppException("OrderId is required.");
        }
    }

    private static void ValidateUserId(Guid userId)
    {
        if (userId == Guid.Empty)
        {
            throw new UnauthorizedAppException("User id claim is missing or invalid.");
        }
    }

    private enum PaymentSimulationResult
    {
        Success,
        Failed
    }
}
