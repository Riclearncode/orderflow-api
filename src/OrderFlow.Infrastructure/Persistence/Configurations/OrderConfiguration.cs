using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderFlow.Domain.Entities;

namespace OrderFlow.Infrastructure.Persistence.Configurations;

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");

        builder.HasKey(order => order.Id);

        builder.Property(order => order.OrderNumber)
            .HasMaxLength(40)
            .IsRequired();

        builder.HasIndex(order => order.OrderNumber)
            .IsUnique();

        builder.Property(order => order.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(order => order.TotalAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(order => order.DiscountAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(order => order.FinalAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(order => order.Currency)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(order => order.CreatedAt)
            .IsRequired();

        builder.Property(order => order.IsDeleted)
            .HasDefaultValue(false);

        builder.OwnsOne(order => order.ShippingAddress, address =>
        {
            address.Property(value => value.FullName)
                .HasColumnName("ShippingFullName")
                .HasMaxLength(150)
                .IsRequired();

            address.Property(value => value.PhoneNumber)
                .HasColumnName("ShippingPhoneNumber")
                .HasMaxLength(30)
                .IsRequired();

            address.Property(value => value.AddressLine)
                .HasColumnName("ShippingAddressLine")
                .HasMaxLength(250)
                .IsRequired();

            address.Property(value => value.Ward)
                .HasColumnName("ShippingWard")
                .HasMaxLength(100)
                .IsRequired();

            address.Property(value => value.District)
                .HasColumnName("ShippingDistrict")
                .HasMaxLength(100)
                .IsRequired();

            address.Property(value => value.City)
                .HasColumnName("ShippingCity")
                .HasMaxLength(100)
                .IsRequired();

            address.Property(value => value.Country)
                .HasColumnName("ShippingCountry")
                .HasMaxLength(100)
                .IsRequired();
        });

        builder.Navigation(order => order.ShippingAddress)
            .IsRequired();

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(order => order.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Coupon>()
            .WithMany()
            .HasForeignKey(order => order.CouponId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(order => order.Items)
            .WithOne()
            .HasForeignKey(orderItem => orderItem.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Navigation(order => order.Items)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
