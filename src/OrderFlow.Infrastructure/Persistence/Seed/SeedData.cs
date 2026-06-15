using OrderFlow.Domain.Entities;
using OrderFlow.Domain.Enums;

namespace OrderFlow.Infrastructure.Persistence.Seed;

internal static class SeedData
{
    internal static readonly DateTimeOffset SeededAt = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    internal static readonly Guid AdminUserId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    internal static readonly Guid StaffUserId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    internal static readonly Guid CustomerUserId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    internal static readonly Guid CustomerCartId = Guid.Parse("44444444-4444-4444-4444-444444444444");

    internal static readonly Guid ElectronicsCategoryId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1");
    internal static readonly Guid AccessoriesCategoryId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa2");
    internal static readonly Guid HomeOfficeCategoryId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa3");

    internal static readonly Guid KeyboardProductId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1");
    internal static readonly Guid MouseProductId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb2");
    internal static readonly Guid HeadsetProductId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb3");

    internal static readonly Guid WelcomeCouponId = Guid.Parse("cccccccc-cccc-cccc-cccc-ccccccccccc1");
    internal static readonly Guid FixedCouponId = Guid.Parse("cccccccc-cccc-cccc-cccc-ccccccccccc2");

    private const string AdminPasswordHash = "$2a$11$7CHQm/K4wkTqWa5am8AQbeXE1zERzoPQNIEW4GpvZtyfRoFDxdic6";
    private const string StaffPasswordHash = "$2a$11$AZq7y.UIEA.t0jZKxvSdEuIla1sayRkIIvbbXEMg0nFdbh6l.WeMi";
    private const string CustomerPasswordHash = "$2a$11$wwL7XM2V5AvAHAv2504NDu.mfL0McC3K//Wtwh.ywSAq7NjDclKzm";

    internal static object[] Users => new object[]
    {
        new
        {
            Id = AdminUserId,
            Email = "admin@orderflow.local",
            PasswordHash = AdminPasswordHash,
            FullName = "OrderFlow Admin",
            Role = UserRole.Admin,
            IsActive = true,
            CreatedAt = SeededAt,
            UpdatedAt = (DateTimeOffset?)null,
            IsDeleted = false,
            DeletedAt = (DateTimeOffset?)null,
            LastLoginAt = (DateTimeOffset?)null
        },
        new
        {
            Id = StaffUserId,
            Email = "staff@orderflow.local",
            PasswordHash = StaffPasswordHash,
            FullName = "OrderFlow Staff",
            Role = UserRole.Staff,
            IsActive = true,
            CreatedAt = SeededAt,
            UpdatedAt = (DateTimeOffset?)null,
            IsDeleted = false,
            DeletedAt = (DateTimeOffset?)null,
            LastLoginAt = (DateTimeOffset?)null
        },
        new
        {
            Id = CustomerUserId,
            Email = "customer@orderflow.local",
            PasswordHash = CustomerPasswordHash,
            FullName = "OrderFlow Customer",
            Role = UserRole.Customer,
            IsActive = true,
            CreatedAt = SeededAt,
            UpdatedAt = (DateTimeOffset?)null,
            IsDeleted = false,
            DeletedAt = (DateTimeOffset?)null,
            LastLoginAt = (DateTimeOffset?)null
        }
    };

    internal static Category[] Categories => new[]
    {
        new Category("Electronics", "Devices and electronic products"),
        new Category("Accessories", "Useful accessories for daily work"),
        new Category("Home Office", "Products for a productive workspace")
    };

    internal static object[] CategoryRows => new object[]
    {
        new
        {
            Id = ElectronicsCategoryId,
            Name = "Electronics",
            Description = "Devices and electronic products",
            IsActive = true,
            CreatedAt = SeededAt,
            UpdatedAt = (DateTimeOffset?)null,
            IsDeleted = false,
            DeletedAt = (DateTimeOffset?)null
        },
        new
        {
            Id = AccessoriesCategoryId,
            Name = "Accessories",
            Description = "Useful accessories for daily work",
            IsActive = true,
            CreatedAt = SeededAt,
            UpdatedAt = (DateTimeOffset?)null,
            IsDeleted = false,
            DeletedAt = (DateTimeOffset?)null
        },
        new
        {
            Id = HomeOfficeCategoryId,
            Name = "Home Office",
            Description = "Products for a productive workspace",
            IsActive = true,
            CreatedAt = SeededAt,
            UpdatedAt = (DateTimeOffset?)null,
            IsDeleted = false,
            DeletedAt = (DateTimeOffset?)null
        }
    };

    internal static object[] Products => new object[]
    {
        new
        {
            Id = KeyboardProductId,
            CategoryId = AccessoriesCategoryId,
            Name = "Mechanical Keyboard",
            Sku = "KEY-001",
            Description = "Compact mechanical keyboard for developers",
            Price = 1200000m,
            StockQuantity = 50,
            IsActive = true,
            CreatedAt = SeededAt,
            UpdatedAt = (DateTimeOffset?)null,
            IsDeleted = false,
            DeletedAt = (DateTimeOffset?)null
        },
        new
        {
            Id = MouseProductId,
            CategoryId = AccessoriesCategoryId,
            Name = "Wireless Mouse",
            Sku = "MOU-001",
            Description = "Ergonomic wireless mouse",
            Price = 450000m,
            StockQuantity = 75,
            IsActive = true,
            CreatedAt = SeededAt,
            UpdatedAt = (DateTimeOffset?)null,
            IsDeleted = false,
            DeletedAt = (DateTimeOffset?)null
        },
        new
        {
            Id = HeadsetProductId,
            CategoryId = ElectronicsCategoryId,
            Name = "Noise Cancelling Headset",
            Sku = "HED-001",
            Description = "Headset for meetings and focused work",
            Price = 1800000m,
            StockQuantity = 30,
            IsActive = true,
            CreatedAt = SeededAt,
            UpdatedAt = (DateTimeOffset?)null,
            IsDeleted = false,
            DeletedAt = (DateTimeOffset?)null
        }
    };

    internal static object[] Coupons => new object[]
    {
        new
        {
            Id = WelcomeCouponId,
            Code = "WELCOME10",
            DiscountType = DiscountType.Percentage,
            DiscountValue = 10m,
            StartDate = SeededAt,
            EndDate = new DateTimeOffset(2027, 12, 31, 23, 59, 59, TimeSpan.Zero),
            UsageLimit = 100,
            UsedCount = 0,
            MinimumOrderAmount = 500000m,
            IsActive = true,
            CreatedAt = SeededAt,
            UpdatedAt = (DateTimeOffset?)null,
            IsDeleted = false,
            DeletedAt = (DateTimeOffset?)null
        },
        new
        {
            Id = FixedCouponId,
            Code = "SAVE50K",
            DiscountType = DiscountType.FixedAmount,
            DiscountValue = 50000m,
            StartDate = SeededAt,
            EndDate = new DateTimeOffset(2027, 12, 31, 23, 59, 59, TimeSpan.Zero),
            UsageLimit = 50,
            UsedCount = 0,
            MinimumOrderAmount = 300000m,
            IsActive = true,
            CreatedAt = SeededAt,
            UpdatedAt = (DateTimeOffset?)null,
            IsDeleted = false,
            DeletedAt = (DateTimeOffset?)null
        }
    };

    internal static object[] Carts => new object[]
    {
        new
        {
            Id = CustomerCartId,
            UserId = CustomerUserId,
            CreatedAt = SeededAt,
            UpdatedAt = (DateTimeOffset?)null,
            IsDeleted = false,
            DeletedAt = (DateTimeOffset?)null
        }
    };
}
