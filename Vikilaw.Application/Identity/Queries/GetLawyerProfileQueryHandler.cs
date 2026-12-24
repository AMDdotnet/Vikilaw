using Vikilaw.Application.Abstractions.CurrentUser;
using Vikilaw.Application.Abstractions.Persistence;
using Vikilaw.Application.Common;
using Vikilaw.Application.Identity.DTOs;

namespace Vikilaw.Application.Identity.Queries;

/// <summary>
/// پروفایل وکیل جاری را برمی‌گرداند. این Query ورودی ندارد، چون هدف همیشه وکیل احراز هویت‌شده است.
/// </summary>
public sealed class GetLawyerProfileQueryHandler(
    ICurrentLawyer currentLawyer,
    ILawyerProfileStore store)
{
    public async Task<Result<LawyerProfileDto>> HandleAsync(CancellationToken cancellationToken = default)
    {
        var lawyerId = await currentLawyer.GetLawyerIdAsync(cancellationToken);

        var profile = await store.GetAsync(lawyerId, cancellationToken);

        return profile is null
            ? Result<LawyerProfileDto>.Failure("پروفایل وکیل پیدا نشد.")
            : Result<LawyerProfileDto>.Success(profile);
    }
}
