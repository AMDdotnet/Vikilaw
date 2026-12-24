using Vikilaw.Application.Identity.DTOs;

namespace Vikilaw.Application.Abstractions.Persistence;

/// <summary>
/// دسترسی به پروفایل وکیل. شناسه‌ی وکیل همیشه از <see cref="CurrentUser.ICurrentLawyer"/> می‌آید.
/// </summary>
public interface ILawyerProfileStore
{
    Task<LawyerProfileDto?> GetAsync(Guid lawyerId, CancellationToken cancellationToken = default);

    /// <returns>اگر پروفایلی با این شناسه وجود داشته و به‌روزرسانی شده باشد true.</returns>
    Task<bool> UpdateAsync(
        Guid lawyerId,
        string firstName,
        string lastName,
        string timeZoneId,
        CancellationToken cancellationToken = default);
}
