using Vikilaw.Application.Abstractions.CurrentUser;
using Vikilaw.Application.Abstractions.Persistence;
using Vikilaw.Application.Common;

namespace Vikilaw.Application.Documents.Commands;

public sealed class UpdateDocumentDescriptionCommandHandler(ICurrentLawyer currentLawyer, IDocumentStore store)
{
    public async Task<Result> HandleAsync(
        UpdateDocumentDescriptionCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var description = DocumentInputNormalizer.NormalizeDescription(command.Description);

        if (description?.Length > DocumentRules.DescriptionMaxLength)
        {
            return Result.Failure(DocumentMessages.DescriptionTooLong);
        }

        var lawyerId = await currentLawyer.GetLawyerIdAsync(cancellationToken);

        var outcome = await store.UpdateDescriptionAsync(lawyerId, command.DocumentId, description, cancellationToken);

        return DocumentMessages.For(outcome) is { } error ? Result.Failure(error) : Result.Success();
    }
}
