using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vikilaw.Domain.Entities;

namespace Vikilaw.Infrastructure.Persistence.Configurations;

public class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.ToTable("Documents");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.OriginalFileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.StorageKey)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.ContentType)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.SizeBytes)
            .IsRequired();

        builder.Property(x => x.Hash)
            .HasMaxLength(128);

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.Property(x => x.UploadedAtUtc)
            .IsRequired();


        builder.HasOne<Matter>()
            .WithMany()
            .HasForeignKey(x => new { x.LawyerId, x.MatterId })
            .HasPrincipalKey(x => new { x.LawyerId, x.Id })
            .HasConstraintName("FK_Documents_Matters_LawyerId_MatterId")
            .OnDelete(DeleteBehavior.Restrict);


        builder.HasIndex(x => x.StorageKey)
            .IsUnique()
            .HasDatabaseName("UX_Documents_StorageKey");

        builder.HasIndex(x => new { x.LawyerId, x.MatterId, x.UploadedAtUtc })
            .HasDatabaseName("IX_Documents_LawyerId_MatterId_UploadedAtUtc");

        builder.HasIndex(x => new { x.LawyerId, x.OriginalFileName })
            .HasDatabaseName("IX_Documents_LawyerId_OriginalFileName");
    }
}