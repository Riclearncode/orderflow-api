using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.Categories;
using OrderFlow.Domain.Entities;

namespace OrderFlow.Application.Common.Interfaces;

public interface ICategoryRepository
{
    Task<PagedResult<Category>> GetPagedAsync(
        CategoryQueryParameters queryParameters,
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<Category?> GetByIdAsync(
        Guid id,
        bool asNoTracking,
        CancellationToken cancellationToken = default);

    Task<bool> NameExistsAsync(
        string name,
        Guid? excludedCategoryId = null,
        CancellationToken cancellationToken = default);

    Task<bool> HasProductsAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default);

    Task AddAsync(Category category, CancellationToken cancellationToken = default);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
