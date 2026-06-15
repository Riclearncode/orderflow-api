using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderFlow.Domain.Entities;
using OrderFlow.Infrastructure.Persistence.Seed;

namespace OrderFlow.Infrastructure.Persistence.Configurations;

public sealed class CartConfiguration : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> builder)
    {
        builder.ToTable("Carts");

        builder.HasKey(cart => cart.Id);

        builder.Property(cart => cart.CreatedAt)
            .IsRequired();

        builder.Property(cart => cart.IsDeleted)
            .HasDefaultValue(false);

        builder.HasOne<User>()
            .WithOne()
            .HasForeignKey<Cart>(cart => cart.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(cart => cart.UserId)
            .IsUnique();

        builder.HasMany(cart => cart.Items)
            .WithOne()
            .HasForeignKey(cartItem => cartItem.CartId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Navigation(cart => cart.Items)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasData(SeedData.Carts);
    }
}
