using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Vikilaw.Application.Abstractions.CurrentUser;
using Vikilaw.Application.Common.Exceptions;

namespace Vikilaw.Web.Authentication;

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
