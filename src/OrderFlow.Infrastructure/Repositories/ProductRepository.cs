using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.Products;
using OrderFlow.Domain.Entities;
using OrderFlow.Infrastructure.Persistence;

namespace OrderFlow.Infrastructure.Repositories;

public sealed class ProductRepository : IProductRepository
{
    private readonly AppDbContext _dbContext;

    public ProductRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PagedResult<Product>> GetPagedAsync(
        ProductQueryParameters queryParameters,
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Products
            .AsNoTracking()
            .Where(product => !product.IsDeleted && product.IsActive);

        if (!string.IsNullOrWhiteSpace(queryParameters.Search))
        {
            var search = queryParameters.Search.Trim();
            query = query.Where(product => product.Name.Contains(search));
        }

        if (queryParameters.CategoryId.HasValue)
        {
            query = query.Where(product => product.CategoryId == queryParameters.CategoryId.Value);
        }

        if (queryParameters.MinPrice.HasValue)
        {
            query = query.Where(product => product.Price >= queryParameters.MinPrice.Value);
        }

        if (queryParameters.MaxPrice.HasValue)
        {
            query = query.Where(product => product.Price <= queryParameters.MaxPrice.Value);
        }

        query = ApplySorting(query, queryParameters.SortBy, queryParameters.SortDirection);

        var totalCount = await query.CountAsync(cancellationToken);
        var products = await query
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return PagedResult<Product>.Create(products, pageIndex, pageSize, totalCount);
    }

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _dbContext.Products
            .FirstOrDefaultAsync(product => product.Id == id && !product.IsDeleted, cancellationToken);
    }

    public Task<bool> CategoryExistsAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        return _dbContext.Categories
            .AnyAsync(category =>
                category.Id == categoryId
                && category.IsActive
                && !category.IsDeleted,
                cancellationToken);
    }

    public Task<bool> ProductNameExistsInCategoryAsync(
        string name,
        Guid categoryId,
        Guid? excludedProductId = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedName = name.Trim().ToLower();

        return _dbContext.Products
            .AnyAsync(product =>
                !product.IsDeleted
                && product.CategoryId == categoryId
                && product.Name.ToLower() == normalizedName
                && (!excludedProductId.HasValue || product.Id != excludedProductId.Value),
                cancellationToken);
    }

    public Task<bool> ProductSkuExistsAsync(
        string sku,
        Guid? excludedProductId = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedSku = sku.Trim().ToUpper();

        return _dbContext.Products
            .AnyAsync(product =>
                !product.IsDeleted
                && product.Sku == normalizedSku
                && (!excludedProductId.HasValue || product.Id != excludedProductId.Value),
                cancellationToken);
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        await _dbContext.Products.AddAsync(product, cancellationToken);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }

    private static IQueryable<Product> ApplySorting(
        IQueryable<Product> query,
        string? sortBy,
        string? sortDirection)
    {
        var descending = sortDirection?.Equals("desc", StringComparison.OrdinalIgnoreCase) ?? true;

        return sortBy?.ToLowerInvariant() switch
        {
            "name" => descending
                ? query.OrderByDescending(product => product.Name)
                : query.OrderBy(product => product.Name),
            "price" => descending
                ? query.OrderByDescending(product => product.Price)
                : query.OrderBy(product => product.Price),
            _ => descending
                ? query.OrderByDescending(product => product.CreatedAt)
                : query.OrderBy(product => product.CreatedAt)
        };
    }
}
