using Vikilaw.Application.Abstractions.CurrentUser;
using Vikilaw.Application.Abstractions.Persistence;
using Vikilaw.Application.Common;

namespace Vikilaw.Application.Documents.Commands;

/// <summary>Soft delete: the row is marked and the stored object is retained.</summary>
public sealed class DeleteDocumentCommandHandler(
    ICurrentLawyer currentLawyer,
    IDocumentStore store,
    TimeProvider timeProvider)
{
    public async Task<Result> HandleAsync(
        DeleteDocumentCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var lawyerId = await currentLawyer.GetLawyerIdAsync(cancellationToken);

        var outcome = await store.SoftDeleteAsync(
            lawyerId,
            command.DocumentId,
            timeProvider.GetUtcNow(),
            cancellationToken);

        return DocumentMessages.For(outcome) is { } error ? Result.Failure(error) : Result.Success();
    }
}
