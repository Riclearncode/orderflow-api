using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderFlow.Domain.Entities;
using OrderFlow.Infrastructure.Persistence.Seed;

namespace OrderFlow.Infrastructure.Persistence.Configurations;

public sealed class CouponConfiguration : IEntityTypeConfiguration<Coupon>
{
    public void Configure(EntityTypeBuilder<Coupon> builder)
    {
        builder.ToTable("Coupons");

        builder.HasKey(coupon => coupon.Id);

        builder.Property(coupon => coupon.Code)
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(coupon => coupon.Code)
            .IsUnique();

        builder.Property(coupon => coupon.DiscountType)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(coupon => coupon.DiscountValue)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(coupon => coupon.MinimumOrderAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(coupon => coupon.UsageLimit)
            .IsRequired();

        builder.Property(coupon => coupon.UsedCount)
            .IsRequired();

        builder.Property(coupon => coupon.IsActive)
            .HasDefaultValue(true);

        builder.Property(coupon => coupon.CreatedAt)
            .IsRequired();

        builder.Property(coupon => coupon.IsDeleted)
            .HasDefaultValue(false);

        builder.HasData(SeedData.Coupons);
    }
}
