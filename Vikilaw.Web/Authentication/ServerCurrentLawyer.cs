using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Vikilaw.Application.Abstractions.CurrentUser;
using Vikilaw.Application.Common.Exceptions;

namespace Vikilaw.Web.Authentication;

/// <summary>
/// شناسه‌ی وکیل را از وضعیت احراز هویت سمت سرور (AuthenticationStateProvider) می‌خواند.
/// از HttpContext مستقیم استفاده نمی‌شود، چون در طول عمر یک Circuit بلندمدت Blazor
/// ممکن است در دسترس نباشد. در Static SSR و Interactive Server هر دو کار می‌کند.
/// Lawyer.Id برابر شناسه‌ی حساب Identity است؛ پس Claim شناسه‌ی کاربر همان LawyerId است.
/// </summary>
internal sealed class ServerCurrentLawyer(AuthenticationStateProvider authenticationStateProvider) : ICurrentLawyer
{
    public async ValueTask<Guid> GetLawyerIdAsync(CancellationToken cancellationToken = default)
    {
        var authenticationState = await authenticationStateProvider.GetAuthenticationStateAsync();
        var principal = authenticationState.User;

        if (principal.Identity?.IsAuthenticated != true)
        {
            throw new NotAuthenticatedException();
        }

        var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userId, out var lawyerId) || lawyerId == Guid.Empty)
        {
            throw new NotAuthenticatedException("The authenticated user does not have a valid identifier.");
        }

        return lawyerId;
    }
}
