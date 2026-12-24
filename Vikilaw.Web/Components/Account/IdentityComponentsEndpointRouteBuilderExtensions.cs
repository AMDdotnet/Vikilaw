using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Vikilaw.Infrastructure.Identity;

namespace Microsoft.AspNetCore.Routing
{
    internal static class IdentityComponentsEndpointRouteBuilderExtensions
    {
        // Endpointهای مورد نیاز صفحه‌های Identity در /Components/Account/Pages.
        // ورود خارجی، Passkey، 2FA و دانلود/حذف داده‌ی شخصی خارج از محدوده‌ی MVP هستند و حذف شده‌اند.
        public static IEndpointConventionBuilder MapAdditionalIdentityEndpoints(this IEndpointRouteBuilder endpoints)
        {
            ArgumentNullException.ThrowIfNull(endpoints);

            var accountGroup = endpoints.MapGroup("/Account");

            accountGroup.MapPost("/Logout", async (
                [FromServices] SignInManager<ApplicationUser> signInManager,
                [FromForm] string returnUrl) =>
            {
                await signInManager.SignOutAsync();
                return TypedResults.LocalRedirect($"~/{returnUrl}");
            });

            return accountGroup;
        }
    }
}
