using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vikilaw.Domain.Entities;

namespace Vikilaw.Infrastructure.Persistence.Configurations;

public class MatterClientConfiguration : IEntityTypeConfiguration<MatterClient>
{
    public void Configure(EntityTypeBuilder<MatterClient> builder)
    {
        builder.ToTable("MatterClients");

        builder.HasKey(x => new { x.MatterId, x.ClientId });

        builder.Property(x => x.RoleInMatter)
            .HasMaxLength(100);

        builder.Property(x => x.Notes)
            .HasMaxLength(2000);


        builder.HasOne<Matter>()
            .WithMany()
            .HasForeignKey(x => new { x.LawyerId, x.MatterId })
            .HasPrincipalKey(x => new { x.LawyerId, x.Id })
            .HasConstraintName("FK_MatterClients_Matters_LawyerId_MatterId")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Client>()
            .WithMany()
            .HasForeignKey(x => new { x.LawyerId, x.ClientId })
            .HasPrincipalKey(x => new { x.LawyerId, x.Id })
            .HasConstraintName("FK_MatterClients_Clients_LawyerId_ClientId")
            .OnDelete(DeleteBehavior.Restrict);
    }
}