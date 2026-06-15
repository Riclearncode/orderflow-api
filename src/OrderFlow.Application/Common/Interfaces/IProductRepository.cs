using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.Products;
using OrderFlow.Domain.Entities;

namespace OrderFlow.Application.Common.Interfaces;

public interface IProductRepository
{
    Task<PagedResult<Product>> GetPagedAsync(
        ProductQueryParameters queryParameters,
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> CategoryExistsAsync(Guid categoryId, CancellationToken cancellationToken = default);

    Task<bool> ProductNameExistsInCategoryAsync(
        string name,
        Guid categoryId,
        Guid? excludedProductId = null,
        CancellationToken cancellationToken = default);

    Task<bool> ProductSkuExistsAsync(
        string sku,
        Guid? excludedProductId = null,
        CancellationToken cancellationToken = default);

    Task AddAsync(Product product, CancellationToken cancellationToken = default);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
