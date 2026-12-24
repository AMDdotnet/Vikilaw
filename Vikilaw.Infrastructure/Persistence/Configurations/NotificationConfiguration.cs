using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vikilaw.Domain.Entities;

namespace Vikilaw.Infrastructure.Persistence.Configurations;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("Notifications");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(x => x.Message)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();


        builder.HasOne<Reminder>()
            .WithMany()
            .HasForeignKey(x => new { x.LawyerId, x.ReminderId })
            .HasPrincipalKey(x => new { x.LawyerId, x.Id })
            .HasConstraintName("FK_Notifications_Reminders_LawyerId_ReminderId")
            .OnDelete(DeleteBehavior.Restrict);


        builder.HasIndex(x => x.ReminderId)
            .IsUnique()
            .HasDatabaseName("UX_Notifications_ReminderId");

        builder.HasIndex(x => new { x.LawyerId, x.CreatedAtUtc })
            .HasDatabaseName("IX_Notifications_LawyerId_CreatedAtUtc");

        builder.HasIndex(x => x.LawyerId)
            .HasFilter("\"ReadAtUtc\" IS NULL")
            .HasDatabaseName("IX_Notifications_LawyerId_Unread");
    }
}