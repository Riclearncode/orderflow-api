using OrderFlow.Application.Common.Exceptions;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.Categories;
using OrderFlow.Application.Services.Interfaces;
using OrderFlow.Domain.Entities;

namespace OrderFlow.Application.Services.Implementations;

public sealed class CategoryService : ICategoryService
{
    private const int DefaultPageIndex = 1;
    private const int DefaultPageSize = 10;
    private const int MaxPageSize = 100;

    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<PagedResult<CategoryResponse>> GetCategoriesAsync(
        CategoryQueryParameters queryParameters,
        CancellationToken cancellationToken = default)
    {
        var (pageIndex, pageSize) = NormalizePaging(queryParameters);
        var categories = await _categoryRepository.GetPagedAsync(
            queryParameters,
            pageIndex,
            pageSize,
            cancellationToken);

        return PagedResult<CategoryResponse>.Create(
            categories.Items.Select(MapToResponse).ToArray(),
            categories.PageIndex,
            categories.PageSize,
            categories.TotalCount);
    }

    public async Task<CategoryResponse> GetCategoryByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        ValidateCategoryId(id);
        var category = await _categoryRepository.GetByIdAsync(
            id,
            asNoTracking: true,
            cancellationToken);

        if (category is null)
        {
            throw new NotFoundException("Category was not found.");
        }

        return MapToResponse(category);
    }

    public async Task<CategoryResponse> CreateCategoryAsync(
        CategoryCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        await ValidateCreateOrUpdateAsync(
            request.Name,
            request.Description,
            excludedCategoryId: null,
            cancellationToken);

        var category = new Category(request.Name, request.Description);
        if (!request.IsActive)
        {
            category.Deactivate();
        }

        await _categoryRepository.AddAsync(category, cancellationToken);
        await _categoryRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(category);
    }

    public async Task<CategoryResponse> UpdateCategoryAsync(
        Guid id,
        CategoryUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateCategoryId(id);
        var category = await GetExistingCategoryAsync(id, cancellationToken);

        await ValidateCreateOrUpdateAsync(
            request.Name,
            request.Description,
            excludedCategoryId: id,
            cancellationToken);

        category.Update(request.Name, request.Description);

        if (request.IsActive)
        {
            category.Activate();
        }
        else
        {
            category.Deactivate();
        }

        await _categoryRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(category);
    }

    public async Task DeleteCategoryAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        ValidateCategoryId(id);
        var category = await GetExistingCategoryAsync(id, cancellationToken);

        if (await _categoryRepository.HasProductsAsync(id, cancellationToken))
        {
            throw new ConflictException("Category cannot be deleted while it has products.");
        }

        category.Deactivate();
        category.SoftDelete();

        await _categoryRepository.SaveChangesAsync(cancellationToken);
    }

    private async Task<Category> GetExistingCategoryAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var category = await _categoryRepository.GetByIdAsync(
            id,
            asNoTracking: false,
            cancellationToken);

        if (category is null)
        {
            throw new NotFoundException("Category was not found.");
        }

        return category;
    }

    private async Task ValidateCreateOrUpdateAsync(
        string name,
        string? description,
        Guid? excludedCategoryId,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ValidationAppException("Category name is required.");
        }

        if (name.Trim().Length > 150)
        {
            throw new ValidationAppException("Category name must be at most 150 characters.");
        }

        if (!string.IsNullOrWhiteSpace(description) && description.Trim().Length > 500)
        {
            throw new ValidationAppException("Category description must be at most 500 characters.");
        }

        if (await _categoryRepository.NameExistsAsync(
                name,
                excludedCategoryId,
                cancellationToken))
        {
            throw new ConflictException("Category name already exists.");
        }
    }

    private static (int PageIndex, int PageSize) NormalizePaging(CategoryQueryParameters queryParameters)
    {
        var pageIndex = queryParameters.PageIndex <= 0
            ? DefaultPageIndex
            : queryParameters.PageIndex;

        var pageSize = queryParameters.PageSize <= 0
            ? DefaultPageSize
            : Math.Min(queryParameters.PageSize, MaxPageSize);

        return (pageIndex, pageSize);
    }

    private static CategoryResponse MapToResponse(Category category)
    {
        return new CategoryResponse(
            category.Id,
            category.Name,
            category.Description,
            category.IsActive,
            category.CreatedAt,
            category.UpdatedAt);
    }

    private static void ValidateCategoryId(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new ValidationAppException("CategoryId is required.");
        }
    }
}
