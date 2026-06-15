namespace OrderFlow.Application.DTOs.Orders;

public sealed record CreateOrderRequest(
    string ShippingFullName,
    string ShippingPhoneNumber,
    string ShippingAddressLine,
    string ShippingWard,
    string ShippingDistrict,
    string ShippingCity,
    string? ShippingCountry,
    string? CouponCode);
