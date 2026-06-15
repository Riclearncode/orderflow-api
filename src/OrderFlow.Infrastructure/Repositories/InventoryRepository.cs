using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Domain.Entities;
using OrderFlow.Infrastructure.Persistence;

namespace OrderFlow.Infrastructure.Repositories;

public sealed class InventoryRepository : IInventoryRepository
{
    private readonly AppDbContext _dbContext;

    public InventoryRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Product?> GetProductByIdAsync(
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Products
            .FirstOrDefaultAsync(
                product => product.Id == productId && !product.IsDeleted,
                cancellationToken);
    }

    public async Task<IReadOnlyCollection<InventoryTransaction>> GetTransactionsByProductIdAsync(
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.InventoryTransactions
            .AsNoTracking()
            .Where(transaction => transaction.ProductId == productId)
            .OrderByDescending(transaction => transaction.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddTransactionAsync(
        InventoryTransaction transaction,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.InventoryTransactions.AddAsync(transaction, cancellationToken);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}
