using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.Payments;

namespace OrderFlow.Application.Services.Interfaces;

public interface IPaymentService
{
    Task<PaymentResponse> SimulatePaymentAsync(
        Guid orderId,
        SimulatePaymentRequest request,
        Guid currentUserId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<PaymentResponse>> GetPaymentsForOrderAsync(
        Guid orderId,
        Guid currentUserId,
        string? currentUserRole,
        CancellationToken cancellationToken = default);

    Task<PagedResult<PaymentResponse>> GetPaymentsAsync(
        PaymentQueryParameters queryParameters,
        CancellationToken cancellationToken = default);
}
