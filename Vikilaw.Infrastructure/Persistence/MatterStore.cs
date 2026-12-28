using Microsoft.EntityFrameworkCore;
using Npgsql;
using Vikilaw.Application.Abstractions.Persistence;
using Vikilaw.Application.Common;
using Vikilaw.Application.Common.Exceptions;
using Vikilaw.Application.Matters;
using Vikilaw.Application.Matters.DTOs;
using Vikilaw.Domain.Entities;
using Vikilaw.Domain.Enums;

namespace Vikilaw.Infrastructure.Persistence;

/// <summary>
/// تمام کوئری‌ها صراحتاً با LawyerId فیلتر می‌شوند. ثبت/ویرایش پرونده و لینک موکلان در یک SaveChanges
/// (یک تراکنش) انجام می‌شود تا قانون «حداقل یک موکل» هیچ‌وقت نیمه‌کاره ذخیره نشود.
/// </summary>
internal sealed class MatterStore(IDbContextFactory<AppDbContext> dbContextFactory) : IMatterStore
{
    private const string InternalNumberIndexName = "UX_Matters_LawyerId_InternalNumber";

    public async Task<PagedResult<MatterListItemDto>> SearchAsync(
        Guid lawyerId,
        MatterSearchCriteria criteria,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var query = dbContext.Matters
            .AsNoTracking()
            .Where(x => x.LawyerId == lawyerId);

        if (!criteria.IncludeArchived)
        {
            query = query.Where(x => x.ArchivedAtUtc == null);
        }

        if (criteria.Status is { } status)
        {
            query = query.Where(x => x.Status == status);
        }

        if (criteria.CreatedFromUtc is { } fromUtc)
        {
            query = query.Where(x => x.CreatedAtUtc >= fromUtc);
        }

        if (criteria.CreatedToUtcExclusive is { } toUtc)
        {
            query = query.Where(x => x.CreatedAtUtc < toUtc);
        }

        if (criteria.ClientId is { } clientId)
        {
            query = query.Where(x => dbContext.MatterClients.Any(mc =>
                mc.LawyerId == lawyerId && mc.MatterId == x.Id && mc.ClientId == clientId));
        }

        if (!string.IsNullOrWhiteSpace(criteria.SearchText))
        {
            var tokens = criteria.SearchText
                .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Take(MatterRules.MaxSearchTokens);

            foreach (var token in tokens)
            {
                var pattern = $"%{EscapeLikePattern(token)}%";

                query = query.Where(x =>
                    EF.Functions.ILike(x.Title, pattern, "\\")
                    || EF.Functions.ILike(x.InternalNumber, pattern, "\\")
                    || (x.CourtCaseNumber != null && EF.Functions.ILike(x.CourtCaseNumber, pattern, "\\"))
                    || (x.Subject != null && EF.Functions.ILike(x.Subject, pattern, "\\")));
            }
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var rows = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new
            {
                x.Id,
                x.InternalNumber,
                x.CourtCaseNumber,
                x.Title,
                x.Status,
                x.CreatedAtUtc,
                x.ClosedAtUtc,
                IsArchived = x.ArchivedAtUtc != null,
            })
            .ToListAsync(cancellationToken);

        if (rows.Count == 0)
        {
            return new PagedResult<MatterListItemDto>([], totalCount, page, pageSize);
        }

        var matterIds = rows.Select(x => x.Id).ToList();

        var clientRows = await (
            from link in dbContext.MatterClients.AsNoTracking()
            join client in dbContext.Clients.AsNoTracking() on link.ClientId equals client.Id
            where link.LawyerId == lawyerId && matterIds.Contains(link.MatterId)
            orderby client.LastName, client.FirstName
            select new { link.MatterId, client.FirstName, client.LastName })
            .ToListAsync(cancellationToken);

        var namesByMatter = clientRows
            .GroupBy(x => x.MatterId)
            .ToDictionary(
                g => g.Key,
                g => (IReadOnlyList<string>)g.Select(x => $"{x.FirstName} {x.LastName}").ToList());

        var items = rows
            .Select(x => new MatterListItemDto(
                x.Id,
                x.InternalNumber,
                x.CourtCaseNumber,
                x.Title,
                x.Status,
                x.CreatedAtUtc,
                x.ClosedAtUtc,
                x.IsArchived,
                namesByMatter.TryGetValue(x.Id, out var names) ? names : []))
            .ToList();

        return new PagedResult<MatterListItemDto>(items, totalCount, page, pageSize);
    }

    public async Task<MatterDetailsDto?> GetByIdAsync(
        Guid lawyerId,
        Guid matterId,
        CancellationToken cancellationToken = default)
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var matter = await dbContext.Matters
            .AsNoTracking()
            .Where(x => x.LawyerId == lawyerId && x.Id == matterId)
            .SingleOrDefaultAsync(cancellationToken);

        if (matter is null)
        {
            return null;
        }

        var clients = await (
            from link in dbContext.MatterClients.AsNoTracking()
            join client in dbContext.Clients.AsNoTracking() on link.ClientId equals client.Id
            where link.LawyerId == lawyerId && link.MatterId == matterId
            orderby client.LastName, client.FirstName
            select new MatterClientDto(
                client.Id,
                client.FirstName,
                client.LastName,
                client.NationalId,
                client.ArchivedAtUtc != null,
                link.RoleInMatter,
                link.Notes))
            .ToListAsync(cancellationToken);

        return new MatterDetailsDto(
            matter.Id,
            matter.InternalNumber,
            matter.CourtCaseNumber,
            matter.Title,
            matter.Subject,
            matter.Description,
            matter.Status,
            matter.CreatedAtUtc,
            matter.UpdatedAtUtc,
            matter.ClosedAtUtc,
            matter.ArchivedAtUtc,
            clients);
    }

    public async Task<Guid> AddAsync(
        Guid lawyerId,
        MatterData data,
        DateTimeOffset createdAtUtc,
        CancellationToken cancellationToken = default)
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var requestedIds = data.Clients.Select(x => x.ClientId).Distinct().ToList();

        await EnsureClientsAreAssignableAsync(dbContext, lawyerId, requestedIds, cancellationToken);

        var matter = new Matter
        {
            Id = Guid.CreateVersion7(),
            LawyerId = lawyerId,
            InternalNumber = data.InternalNumber,
            CourtCaseNumber = data.CourtCaseNumber,
            Title = data.Title,
            Subject = data.Subject,
            Description = data.Description,
            Status = data.Status,
            CreatedAtUtc = createdAtUtc,
            ClosedAtUtc = data.Status == MatterStatus.Closed ? createdAtUtc : null,
        };

        dbContext.Matters.Add(matter);

        foreach (var link in data.Clients)
        {
            dbContext.MatterClients.Add(new MatterClient
            {
                LawyerId = lawyerId,
                MatterId = matter.Id,
                ClientId = link.ClientId,
                RoleInMatter = link.RoleInMatter,
                Notes = link.Notes,
            });
        }

        await SaveChangesMappingDuplicateAsync(dbContext, cancellationToken);

        return matter.Id;
    }

    public async Task<MatterUpdateOutcome> UpdateAsync(
        Guid lawyerId,
        Guid matterId,
        MatterData data,
        DateTimeOffset updatedAtUtc,
        CancellationToken cancellationToken = default)
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var matter = await dbContext.Matters
            .SingleOrDefaultAsync(x => x.LawyerId == lawyerId && x.Id == matterId, cancellationToken);

        if (matter is null)
        {
            return MatterUpdateOutcome.NotFound;
        }

        if (matter.ArchivedAtUtc is not null)
        {
            return MatterUpdateOutcome.Archived;
        }

        var existingLinks = await dbContext.MatterClients
            .Where(x => x.LawyerId == lawyerId && x.MatterId == matterId)
            .ToListAsync(cancellationToken);

        var existingByClientId = existingLinks.ToDictionary(x => x.ClientId);

        // لینک‌های موجود (حتی اگر موکل بایگانی شده باشد) حفظ می‌شوند؛ فقط موکلان «تازه» باید فعال باشند.
        var newClientIds = data.Clients
            .Select(x => x.ClientId)
            .Where(id => !existingByClientId.ContainsKey(id))
            .Distinct()
            .ToList();

        await EnsureClientsAreAssignableAsync(dbContext, lawyerId, newClientIds, cancellationToken);

        var requestedIds = data.Clients.Select(x => x.ClientId).ToHashSet();

        foreach (var link in existingLinks.Where(x => !requestedIds.Contains(x.ClientId)))
        {
            dbContext.MatterClients.Remove(link);
        }

        foreach (var requested in data.Clients)
        {
            if (existingByClientId.TryGetValue(requested.ClientId, out var link))
            {
                link.RoleInMatter = requested.RoleInMatter;
                link.Notes = requested.Notes;
            }
            else
            {
                dbContext.MatterClients.Add(new MatterClient
                {
                    LawyerId = lawyerId,
                    MatterId = matterId,
                    ClientId = requested.ClientId,
                    RoleInMatter = requested.RoleInMatter,
                    Notes = requested.Notes,
                });
            }
        }

        matter.InternalNumber = data.InternalNumber;
        matter.CourtCaseNumber = data.CourtCaseNumber;
        matter.Title = data.Title;
        matter.Subject = data.Subject;
        matter.Description = data.Description;
        matter.UpdatedAtUtc = updatedAtUtc;

        // تاریخ بسته‌شدن خودکار است: با «مختومه» شدن ثبت می‌شود و اگر از مختومه خارج شود پاک می‌شود.
        if (data.Status == MatterStatus.Closed)
        {
            matter.ClosedAtUtc ??= updatedAtUtc;
        }
        else
        {
            matter.ClosedAtUtc = null;
        }

        matter.Status = data.Status;

        await SaveChangesMappingDuplicateAsync(dbContext, cancellationToken);

        return MatterUpdateOutcome.Updated;
    }

    public async Task<MatterArchiveOutcome> ArchiveAsync(
        Guid lawyerId,
        Guid matterId,
        DateTimeOffset archivedAtUtc,
        CancellationToken cancellationToken = default)
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var affectedRows = await dbContext.Matters
            .Where(x => x.LawyerId == lawyerId
                        && x.Id == matterId
                        && x.Status == MatterStatus.Closed
                        && x.ArchivedAtUtc == null)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(x => x.ArchivedAtUtc, archivedAtUtc)
                    .SetProperty(x => x.UpdatedAtUtc, archivedAtUtc),
                cancellationToken);

        if (affectedRows == 1)
        {
            return MatterArchiveOutcome.Archived;
        }

        var state = await dbContext.Matters
            .AsNoTracking()
            .Where(x => x.LawyerId == lawyerId && x.Id == matterId)
            .Select(x => new { x.Status, IsArchived = x.ArchivedAtUtc != null })
            .SingleOrDefaultAsync(cancellationToken);

        return state switch
        {
            null => MatterArchiveOutcome.NotFound,
            { IsArchived: true } => MatterArchiveOutcome.AlreadyArchived,
            _ => MatterArchiveOutcome.NotClosed,
        };
    }

    public async Task<bool> UnarchiveAsync(
        Guid lawyerId,
        Guid matterId,
        DateTimeOffset updatedAtUtc,
        CancellationToken cancellationToken = default)
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var affectedRows = await dbContext.Matters
            .Where(x => x.LawyerId == lawyerId && x.Id == matterId && x.ArchivedAtUtc != null)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(x => x.ArchivedAtUtc, (DateTimeOffset?)null)
                    .SetProperty(x => x.UpdatedAtUtc, updatedAtUtc),
                cancellationToken);

        return affectedRows == 1;
    }

    /// <summary>همه‌ی شناسه‌ها باید موکل فعالِ همین وکیل باشند؛ در غیر این صورت InvalidMatterClientsException.</summary>
    private static async Task EnsureClientsAreAssignableAsync(
        AppDbContext dbContext,
        Guid lawyerId,
        IReadOnlyCollection<Guid> clientIds,
        CancellationToken cancellationToken)
    {
        if (clientIds.Count == 0)
        {
            return;
        }

        var validCount = await dbContext.Clients
            .CountAsync(
                x => x.LawyerId == lawyerId && x.ArchivedAtUtc == null && clientIds.Contains(x.Id),
                cancellationToken);

        if (validCount != clientIds.Count)
        {
            throw new InvalidMatterClientsException();
        }
    }

    private static async Task SaveChangesMappingDuplicateAsync(
        AppDbContext dbContext,
        CancellationToken cancellationToken)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsInternalNumberViolation(exception))
        {
            throw new DuplicateInternalNumberException(exception);
        }
    }

    private static bool IsInternalNumberViolation(DbUpdateException exception) =>
        exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: InternalNumberIndexName,
        };

    private static string EscapeLikePattern(string value) =>
        value
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("%", "\\%", StringComparison.Ordinal)
            .Replace("_", "\\_", StringComparison.Ordinal);
}
