namespace OrderFlow.Domain.Enums;

public enum OrderStatus
{
    Pending = 1,
    Paid = 2,
    Processing = 3,
    Shipping = 4,
    Completed = 5,
    Cancelled = 6,
    Failed = 7
}
