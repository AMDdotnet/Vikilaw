using Vikilaw.Application.Abstractions.CurrentUser;
using Vikilaw.Application.Abstractions.Persistence;
using Vikilaw.Application.Common;

namespace Vikilaw.Application.Matters.Commands;

/// <summary>قانون BR-006: بازگشت از بایگانی فقط با اقدام صریح کاربر (این Command) انجام می‌شود.</summary>
public sealed class UnarchiveMatterCommandHandler(
    ICurrentLawyer currentLawyer,
    IMatterStore store,
    TimeProvider timeProvider)
{
    public async Task<Result> HandleAsync(
        UnarchiveMatterCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (command.MatterId == Guid.Empty)
        {
            return Result.Failure(MatterMessages.NotFound);
        }

        var lawyerId = await currentLawyer.GetLawyerIdAsync(cancellationToken);

        var done = await store.UnarchiveAsync(
            lawyerId,
            command.MatterId,
            timeProvider.GetUtcNow(),
            cancellationToken);

        return done ? Result.Success() : Result.Failure(MatterMessages.UnarchiveFailed);
    }
}
