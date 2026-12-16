using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vikilaw.Domain.Entities;

namespace Vikilaw.Infrastructure.Persistence.Configurations;

public class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.ToTable("Clients");

        builder.HasKey(x => x.Id);

        builder.HasAlternateKey(x => new { x.LawyerId, x.Id })
            .HasName("AK_Clients_LawyerId_Id");

        builder.Property(x => x.FirstName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.LastName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.NationalId)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(x => x.PhoneNumber)
            .HasMaxLength(20);

        builder.Property(x => x.Email)
            .HasMaxLength(256);

        builder.Property(x => x.Address)
            .HasMaxLength(500);

        builder.Property(x => x.Notes)
            .HasMaxLength(2000);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();


        builder.HasOne<Lawyer>()
            .WithMany()
            .HasForeignKey(x => x.LawyerId)
            .HasConstraintName("FK_Clients_Lawyers_LawyerId")
            .OnDelete(DeleteBehavior.Restrict);


        builder.HasIndex(x => new { x.LawyerId, x.LastName, x.FirstName })
            .HasDatabaseName("IX_Clients_LawyerId_LastName_FirstName");

        builder.HasIndex(x => new { x.LawyerId, x.PhoneNumber })
            .HasDatabaseName("IX_Clients_LawyerId_PhoneNumber");

        builder.HasIndex(x => new { x.LawyerId, x.NationalId })
            .IsUnique()
            .HasFilter("\"ArchivedAtUtc\" IS NULL")
            .HasDatabaseName("UX_Clients_LawyerId_NationalId_Active");
    }
}