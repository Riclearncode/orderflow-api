using FluentValidation;
using OrderFlow.Application.DTOs.AdminUsers;
using OrderFlow.Application.DTOs.Auth;
using OrderFlow.Application.DTOs.Cart;
using OrderFlow.Application.DTOs.Categories;
using OrderFlow.Application.DTOs.Coupons;
using OrderFlow.Application.DTOs.Inventory;
using OrderFlow.Application.DTOs.Orders;
using OrderFlow.Application.DTOs.Payments;
using OrderFlow.Application.DTOs.Products;
using OrderFlow.Domain.Enums;

namespace OrderFlow.Application.Validators;

public sealed class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(request => request.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(request => request.Password).NotEmpty().MinimumLength(6).MaximumLength(100);
        RuleFor(request => request.FullName).NotEmpty().MaximumLength(150);
    }
}

public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(request => request.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(request => request.Password).NotEmpty();
    }
}

public sealed class RefreshTokenRequestValidator : AbstractValidator<RefreshTokenRequest>
{
    public RefreshTokenRequestValidator()
    {
        RuleFor(request => request.RefreshToken).NotEmpty().MaximumLength(1000);
    }
}

public sealed class RevokeTokenRequestValidator : AbstractValidator<RevokeTokenRequest>
{
    public RevokeTokenRequestValidator()
    {
        RuleFor(request => request.RefreshToken).NotEmpty().MaximumLength(1000);
    }
}

public sealed class AdminUserQueryParametersValidator : AbstractValidator<AdminUserQueryParameters>
{
    public AdminUserQueryParametersValidator()
    {
        Include(new PagingValidator<AdminUserQueryParameters>());
        RuleFor(request => request.Search).MaximumLength(150);
        RuleFor(request => request.Role!.Value).IsInEnum().When(request => request.Role.HasValue);
    }
}

public sealed class AdminUserCreateRequestValidator : AbstractValidator<AdminUserCreateRequest>
{
    public AdminUserCreateRequestValidator()
    {
        RuleFor(request => request.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(request => request.Password).NotEmpty().MinimumLength(6).MaximumLength(100);
        RuleFor(request => request.FullName).NotEmpty().MaximumLength(150);
        RuleFor(request => request.Role).IsInEnum();
    }
}

public sealed class AdminUserUpdateRequestValidator : AbstractValidator<AdminUserUpdateRequest>
{
    public AdminUserUpdateRequestValidator()
    {
        RuleFor(request => request.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(request => request.FullName).NotEmpty().MaximumLength(150);
    }
}

public sealed class AdminUserChangeRoleRequestValidator : AbstractValidator<AdminUserChangeRoleRequest>
{
    public AdminUserChangeRoleRequestValidator()
    {
        RuleFor(request => request.Role).IsInEnum();
    }
}

public sealed class AdminUserChangeStatusRequestValidator : AbstractValidator<AdminUserChangeStatusRequest>
{
    public AdminUserChangeStatusRequestValidator()
    {
    }
}

public sealed class CategoryQueryParametersValidator : AbstractValidator<CategoryQueryParameters>
{
    public CategoryQueryParametersValidator()
    {
        Include(new PagingValidator<CategoryQueryParameters>());
        RuleFor(request => request.Search).MaximumLength(150);
    }
}

public sealed class CategoryCreateRequestValidator : AbstractValidator<CategoryCreateRequest>
{
    public CategoryCreateRequestValidator()
    {
        RuleFor(request => request.Name).NotEmpty().MaximumLength(150);
        RuleFor(request => request.Description).MaximumLength(500);
    }
}

public sealed class CategoryUpdateRequestValidator : AbstractValidator<CategoryUpdateRequest>
{
    public CategoryUpdateRequestValidator()
    {
        RuleFor(request => request.Name).NotEmpty().MaximumLength(150);
        RuleFor(request => request.Description).MaximumLength(500);
    }
}

public sealed class ProductQueryParametersValidator : AbstractValidator<ProductQueryParameters>
{
    private static readonly string[] SortFields = { "name", "price", "createdAt" };
    private static readonly string[] SortDirections = { "asc", "desc" };

    public ProductQueryParametersValidator()
    {
        Include(new PagingValidator<ProductQueryParameters>());
        RuleFor(request => request.Search).MaximumLength(150);
        RuleFor(request => request.CategoryId).NotEqual(Guid.Empty).When(request => request.CategoryId.HasValue);
        RuleFor(request => request.MinPrice).GreaterThanOrEqualTo(0).When(request => request.MinPrice.HasValue);
        RuleFor(request => request.MaxPrice).GreaterThanOrEqualTo(0).When(request => request.MaxPrice.HasValue);
        RuleFor(request => request)
            .Must(request => !request.MinPrice.HasValue
                || !request.MaxPrice.HasValue
                || request.MaxPrice.Value >= request.MinPrice.Value)
            .WithMessage("MaxPrice must be greater than or equal to MinPrice.")
            .WithName("maxPrice");
        RuleFor(request => request.SortBy)
            .Must(value => string.IsNullOrWhiteSpace(value)
                || SortFields.Contains(value, StringComparer.OrdinalIgnoreCase))
            .WithMessage("SortBy must be one of: name, price, createdAt.");
        RuleFor(request => request.SortDirection)
            .Must(value => string.IsNullOrWhiteSpace(value)
                || SortDirections.Contains(value, StringComparer.OrdinalIgnoreCase))
            .WithMessage("SortDirection must be asc or desc.");
    }
}

public sealed class ProductCreateRequestValidator : AbstractValidator<ProductCreateRequest>
{
    public ProductCreateRequestValidator()
    {
        RuleFor(request => request.CategoryId).NotEmpty();
        RuleFor(request => request.Name).NotEmpty().MaximumLength(150);
        RuleFor(request => request.Sku).NotEmpty().MaximumLength(80);
        RuleFor(request => request.Description).MaximumLength(1000);
        RuleFor(request => request.Price).GreaterThan(0);
        RuleFor(request => request.StockQuantity).GreaterThanOrEqualTo(0);
    }
}

public sealed class ProductUpdateRequestValidator : AbstractValidator<ProductUpdateRequest>
{
    public ProductUpdateRequestValidator()
    {
        RuleFor(request => request.CategoryId).NotEmpty();
        RuleFor(request => request.Name).NotEmpty().MaximumLength(150);
        RuleFor(request => request.Sku).NotEmpty().MaximumLength(80);
        RuleFor(request => request.Description).MaximumLength(1000);
        RuleFor(request => request.Price).GreaterThan(0);
        RuleFor(request => request.StockQuantity).GreaterThanOrEqualTo(0);
    }
}

public sealed class IncreaseStockRequestValidator : AbstractValidator<IncreaseStockRequest>
{
    public IncreaseStockRequestValidator()
    {
        RuleFor(request => request.Quantity).GreaterThan(0);
        RuleFor(request => request.Reason).NotEmpty().MaximumLength(500);
    }
}

public sealed class AdjustStockRequestValidator : AbstractValidator<AdjustStockRequest>
{
    public AdjustStockRequestValidator()
    {
        RuleFor(request => request.NewQuantity).GreaterThanOrEqualTo(0);
        RuleFor(request => request.Reason).NotEmpty().MaximumLength(500);
    }
}

public sealed class AddCartItemRequestValidator : AbstractValidator<AddCartItemRequest>
{
    public AddCartItemRequestValidator()
    {
        RuleFor(request => request.ProductId).NotEmpty();
        RuleFor(request => request.Quantity).GreaterThan(0);
    }
}

public sealed class UpdateCartItemRequestValidator : AbstractValidator<UpdateCartItemRequest>
{
    public UpdateCartItemRequestValidator()
    {
        RuleFor(request => request.Quantity).GreaterThan(0);
    }
}

public sealed class OrderQueryParametersValidator : AbstractValidator<OrderQueryParameters>
{
    public OrderQueryParametersValidator()
    {
        Include(new PagingValidator<OrderQueryParameters>());
        RuleFor(request => request.Status!.Value).IsInEnum().When(request => request.Status.HasValue);
    }
}

public sealed class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequest>
{
    public CreateOrderRequestValidator()
    {
        RuleFor(request => request.ShippingFullName).NotEmpty().MaximumLength(150);
        RuleFor(request => request.ShippingPhoneNumber).NotEmpty().MaximumLength(30);
        RuleFor(request => request.ShippingAddressLine).NotEmpty().MaximumLength(250);
        RuleFor(request => request.ShippingWard).NotEmpty().MaximumLength(100);
        RuleFor(request => request.ShippingDistrict).NotEmpty().MaximumLength(100);
        RuleFor(request => request.ShippingCity).NotEmpty().MaximumLength(100);
        RuleFor(request => request.ShippingCountry).MaximumLength(100);
        RuleFor(request => request.CouponCode).MaximumLength(80);
    }
}

public sealed class UpdateOrderStatusRequestValidator : AbstractValidator<UpdateOrderStatusRequest>
{
    public UpdateOrderStatusRequestValidator()
    {
        RuleFor(request => request.Status).IsInEnum();
    }
}

public sealed class PaymentQueryParametersValidator : AbstractValidator<PaymentQueryParameters>
{
    public PaymentQueryParametersValidator()
    {
        Include(new PagingValidator<PaymentQueryParameters>());
        RuleFor(request => request.OrderId).NotEqual(Guid.Empty).When(request => request.OrderId.HasValue);
        RuleFor(request => request.Status!.Value).IsInEnum().When(request => request.Status.HasValue);
    }
}

public sealed class SimulatePaymentRequestValidator : AbstractValidator<SimulatePaymentRequest>
{
    public SimulatePaymentRequestValidator()
    {
        RuleFor(request => request.SimulateResult)
            .NotEmpty()
            .Must(value => value.Equals("success", StringComparison.OrdinalIgnoreCase)
                || value.Equals("failed", StringComparison.OrdinalIgnoreCase))
            .WithMessage("SimulateResult must be success or failed.");
    }
}

public sealed class CouponQueryParametersValidator : AbstractValidator<CouponQueryParameters>
{
    public CouponQueryParametersValidator()
    {
        Include(new PagingValidator<CouponQueryParameters>());
        RuleFor(request => request.Search).MaximumLength(80);
    }
}

public sealed class CouponCreateRequestValidator : AbstractValidator<CouponCreateRequest>
{
    public CouponCreateRequestValidator()
    {
        RuleFor(request => request.Code).NotEmpty().MaximumLength(80);
        Include(new CouponMutationValidator<CouponCreateRequest>());
    }
}

public sealed class CouponUpdateRequestValidator : AbstractValidator<CouponUpdateRequest>
{
    public CouponUpdateRequestValidator()
    {
        RuleFor(request => request.Code).NotEmpty().MaximumLength(80);
        Include(new CouponMutationValidator<CouponUpdateRequest>());
    }
}

public sealed class CouponValidateRequestValidator : AbstractValidator<CouponValidateRequest>
{
    public CouponValidateRequestValidator()
    {
        RuleFor(request => request.Code).NotEmpty().MaximumLength(80);
        RuleFor(request => request.OrderAmount).GreaterThan(0);
    }
}

internal sealed class CouponMutationValidator<T> : AbstractValidator<T>
    where T : class
{
    public CouponMutationValidator()
    {
        RuleFor(request => GetDiscountType(request)).IsInEnum().WithName("discountType");
        RuleFor(request => GetDiscountValue(request))
            .GreaterThan(0)
            .WithName("discountValue");
        RuleFor(request => request)
            .Must(request => GetDiscountType(request) is not DiscountType.Percent and not DiscountType.Percentage
                || GetDiscountValue(request) <= 100)
            .WithMessage("Percent discount must not exceed 100.")
            .WithName("discountValue");
        RuleFor(request => GetEndDate(request))
            .GreaterThan(request => GetStartDate(request))
            .WithMessage("EndDate must be later than StartDate.")
            .WithName("endDate");
        RuleFor(request => GetUsageLimit(request)).GreaterThan(0).WithName("usageLimit");
        RuleFor(request => GetMinimumOrderAmount(request)).GreaterThanOrEqualTo(0).WithName("minimumOrderAmount");
    }

    private static DiscountType GetDiscountType(T request)
    {
        return request switch
        {
            CouponCreateRequest createRequest => createRequest.DiscountType,
            CouponUpdateRequest updateRequest => updateRequest.DiscountType,
            _ => default
        };
    }

    private static decimal GetDiscountValue(T request)
    {
        return request switch
        {
            CouponCreateRequest createRequest => createRequest.DiscountValue,
            CouponUpdateRequest updateRequest => updateRequest.DiscountValue,
            _ => default
        };
    }

    private static DateTimeOffset GetStartDate(T request)
    {
        return request switch
        {
            CouponCreateRequest createRequest => createRequest.StartDate,
            CouponUpdateRequest updateRequest => updateRequest.StartDate,
            _ => default
        };
    }

    private static DateTimeOffset GetEndDate(T request)
    {
        return request switch
        {
            CouponCreateRequest createRequest => createRequest.EndDate,
            CouponUpdateRequest updateRequest => updateRequest.EndDate,
            _ => default
        };
    }

    private static int GetUsageLimit(T request)
    {
        return request switch
        {
            CouponCreateRequest createRequest => createRequest.UsageLimit,
            CouponUpdateRequest updateRequest => updateRequest.UsageLimit,
            _ => default
        };
    }

    private static decimal GetMinimumOrderAmount(T request)
    {
        return request switch
        {
            CouponCreateRequest createRequest => createRequest.MinimumOrderAmount,
            CouponUpdateRequest updateRequest => updateRequest.MinimumOrderAmount,
            _ => default
        };
    }
}

internal sealed class PagingValidator<T> : AbstractValidator<T>
    where T : class
{
    public PagingValidator()
    {
        RuleFor(request => GetPageIndex(request))
            .GreaterThanOrEqualTo(1)
            .WithName("pageIndex");
        RuleFor(request => GetPageSize(request))
            .InclusiveBetween(1, 100)
            .WithName("pageSize");
    }

    private static int GetPageIndex(T request)
    {
        return request switch
        {
            AdminUserQueryParameters query => query.PageIndex,
            CategoryQueryParameters query => query.PageIndex,
            ProductQueryParameters query => query.PageIndex,
            OrderQueryParameters query => query.PageIndex,
            PaymentQueryParameters query => query.PageIndex,
            CouponQueryParameters query => query.PageIndex,
            _ => 1
        };
    }

    private static int GetPageSize(T request)
    {
        return request switch
        {
            AdminUserQueryParameters query => query.PageSize,
            CategoryQueryParameters query => query.PageSize,
            ProductQueryParameters query => query.PageSize,
            OrderQueryParameters query => query.PageSize,
            PaymentQueryParameters query => query.PageSize,
            CouponQueryParameters query => query.PageSize,
            _ => 10
        };
    }
}
