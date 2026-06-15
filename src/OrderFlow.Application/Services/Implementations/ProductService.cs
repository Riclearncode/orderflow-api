using System.Globalization;
using OrderFlow.Application.Common.Exceptions;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.Products;
using OrderFlow.Application.Services.Interfaces;
using OrderFlow.Domain.Entities;

namespace OrderFlow.Application.Services.Implementations;

public sealed class ProductService : IProductService
{
    private const int DefaultPageIndex = 1;
    private const int DefaultPageSize = 10;
    private const int MaxPageSize = 100;
    private const string ProductCachePrefix = "products:";
    private const string ProductListCachePrefix = ProductCachePrefix + "list:";

    private static readonly TimeSpan ProductCacheExpiration = TimeSpan.FromMinutes(5);

    private static readonly HashSet<string> AllowedSortFields = new(StringComparer.OrdinalIgnoreCase)
    {
        "name",
        "price",
        "createdAt"
    };

    private readonly IProductRepository _productRepository;
    private readonly ICacheService _cacheService;

    public ProductService(
        IProductRepository productRepository,
        ICacheService cacheService)
    {
        _productRepository = productRepository;
        _cacheService = cacheService;
    }

    public async Task<PagedResult<ProductResponse>> GetProductsAsync(
        ProductQueryParameters queryParameters,
        CancellationToken cancellationToken = default)
    {
        ValidateQueryParameters(queryParameters);

        var (pageIndex, pageSize) = NormalizePaging(queryParameters);
        var cacheKey = BuildProductListCacheKey(queryParameters, pageIndex, pageSize);
        var cachedProducts = await _cacheService.GetAsync<PagedResult<ProductResponse>>(
            cacheKey,
            cancellationToken);

        if (cachedProducts is not null)
        {
            return cachedProducts;
        }

        var pagedProducts = await _productRepository.GetPagedAsync(
            queryParameters,
            pageIndex,
            pageSize,
            cancellationToken);

        var productResponses = pagedProducts.Items
            .Select(MapToResponse)
            .ToArray();

        var result = PagedResult<ProductResponse>.Create(
            productResponses,
            pagedProducts.PageIndex,
            pagedProducts.PageSize,
            pagedProducts.TotalCount);

        await _cacheService.SetAsync(
            cacheKey,
            result,
            ProductCacheExpiration,
            cancellationToken);

        return result;
    }

    public async Task<ProductResponse> GetProductByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var cacheKey = BuildProductDetailCacheKey(id);
        var cachedProduct = await _cacheService.GetAsync<ProductResponse>(
            cacheKey,
            cancellationToken);

        if (cachedProduct is not null)
        {
            return cachedProduct;
        }

        var product = await GetExistingProductAsync(id, cancellationToken);
        var result = MapToResponse(product);

        await _cacheService.SetAsync(
            cacheKey,
            result,
            ProductCacheExpiration,
            cancellationToken);

        return result;
    }

    public async Task<ProductResponse> CreateProductAsync(
        ProductCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        await ValidateCreateOrUpdateAsync(
            request.CategoryId,
            request.Name,
            request.Sku,
            request.Price,
            request.StockQuantity,
            excludedProductId: null,
            cancellationToken);

        var product = new Product(
            request.CategoryId,
            request.Name,
            request.Sku,
            request.Price,
            request.StockQuantity,
            request.Description);

        await _productRepository.AddAsync(product, cancellationToken);
        await _productRepository.SaveChangesAsync(cancellationToken);

        var result = MapToResponse(product);
        await ClearProductCacheAsync(result.Id, cancellationToken);

        return result;
    }

    public async Task<ProductResponse> UpdateProductAsync(
        Guid id,
        ProductUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        var product = await GetExistingProductAsync(id, cancellationToken);

        await ValidateCreateOrUpdateAsync(
            request.CategoryId,
            request.Name,
            request.Sku,
            request.Price,
            request.StockQuantity,
            excludedProductId: id,
            cancellationToken);

        product.UpdateDetails(
            request.CategoryId,
            request.Name,
            request.Sku,
            request.Price,
            request.Description);

        product.AdjustStock(request.StockQuantity);

        if (request.IsActive)
        {
            product.Activate();
        }
        else
        {
            product.Deactivate();
        }

        await _productRepository.SaveChangesAsync(cancellationToken);

        var result = MapToResponse(product);
        await ClearProductCacheAsync(result.Id, cancellationToken);

        return result;
    }

    public async Task DeleteProductAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await GetExistingProductAsync(id, cancellationToken);

        product.Deactivate();
        product.SoftDelete();

        await _productRepository.SaveChangesAsync(cancellationToken);
        await ClearProductCacheAsync(product.Id, cancellationToken);
    }

    private async Task ClearProductCacheAsync(
        Guid productId,
        CancellationToken cancellationToken)
    {
        await _cacheService.RemoveByPrefixAsync(ProductListCachePrefix, cancellationToken);
        await _cacheService.RemoveAsync(BuildProductDetailCacheKey(productId), cancellationToken);
    }

    private async Task<Product> GetExistingProductAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            throw new NotFoundException("Product was not found.");
        }

        return product;
    }

    private async Task ValidateCreateOrUpdateAsync(
        Guid categoryId,
        string name,
        string sku,
        decimal price,
        int stockQuantity,
        Guid? excludedProductId,
        CancellationToken cancellationToken)
    {
        if (categoryId == Guid.Empty)
        {
            throw new ValidationAppException("CategoryId is required.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ValidationAppException("Product name is required.");
        }

        if (string.IsNullOrWhiteSpace(sku))
        {
            throw new ValidationAppException("Product SKU is required.");
        }

        if (price <= 0)
        {
            throw new ValidationAppException("Product price must be greater than zero.");
        }

        if (stockQuantity < 0)
        {
            throw new ValidationAppException("Product stock quantity cannot be negative.");
        }

        if (!await _productRepository.CategoryExistsAsync(categoryId, cancellationToken))
        {
            throw new ValidationAppException("Category does not exist.");
        }

        if (await _productRepository.ProductNameExistsInCategoryAsync(
                name.Trim(),
                categoryId,
                excludedProductId,
                cancellationToken))
        {
            throw new ConflictException("Product name already exists in this category.");
        }

        if (await _productRepository.ProductSkuExistsAsync(
                sku.Trim(),
                excludedProductId,
                cancellationToken))
        {
            throw new ConflictException("Product SKU already exists.");
        }
    }

    private static void ValidateQueryParameters(ProductQueryParameters queryParameters)
    {
        if (queryParameters.MinPrice < 0)
        {
            throw new ValidationAppException("MinPrice cannot be negative.");
        }

        if (queryParameters.MaxPrice < 0)
        {
            throw new ValidationAppException("MaxPrice cannot be negative.");
        }

        if (queryParameters.MinPrice.HasValue
            && queryParameters.MaxPrice.HasValue
            && queryParameters.MinPrice > queryParameters.MaxPrice)
        {
            throw new ValidationAppException("MinPrice cannot be greater than MaxPrice.");
        }

        if (!string.IsNullOrWhiteSpace(queryParameters.SortBy)
            && !AllowedSortFields.Contains(queryParameters.SortBy))
        {
            throw new ValidationAppException("SortBy must be one of: name, price, createdAt.");
        }

        if (!string.IsNullOrWhiteSpace(queryParameters.SortDirection)
            && !queryParameters.SortDirection.Equals("asc", StringComparison.OrdinalIgnoreCase)
            && !queryParameters.SortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase))
        {
            throw new ValidationAppException("SortDirection must be asc or desc.");
        }
    }

    private static (int PageIndex, int PageSize) NormalizePaging(ProductQueryParameters queryParameters)
    {
        var pageIndex = queryParameters.PageIndex <= 0
            ? DefaultPageIndex
            : queryParameters.PageIndex;

        var pageSize = queryParameters.PageSize <= 0
            ? DefaultPageSize
            : Math.Min(queryParameters.PageSize, MaxPageSize);

        return (pageIndex, pageSize);
    }

    private static string BuildProductListCacheKey(
        ProductQueryParameters queryParameters,
        int pageIndex,
        int pageSize)
    {
        var search = NormalizeCacheText(queryParameters.Search, "all");
        var categoryId = queryParameters.CategoryId?.ToString("N") ?? "all";
        var minPrice = NormalizeCacheDecimal(queryParameters.MinPrice);
        var maxPrice = NormalizeCacheDecimal(queryParameters.MaxPrice);
        var sortBy = NormalizeCacheText(queryParameters.SortBy, "createdat");
        var sortDirection = NormalizeCacheText(queryParameters.SortDirection, "desc");

        return string.Join(
            ':',
            ProductListCachePrefix.TrimEnd(':'),
            $"page={pageIndex}",
            $"size={pageSize}",
            $"search={search}",
            $"category={categoryId}",
            $"min={minPrice}",
            $"max={maxPrice}",
            $"sort={sortBy}",
            $"direction={sortDirection}");
    }

    private static string BuildProductDetailCacheKey(Guid id)
    {
        return $"{ProductCachePrefix}detail:{id:N}";
    }

    private static string NormalizeCacheText(string? value, string fallback)
    {
        var normalizedValue = string.IsNullOrWhiteSpace(value)
            ? fallback
            : value.Trim().ToLowerInvariant();

        return Uri.EscapeDataString(normalizedValue);
    }

    private static string NormalizeCacheDecimal(decimal? value)
    {
        return value.HasValue
            ? value.Value.ToString("0.##", CultureInfo.InvariantCulture)
            : "all";
    }

    private static ProductResponse MapToResponse(Product product)
    {
        return new ProductResponse(
            product.Id,
            product.CategoryId,
            product.Name,
            product.Sku,
            product.Description,
            product.Price,
            product.StockQuantity,
            product.IsActive,
            product.CreatedAt,
            product.UpdatedAt);
    }
}
