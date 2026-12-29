using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vikilaw.Domain.Entities;

namespace Vikilaw.Infrastructure.Persistence.Configurations;

public class MatterConfiguration : IEntityTypeConfiguration<Matter>
{
    public void Configure(EntityTypeBuilder<Matter> builder)
    {
        builder.ToTable("Matters");

        builder.HasKey(x => x.Id);

        builder.HasAlternateKey(x => new { x.LawyerId, x.Id })
            .HasName("AK_Matters_LawyerId_Id");

        builder.Property(x => x.ArchiveNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.CaseNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(x => x.Description)
            .HasMaxLength(4000);

        builder.Property(x => x.Subject)
            .HasMaxLength(300);

        builder.Property(x => x.Status)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();


        builder.HasOne<Lawyer>()
            .WithMany()
            .HasForeignKey(x => x.LawyerId)
            .HasConstraintName("FK_Matters_Lawyers_LawyerId")
            .OnDelete(DeleteBehavior.Restrict);


        builder.HasIndex(x => new { x.LawyerId, x.ArchiveNumber })
            .IsUnique()
            .HasDatabaseName("UX_Matters_LawyerId_ArchiveNumber");

        builder.HasIndex(x => new { x.LawyerId, x.CaseNumber })
            .IsUnique()
            .HasDatabaseName("IX_Matters_LawyerId_CaseNumber");

        builder.HasIndex(x => new { x.LawyerId, x.Status })
            .HasDatabaseName("IX_Matters_LawyerId_Status");

        builder.HasIndex(x => new { x.LawyerId, x.CreatedAtUtc })
            .HasDatabaseName("IX_Matters_LawyerId_CreatedAtUtc");
    }
}