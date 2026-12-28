using Vikilaw.Application.Abstractions.CurrentUser;
using Vikilaw.Application.Abstractions.Persistence;
using Vikilaw.Application.Common;

namespace Vikilaw.Application.Matters.Commands;

public sealed class ArchiveMatterCommandHandler(
    ICurrentLawyer currentLawyer,
    IMatterStore store,
    TimeProvider timeProvider)
{
    public async Task<Result> HandleAsync(
        ArchiveMatterCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (command.MatterId == Guid.Empty)
        {
            return Result.Failure(MatterMessages.NotFound);
        }

        var lawyerId = await currentLawyer.GetLawyerIdAsync(cancellationToken);

        var outcome = await store.ArchiveAsync(
            lawyerId,
            command.MatterId,
            timeProvider.GetUtcNow(),
            cancellationToken);

        return outcome switch
        {
            MatterArchiveOutcome.Archived => Result.Success(),
            MatterArchiveOutcome.AlreadyArchived => Result.Failure(MatterMessages.AlreadyArchived),
            MatterArchiveOutcome.NotClosed => Result.Failure(MatterMessages.ArchiveNotClosed),
            _ => Result.Failure(MatterMessages.NotFound),
        };
    }
}
