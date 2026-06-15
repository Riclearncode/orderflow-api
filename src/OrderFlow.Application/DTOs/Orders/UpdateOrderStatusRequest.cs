using OrderFlow.Domain.Enums;

namespace OrderFlow.Application.DTOs.Orders;

public sealed record UpdateOrderStatusRequest(OrderStatus Status);
