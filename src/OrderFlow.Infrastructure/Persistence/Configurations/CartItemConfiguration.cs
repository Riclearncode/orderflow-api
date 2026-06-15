using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderFlow.Domain.Entities;

namespace OrderFlow.Infrastructure.Persistence.Configurations;

public sealed class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
{
    public void Configure(EntityTypeBuilder<CartItem> builder)
    {
        builder.ToTable("CartItems");

        builder.HasKey(cartItem => cartItem.Id);

        builder.Property(cartItem => cartItem.ProductName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(cartItem => cartItem.UnitPrice)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(cartItem => cartItem.Quantity)
            .IsRequired();

        builder.Ignore(cartItem => cartItem.LineTotal);

        builder.Property(cartItem => cartItem.CreatedAt)
            .IsRequired();

        builder.HasOne<Cart>()
            .WithMany(cart => cart.Items)
            .HasForeignKey(cartItem => cartItem.CartId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(cartItem => cartItem.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
