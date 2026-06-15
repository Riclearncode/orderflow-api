namespace OrderFlow.Application.Common.Models;

public sealed record PagedResult<T>(
    IReadOnlyCollection<T> Items,
    int PageIndex,
    int PageSize,
    int TotalCount,
    int TotalPages)
{
    public static PagedResult<T> Create(
        IReadOnlyCollection<T> items,
        int pageIndex,
        int pageSize,
        int totalCount)
    {
        var totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)pageSize);

        return new PagedResult<T>(items, pageIndex, pageSize, totalCount, totalPages);
    }
}
