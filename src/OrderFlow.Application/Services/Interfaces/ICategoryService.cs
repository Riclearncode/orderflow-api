using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.Categories;

namespace OrderFlow.Application.Services.Interfaces;

public interface ICategoryService
{
    Task<PagedResult<CategoryResponse>> GetCategoriesAsync(
        CategoryQueryParameters queryParameters,
        CancellationToken cancellationToken = default);

    Task<CategoryResponse> GetCategoryByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<CategoryResponse> CreateCategoryAsync(
        CategoryCreateRequest request,
        CancellationToken cancellationToken = default);

    Task<CategoryResponse> UpdateCategoryAsync(
        Guid id,
        CategoryUpdateRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteCategoryAsync(Guid id, CancellationToken cancellationToken = default);
}
