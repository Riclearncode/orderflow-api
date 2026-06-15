using OrderFlow.Domain.Enums;

namespace OrderFlow.Application.DTOs.Orders;

public sealed class OrderQueryParameters
{
    public OrderStatus? Status { get; set; }
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
