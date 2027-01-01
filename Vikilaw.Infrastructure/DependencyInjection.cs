using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Vikilaw.Application.Abstractions.Persistence;
using Vikilaw.Application.Abstractions.Security;
using Vikilaw.Application.Abstractions.Storage;
using Vikilaw.Application.Identity;
using Vikilaw.Infrastructure.Identity;
using Vikilaw.Infrastructure.Persistence;
using Vikilaw.Infrastructure.Storage;

namespace Vikilaw.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        var connectionString = configuration
            .GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is not configured. ");
        }

        services.AddDbContextFactory<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped(serviceProvider =>
            serviceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContext());

        services.TryAddSingleton(TimeProvider.System);

        // Identity
        services.AddIdentityCore<ApplicationUser>(options =>
        {
            options.SignIn.RequireConfirmedAccount = false;
            options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;

            options.User.RequireUniqueEmail = true;

            options.Password.RequiredLength = IdentityRules.PasswordMinLength;
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireNonAlphanumeric = false;

            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        })
        .AddEntityFrameworkStores<AppDbContext>()
        .AddSignInManager()
        .AddErrorDescriber<PersianIdentityErrorDescriber>();

        services.AddScoped<ILawyerRegistrar, LawyerRegistrar>();
        services.AddScoped<ILawyerProfileStore, LawyerProfileStore>();
        services.AddScoped<IClientStore, ClientStore>();
        services.AddScoped<IMatterStore, MatterStore>();
        services.AddScoped<IDocumentStore, DocumentStore>();

        // File storage
        services.Configure<S3StorageOptions>(configuration.GetSection(S3StorageOptions.SectionName));
        services.AddSingleton<IFileStorage, S3FileStorage>();

        return services;
    }
}
