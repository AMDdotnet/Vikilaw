using FluentValidation;
using Vikilaw.Application.Abstractions.CurrentUser;
using Vikilaw.Application.Abstractions.Persistence;
using Vikilaw.Application.Common;

namespace Vikilaw.Application.Identity.Commands;

public sealed class UpdateLawyerProfileCommandHandler(
    IValidator<UpdateLawyerProfileCommand> validator,
    ICurrentLawyer currentLawyer,
    ILawyerProfileStore store)
{
    public async Task<Result> HandleAsync(
        UpdateLawyerProfileCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var validation = await validator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
        {
            return Result.Failure(validation.Errors.Select(x => x.ErrorMessage).Distinct());
        }

        var lawyerId = await currentLawyer.GetLawyerIdAsync(cancellationToken);

        var updated = await store.UpdateAsync(
            lawyerId,
            command.FirstName.Trim(),
            command.LastName.Trim(),
            command.TimeZoneId.Trim(),
            cancellationToken);

        return updated
            ? Result.Success()
            : Result.Failure("پروفایل وکیل پیدا نشد.");
    }
}
