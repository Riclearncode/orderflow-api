using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderFlow.Domain.Entities;

namespace OrderFlow.Infrastructure.Persistence.Configurations;

public sealed class NotificationLogConfiguration : IEntityTypeConfiguration<NotificationLog>
{
    public void Configure(EntityTypeBuilder<NotificationLog> builder)
    {
        builder.ToTable("NotificationLogs");

        builder.HasKey(log => log.Id);

        builder.Property(log => log.Channel)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(log => log.Recipient)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(log => log.Subject)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(log => log.Message)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(log => log.CreatedAt)
            .IsRequired();

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(log => log.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne<Order>()
            .WithMany()
            .HasForeignKey(log => log.OrderId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
