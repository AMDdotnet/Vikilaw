using Vikilaw.Application.Common;
using Vikilaw.Application.Documents;
using Vikilaw.Application.Documents.DTOs;
using Vikilaw.Domain.Entities;

namespace Vikilaw.Application.Abstractions.Persistence;

public interface IDocumentStore
{
    /// <summary>Checks whether a file with this content may be added to the matter.</summary>
    Task<DocumentWriteOutcome> CheckCanAddAsync(
        Guid lawyerId,
        Guid matterId,
        string hash,
        CancellationToken cancellationToken = default);

    /// <summary>Adds the metadata row. The matter and duplicate rules are re-checked atomically.</summary>
    Task<DocumentWriteOutcome> AddAsync(Document document, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(Guid lawyerId, Guid documentId, CancellationToken cancellationToken = default);

    Task<PagedResult<DocumentListItemDto>> SearchAsync(
        Guid lawyerId,
        Guid matterId,
        string? searchText,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<StoredDocumentDto?> GetStoredAsync(
        Guid lawyerId,
        Guid documentId,
        CancellationToken cancellationToken = default);

    Task<DocumentWriteOutcome> UpdateDescriptionAsync(
        Guid lawyerId,
        Guid documentId,
        string? description,
        CancellationToken cancellationToken = default);

    Task<DocumentWriteOutcome> SoftDeleteAsync(
        Guid lawyerId,
        Guid documentId,
        DateTimeOffset deletedAtUtc,
        CancellationToken cancellationToken = default);
}
