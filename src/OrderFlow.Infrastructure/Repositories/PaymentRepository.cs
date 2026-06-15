using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.Payments;
using OrderFlow.Domain.Entities;
using OrderFlow.Infrastructure.Persistence;

namespace OrderFlow.Infrastructure.Repositories;

public sealed class PaymentRepository : IPaymentRepository
{
    private readonly AppDbContext _dbContext;

    public PaymentRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Order?> GetTrackedOrderByIdAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Orders
            .FirstOrDefaultAsync(
                order => order.Id == orderId && !order.IsDeleted,
                cancellationToken);
    }

    public Task<Order?> GetOrderByIdAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Orders
            .AsNoTracking()
            .FirstOrDefaultAsync(
                order => order.Id == orderId && !order.IsDeleted,
                cancellationToken);
    }

    public async Task<IReadOnlyCollection<Payment>> GetPaymentsByOrderIdAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Payments
            .AsNoTracking()
            .Where(payment => payment.OrderId == orderId)
            .OrderByDescending(payment => payment.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<PagedResult<Payment>> GetPaymentsAsync(
        PaymentQueryParameters queryParameters,
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Payments
            .AsNoTracking()
            .AsQueryable();

        if (queryParameters.OrderId.HasValue)
        {
            query = query.Where(payment => payment.OrderId == queryParameters.OrderId.Value);
        }

        if (queryParameters.Status.HasValue)
        {
            query = query.Where(payment => payment.Status == queryParameters.Status.Value);
        }

        query = query.OrderByDescending(payment => payment.CreatedAt);

        var totalCount = await query.CountAsync(cancellationToken);
        var payments = await query
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return PagedResult<Payment>.Create(payments, pageIndex, pageSize, totalCount);
    }

    public async Task AddPaymentAsync(Payment payment, CancellationToken cancellationToken = default)
    {
        await _dbContext.Payments.AddAsync(payment, cancellationToken);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<Task<TResult>> operation,
        CancellationToken cancellationToken = default)
    {
        var executionStrategy = _dbContext.Database.CreateExecutionStrategy();

        return await executionStrategy.ExecuteAsync(async () =>
        {
            await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var result = await operation();
                await transaction.CommitAsync(cancellationToken);
                return result;
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        });
    }
}
