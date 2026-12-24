using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Vikilaw.Application.Abstractions.Persistence;
using Vikilaw.Application.Abstractions.Security;
using Vikilaw.Application.Identity;
using Vikilaw.Infrastructure.Identity;
using Vikilaw.Infrastructure.Persistence;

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
                "Connection string 'DefaultConnection' is not configured. " +
                "Set it with: dotnet user-secrets set \"ConnectionStrings:DefaultConnection\" \"<value>\" --project Vikilaw.Web");
        }

        // Use Caseها هر عملیات را با یک DbContext کوتاه‌عمر از Factory انجام می‌دهند.
        services.AddDbContextFactory<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        // ASP.NET Core Identity (Stores) به یک DbContext اسکوپ‌دار نیاز دارد؛
        // آن را از همان Factory می‌سازیم تا Options و تنظیمات یکسان بماند.
        services.AddScoped(serviceProvider =>
            serviceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContext());

        services.TryAddSingleton(TimeProvider.System);

        // Identity
        services.AddIdentityCore<ApplicationUser>(options =>
        {
            // زیرساخت ایمیل در MVP وجود ندارد؛ تأیید ایمیل فعال نیست.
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

        // پیاده‌سازی Abstractionهای Application
        services.AddScoped<ILawyerRegistrar, LawyerRegistrar>();
        services.AddScoped<ILawyerProfileStore, LawyerProfileStore>();

        return services;
    }
}
