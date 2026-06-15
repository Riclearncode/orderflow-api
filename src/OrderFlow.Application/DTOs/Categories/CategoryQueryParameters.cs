namespace OrderFlow.Application.DTOs.Categories;

public sealed class CategoryQueryParameters
{
    public string? Search { get; set; }
    public bool? IsActive { get; set; }
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
