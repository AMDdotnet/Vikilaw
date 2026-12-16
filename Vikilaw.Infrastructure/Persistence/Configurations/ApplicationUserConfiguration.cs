using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vikilaw.Domain.Entities;
using Vikilaw.Infrastructure.Identity;

namespace Vikilaw.Infrastructure.Persistence.Configurations;

public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.HasOne(x => x.Lawyer)
            .WithOne()
            .HasForeignKey<Lawyer>(x => x.Id)
            .HasConstraintName("FK_Lawyers_AspNetUsers_Id")
            .OnDelete(DeleteBehavior.Restrict);
    }
}