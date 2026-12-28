using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vikilaw.Application.Abstractions.Security;
using Vikilaw.Application.Common;
using Vikilaw.Application.Identity.Commands;
using Vikilaw.Domain.Entities;

namespace Vikilaw.Infrastructure.Identity;

internal sealed class LawyerRegistrar(
    UserManager<ApplicationUser> userManager,
    TimeProvider timeProvider,
    ILogger<LawyerRegistrar> logger) : ILawyerRegistrar
{
    public async Task<Result<Guid>> RegisterAsync(
        RegisterLawyerCommand command,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var id = Guid.CreateVersion7();

        var user = new ApplicationUser
        {
            Id = id,
            UserName = command.Email,
            Email = command.Email,
            Lawyer = new Lawyer
            {
                Id = id,
                FirstName = command.FirstName,
                LastName = command.LastName,
                TimeZoneId = command.TimeZoneId,
                CreatedAtUtc = timeProvider.GetUtcNow(),
                IsActive = true,
            },
        };

        try
        {
            var result = await userManager.CreateAsync(user, command.Password);

            if (!result.Succeeded)
            {
                return Result<Guid>.Failure(
                    result.Errors.Select(x => x.Description).Distinct());
            }

            return Result<Guid>.Success(id);
        }
        catch (DbUpdateException exception)
        {
            logger.LogWarning(exception, "Lawyer registration failed while saving to the database.");

            return Result<Guid>.Failure("ثبت‌نام انجام نشد. اگر قبلاً با این ایمیل ثبت‌نام کرده‌اید وارد شوید، در غیر این صورت دوباره تلاش کنید.");
        }
    }
}
