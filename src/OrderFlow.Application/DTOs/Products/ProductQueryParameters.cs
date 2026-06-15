namespace OrderFlow.Application.DTOs.Products;

public sealed class ProductQueryParameters
{
    public string? Search { get; set; }
    public Guid? CategoryId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? SortBy { get; set; } = "createdAt";
    public string? SortDirection { get; set; } = "desc";
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
