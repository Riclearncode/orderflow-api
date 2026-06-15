namespace OrderFlow.Application.DTOs.Cart;

public sealed record CartResponse(
    Guid CartId,
    Guid UserId,
    IReadOnlyCollection<CartItemResponse> Items,
    decimal TotalAmount);
