using Vikilaw.Application.Abstractions.CurrentUser;
using Vikilaw.Application.Abstractions.Persistence;
using Vikilaw.Application.Abstractions.Storage;
using Vikilaw.Application.Documents.DTOs;

namespace Vikilaw.Application.Documents.Queries;

public sealed class GetDocumentDownloadQueryHandler(
    ICurrentLawyer currentLawyer,
    IDocumentStore store,
    IFileStorage storage)
{
    /// <returns><c>null</c> when the document is missing, deleted or owned by another lawyer.</returns>
    /// <exception cref="Common.Exceptions.FileStorageException"/>
    public async Task<DocumentDownload?> HandleAsync(
        GetDocumentDownloadQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var lawyerId = await currentLawyer.GetLawyerIdAsync(cancellationToken);
        var document = await store.GetStoredAsync(lawyerId, query.DocumentId, cancellationToken);

        if (document is null)
        {
            return null;
        }

        var content = await storage.OpenReadAsync(document.StorageKey, cancellationToken);

        return content is null
            ? null
            : new DocumentDownload(content, document.OriginalFileName, document.ContentType);
    }
}
