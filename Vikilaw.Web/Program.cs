using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Vikilaw.Application;
using Vikilaw.Application.Abstractions.CurrentUser;
using Vikilaw.Infrastructure;
using Vikilaw.Web.Authentication;
using Vikilaw.Web.Components;
using Vikilaw.Web.Components.Account;
using Vikilaw.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Blazor Web App (Global Interactive Server)
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Authentication / Authorization
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

builder.Services.AddAuthorization();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.Cookie.Name = "Vikilaw.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;
    options.ExpireTimeSpan = TimeSpan.FromDays(14);
    options.SlidingExpiration = true;
});

// Rate limiting: فقط روی POST صفحات Login و Register (بخش ۱۳.۱ مستند Instructions).
// پشت Reverse Proxy باید ForwardedHeaders پیکربندی شود تا IP واقعی کلاینت دیده شود (فاز استقرار).
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
    {
        var path = httpContext.Request.Path;

        var isSensitiveAccountPost =
            HttpMethods.IsPost(httpContext.Request.Method) &&
            (path.StartsWithSegments("/Account/Login", StringComparison.OrdinalIgnoreCase) ||
             path.StartsWithSegments("/Account/Register", StringComparison.OrdinalIgnoreCase));

        if (!isSensitiveAccountPost)
        {
            return RateLimitPartition.GetNoLimiter("not-limited");
        }

        var clientAddress = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        return RateLimitPartition.GetFixedWindowLimiter(
            clientAddress,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true,
            });
    });
});

// Application / Infrastructure
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<ICurrentLawyer, ServerCurrentLawyer>();
builder.Services.AddScoped<PersianDateFormatter>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Endpoint خروج (Logout) که صفحه‌های Identity به آن نیاز دارند.
app.MapAdditionalIdentityEndpoints();

app.Run();
