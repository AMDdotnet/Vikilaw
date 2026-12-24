using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vikilaw.Domain.Entities;

namespace Vikilaw.Infrastructure.Persistence.Configurations;

public class MatterEventConfiguration : IEntityTypeConfiguration<MatterEvent>
{
    public void Configure(EntityTypeBuilder<MatterEvent> builder)
    {
        builder.ToTable("MatterEvents", t =>
        {
            t.HasCheckConstraint(
                "CK_MatterEvents_EndAtUtc_After_StartAtUtc",
                "\"EndAtUtc\" IS NULL OR \"EndAtUtc\" >= \"StartAtUtc\"");
        });

        builder.HasKey(x => x.Id);

        builder.HasAlternateKey(x => new { x.LawyerId, x.Id })
            .HasName("AK_MatterEvents_LawyerId_Id");

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(x => x.Description)
            .HasMaxLength(2000);

        builder.Property(x => x.Type)
            .IsRequired();

        builder.Property(x => x.Status)
            .IsRequired();

        builder.Property(x => x.StartAtUtc)
            .IsRequired();

        builder.Property(x => x.TimeZoneId)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();


        builder.HasOne<Lawyer>()
            .WithMany()
            .HasForeignKey(x => x.LawyerId)
            .HasConstraintName("FK_MatterEvents_Lawyers_LawyerId")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Matter>()
            .WithMany()
            .HasForeignKey(x => new { x.LawyerId, x.MatterId })
            .HasPrincipalKey(x => new { x.LawyerId, x.Id })
            .HasConstraintName("FK_MatterEvents_Matters_LawyerId_MatterId")
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);


        builder.HasIndex(x => new { x.LawyerId, x.StartAtUtc })
            .HasDatabaseName("IX_MatterEvents_LawyerId_StartAtUtc");

        builder.HasIndex(x => new { x.LawyerId, x.MatterId, x.StartAtUtc })
            .HasDatabaseName("IX_MatterEvents_LawyerId_MatterId_StartAtUtc");
    }
}