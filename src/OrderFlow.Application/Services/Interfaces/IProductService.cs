using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.Products;

namespace OrderFlow.Application.Services.Interfaces;

public interface IProductService
{
    Task<PagedResult<ProductResponse>> GetProductsAsync(
        ProductQueryParameters queryParameters,
        CancellationToken cancellationToken = default);

    Task<ProductResponse> GetProductByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<ProductResponse> CreateProductAsync(
        ProductCreateRequest request,
        CancellationToken cancellationToken = default);

    Task<ProductResponse> UpdateProductAsync(
        Guid id,
        ProductUpdateRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteProductAsync(Guid id, CancellationToken cancellationToken = default);
}
