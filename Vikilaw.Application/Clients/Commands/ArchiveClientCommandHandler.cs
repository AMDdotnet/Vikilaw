using Vikilaw.Application.Abstractions.CurrentUser;
using Vikilaw.Application.Abstractions.Persistence;
using Vikilaw.Application.Common;

namespace Vikilaw.Application.Clients.Commands;

public sealed class ArchiveClientCommandHandler(
    ICurrentLawyer currentLawyer,
    IClientStore store,
    TimeProvider timeProvider)
{
    public async Task<Result> HandleAsync(
        ArchiveClientCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (command.ClientId == Guid.Empty)
        {
            return Result.Failure(ClientMessages.NotFound);
        }

        var lawyerId = await currentLawyer.GetLawyerIdAsync(cancellationToken);

        var archived = await store.ArchiveAsync(
            lawyerId,
            command.ClientId,
            timeProvider.GetUtcNow(),
            cancellationToken);

        return archived ? Result.Success() : Result.Failure(ClientMessages.ArchiveFailed);
    }
}
