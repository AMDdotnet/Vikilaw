using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Vikilaw.Domain.Entities;
using Vikilaw.Infrastructure.Identity;
using Vikilaw.Infrastructure.Persistence.Converters;

namespace Vikilaw.Infrastructure.Persistence
{
    public class AppDbContext(DbContextOptions<AppDbContext> options)
        : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
    {
        public DbSet<Lawyer> Lawyers => Set<Lawyer>();
        public DbSet<Client> Clients => Set<Client>();
        public DbSet<Matter> Matters => Set<Matter>();
        public DbSet<MatterClient> MatterClients => Set<MatterClient>();
        public DbSet<Document> Documents => Set<Document>();
        public DbSet<MatterEvent> MatterEvents => Set<MatterEvent>();
        public DbSet<Reminder> Reminders => Set<Reminder>();
        public DbSet<Notification> Notifications => Set<Notification>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<DateTimeOffset>()
                .HaveConversion<UtcDateTimeOffsetConverter>();

            configurationBuilder.Properties<DateTimeOffset?>()
                .HaveConversion<NullableUtcDateTimeOffsetConverter>();
        }
    }
}
