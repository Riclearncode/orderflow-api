using OrderFlow.Domain.Enums;

namespace OrderFlow.Application.DTOs.Payments;

public sealed class PaymentQueryParameters
{
    public Guid? OrderId { get; set; }
    public PaymentStatus? Status { get; set; }
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
