using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.Payments;
using OrderFlow.Domain.Entities;

namespace OrderFlow.Application.Common.Interfaces;

public interface IPaymentRepository
{
    Task<Order?> GetTrackedOrderByIdAsync(
        Guid orderId,
        CancellationToken cancellationToken = default);

    Task<Order?> GetOrderByIdAsync(
        Guid orderId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<Payment>> GetPaymentsByOrderIdAsync(
        Guid orderId,
        CancellationToken cancellationToken = default);

    Task<PagedResult<Payment>> GetPaymentsAsync(
        PaymentQueryParameters queryParameters,
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task AddPaymentAsync(Payment payment, CancellationToken cancellationToken = default);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<Task<TResult>> operation,
        CancellationToken cancellationToken = default);
}
