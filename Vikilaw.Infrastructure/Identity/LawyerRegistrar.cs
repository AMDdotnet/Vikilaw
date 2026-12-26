using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vikilaw.Application.Abstractions.Security;
using Vikilaw.Application.Common;
using Vikilaw.Application.Identity.Commands;
using Vikilaw.Domain.Entities;

namespace Vikilaw.Infrastructure.Identity;

/// <summary>
/// حساب Identity و پروفایل Lawyer را در یک SaveChanges (یک تراکنش دیتابیس) ذخیره می‌کند:
/// Lawyer به‌صورت Navigation به ApplicationUser وصل می‌شود و UserManager.CreateAsync
/// هر دو را با هم Insert می‌کند؛ پس حساب بدون پروفایل ساخته نمی‌شود.
/// </summary>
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

        // Shared Primary Key: شناسه‌ی Lawyer دقیقاً برابر شناسه‌ی حساب Identity است.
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
            // مثلاً ثبت‌نام همزمان با یک ایمیل که از بررسی UserValidator رد شده و به Unique Index خورده است.
            // اطلاعات ورودی (ایمیل، رمز) عمداً لاگ نمی‌شود.
            logger.LogWarning(exception, "Lawyer registration failed while saving to the database.");

            return Result<Guid>.Failure("ثبت‌نام انجام نشد. اگر قبلاً با این ایمیل ثبت‌نام کرده‌اید وارد شوید، در غیر این صورت دوباره تلاش کنید.");
        }
    }
}
