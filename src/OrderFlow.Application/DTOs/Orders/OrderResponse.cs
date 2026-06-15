namespace OrderFlow.Application.DTOs.Orders;

public sealed record OrderResponse(
    Guid Id,
    string OrderNumber,
    Guid UserId,
    Guid? CouponId,
    string Status,
    decimal TotalAmount,
    decimal DiscountAmount,
    decimal FinalAmount,
    string Currency,
    string ShippingFullName,
    string ShippingPhoneNumber,
    string ShippingAddressLine,
    string ShippingWard,
    string ShippingDistrict,
    string ShippingCity,
    string ShippingCountry,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt,
    IReadOnlyCollection<OrderItemResponse> Items);
