using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vikilaw.Domain.Entities;

namespace Vikilaw.Infrastructure.Persistence.Configurations;

public class ReminderConfiguration : IEntityTypeConfiguration<Reminder>
{
    private const string PendingFilter = "\"Status\" = 1";

    public void Configure(EntityTypeBuilder<Reminder> builder)
    {
        builder.ToTable("Reminders");

        builder.HasKey(x => x.Id);

        builder.HasAlternateKey(x => new { x.LawyerId, x.Id })
            .HasName("AK_Reminders_LawyerId_Id");

        builder.Property(x => x.TriggerAtUtc)
            .IsRequired();

        builder.Property(x => x.Status)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();


        builder.HasOne<MatterEvent>()
            .WithMany()
            .HasForeignKey(x => new { x.LawyerId, x.EventId })
            .HasPrincipalKey(x => new { x.LawyerId, x.Id })
            .HasConstraintName("FK_Reminders_MatterEvents_LawyerId_EventId")
            .OnDelete(DeleteBehavior.Restrict);


        builder.HasIndex(x => x.TriggerAtUtc)
            .HasFilter(PendingFilter)
            .HasDatabaseName("IX_Reminders_Pending_TriggerAtUtc");

        builder.HasIndex(x => new { x.EventId, x.TriggerAtUtc })
            .IsUnique()
            .HasFilter(PendingFilter)
            .HasDatabaseName("UX_Reminders_EventId_TriggerAtUtc_Pending");

        builder.HasIndex(x => new { x.LawyerId, x.Status, x.TriggerAtUtc })
            .HasDatabaseName("IX_Reminders_LawyerId_Status_TriggerAtUtc");
    }
}