using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using OrderFlow.Application.Services.Implementations;
using OrderFlow.Application.Services.Interfaces;

namespace OrderFlow.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(_ => { }, typeof(AssemblyReference).Assembly);
        services.AddValidatorsFromAssembly(typeof(AssemblyReference).Assembly);
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAdminUserService, AdminUserService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IInventoryService, InventoryService>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<ICouponService, CouponService>();
        services.AddScoped<INotificationJobService, NotificationJobService>();
        services.AddScoped<IOrderExpirationJobService, OrderExpirationJobService>();
        services.AddScoped<IDashboardService, DashboardService>();

        return services;
    }
}
