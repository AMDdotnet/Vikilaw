using Microsoft.EntityFrameworkCore;
using Vikilaw.Application.Abstractions.Persistence;
using Vikilaw.Application.Common;
using Vikilaw.Application.Documents;
using Vikilaw.Application.Documents.DTOs;
using Vikilaw.Domain.Entities;

namespace Vikilaw.Infrastructure.Persistence;

internal sealed class DocumentStore(IDbContextFactory<AppDbContext> dbContextFactory) : IDocumentStore
{
    public async Task<DocumentWriteOutcome> CheckCanAddAsync(
        Guid lawyerId,
        Guid matterId,
        string hash,
        CancellationToken cancellationToken = default)
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var matter = await dbContext.Matters
            .AsNoTracking()
            .Where(x => x.LawyerId == lawyerId && x.Id == matterId)
            .SingleOrDefaultAsync(cancellationToken);

        return await EvaluateAddAsync(dbContext, matter, hash, cancellationToken);
    }

    public async Task<DocumentWriteOutcome> AddAsync(
        Document document,
        CancellationToken cancellationToken = default)
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        // The row lock serializes concurrent uploads and archiving of the same matter.
        var matter = await LockMatterAsync(dbContext, document.LawyerId, document.MatterId, cancellationToken);
        var outcome = await EvaluateAddAsync(dbContext, matter, document.Hash!, cancellationToken);

        if (outcome != DocumentWriteOutcome.Success)
        {
            return outcome;
        }

        dbContext.Documents.Add(document);
        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return DocumentWriteOutcome.Success;
    }

    public async Task<bool> ExistsAsync(
        Guid lawyerId,
        Guid documentId,
        CancellationToken cancellationToken = default)
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await dbContext.Documents
            .AnyAsync(x => x.LawyerId == lawyerId && x.Id == documentId, cancellationToken);
    }

    public async Task<PagedResult<DocumentListItemDto>> SearchAsync(
        Guid lawyerId,
        Guid matterId,
        string? searchText,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var query = dbContext.Documents
            .AsNoTracking()
            .Where(x => x.LawyerId == lawyerId && x.MatterId == matterId && x.DeletedAtUtc == null);

        if (searchText is not null)
        {
            var tokens = searchText
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Take(DocumentRules.MaxSearchTokens);

            foreach (var token in tokens)
            {
                var pattern = $"%{LikePattern.Escape(token)}%";

                query = query.Where(x => EF.Functions.ILike(x.OriginalFileName, pattern, "\\"));
            }
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(x => x.UploadedAtUtc)
            .ThenByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new DocumentListItemDto(
                x.Id,
                x.OriginalFileName,
                x.SizeBytes,
                x.Description,
                x.UploadedAtUtc))
            .ToListAsync(cancellationToken);

        return new PagedResult<DocumentListItemDto>(items, totalCount, page, pageSize);
    }

    public async Task<StoredDocumentDto?> GetStoredAsync(
        Guid lawyerId,
        Guid documentId,
        CancellationToken cancellationToken = default)
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await dbContext.Documents
            .AsNoTracking()
            .Where(x => x.LawyerId == lawyerId && x.Id == documentId && x.DeletedAtUtc == null)
            .Select(x => new StoredDocumentDto(x.OriginalFileName, x.ContentType, x.StorageKey))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public Task<DocumentWriteOutcome> UpdateDescriptionAsync(
        Guid lawyerId,
        Guid documentId,
        string? description,
        CancellationToken cancellationToken = default) =>
        ModifyAsync(lawyerId, documentId, x => x.Description = description, cancellationToken);

    public Task<DocumentWriteOutcome> SoftDeleteAsync(
        Guid lawyerId,
        Guid documentId,
        DateTimeOffset deletedAtUtc,
        CancellationToken cancellationToken = default) =>
        ModifyAsync(lawyerId, documentId, x => x.DeletedAtUtc = deletedAtUtc, cancellationToken);

    private async Task<DocumentWriteOutcome> ModifyAsync(
        Guid lawyerId,
        Guid documentId,
        Action<Document> change,
        CancellationToken cancellationToken)
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var document = await dbContext.Documents
            .SingleOrDefaultAsync(
                x => x.LawyerId == lawyerId && x.Id == documentId && x.DeletedAtUtc == null,
                cancellationToken);

        if (document is null)
        {
            return DocumentWriteOutcome.NotFound;
        }

        var matter = await LockMatterAsync(dbContext, lawyerId, document.MatterId, cancellationToken);

        if (matter is null)
        {
            return DocumentWriteOutcome.NotFound;
        }

        if (matter.ArchivedAtUtc is not null)
        {
            return DocumentWriteOutcome.MatterArchived;
        }

        change(document);
        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return DocumentWriteOutcome.Success;
    }

    private static async Task<Matter?> LockMatterAsync(
        AppDbContext dbContext,
        Guid lawyerId,
        Guid matterId,
        CancellationToken cancellationToken)
    {
        var matters = await dbContext.Matters
            .FromSql($"""SELECT * FROM "Matters" WHERE "LawyerId" = {lawyerId} AND "Id" = {matterId} FOR UPDATE""")
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return matters.SingleOrDefault();
    }

    private static async Task<DocumentWriteOutcome> EvaluateAddAsync(
        AppDbContext dbContext,
        Matter? matter,
        string hash,
        CancellationToken cancellationToken)
    {
        if (matter is null)
        {
            return DocumentWriteOutcome.NotFound;
        }

        if (matter.ArchivedAtUtc is not null)
        {
            return DocumentWriteOutcome.MatterArchived;
        }

        var isDuplicate = await dbContext.Documents
            .AnyAsync(
                x => x.LawyerId == matter.LawyerId
                     && x.MatterId == matter.Id
                     && x.Hash == hash
                     && x.DeletedAtUtc == null,
                cancellationToken);

        return isDuplicate ? DocumentWriteOutcome.Duplicate : DocumentWriteOutcome.Success;
    }
}
