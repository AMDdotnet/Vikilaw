using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Vikilaw.Infrastructure.Persistence;

namespace CRUD.Infrastrocture.Persistence
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

            optionsBuilder.UseNpgsql(
                "Server=localhost;Port=1985;Userid=postgres;Password=ahmadkh88;Pooling=true;Minimum Pool Size=10;Maximum Pool Size=100;Timeout=5;Database=VikilawDb;"
                );

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
