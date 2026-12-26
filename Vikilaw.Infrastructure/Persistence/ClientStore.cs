using Microsoft.EntityFrameworkCore;
using Npgsql;
using Vikilaw.Application.Abstractions.Persistence;
using Vikilaw.Application.Clients;
using Vikilaw.Application.Clients.DTOs;
using Vikilaw.Application.Common;
using Vikilaw.Application.Common.Exceptions;
using Vikilaw.Domain.Entities;

namespace Vikilaw.Infrastructure.Persistence;

/// <summary>
/// تمام کوئری‌ها صراحتاً با LawyerId فیلتر می‌شوند (فاز ۳ از Global Query Filter استفاده نمی‌کند).
/// هر عملیات یک DbContext کوتاه‌عمر از Factory می‌سازد.
/// </summary>
internal sealed class ClientStore(IDbContextFactory<AppDbContext> dbContextFactory) : IClientStore
{
    private const string ActiveNationalIdIndexName = "UX_Clients_LawyerId_NationalId_Active";

    public async Task<PagedResult<ClientListItemDto>> SearchAsync(
        Guid lawyerId,
        string? searchText,
        bool includeArchived,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var query = dbContext.Clients
            .AsNoTracking()
            .Where(x => x.LawyerId == lawyerId);

        if (!includeArchived)
        {
            query = query.Where(x => x.ArchivedAtUtc == null);
        }

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            // هر کلمه باید در نام، نام خانوادگی یا شماره‌ی تماس بیاید (AND بین کلمات).
            var tokens = searchText
                .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Take(ClientRules.MaxSearchTokens);

            foreach (var token in tokens)
            {
                var pattern = $"%{EscapeLikePattern(token)}%";

                query = query.Where(x =>
                    EF.Functions.ILike(x.FirstName, pattern, "\\")
                    || EF.Functions.ILike(x.LastName, pattern, "\\")
                    || (x.PhoneNumber != null && EF.Functions.ILike(x.PhoneNumber, pattern, "\\")));
            }
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName)
            .ThenBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new ClientListItemDto(
                x.Id,
                x.FirstName,
                x.LastName,
                x.NationalId,
                x.PhoneNumber,
                x.CreatedAtUtc,
                x.ArchivedAtUtc != null))
            .ToListAsync(cancellationToken);

        return new PagedResult<ClientListItemDto>(items, totalCount, page, pageSize);
    }

    public async Task<ClientDetailsDto?> GetByIdAsync(
        Guid lawyerId,
        Guid clientId,
        CancellationToken cancellationToken = default)
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await dbContext.Clients
            .AsNoTracking()
            .Where(x => x.LawyerId == lawyerId && x.Id == clientId)
            .Select(x => new ClientDetailsDto(
                x.Id,
                x.FirstName,
                x.LastName,
                x.NationalId,
                x.PhoneNumber,
                x.Email,
                x.Address,
                x.Notes,
                x.CreatedAtUtc,
                x.UpdatedAtUtc,
                x.ArchivedAtUtc))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<Guid> AddAsync(
        Guid lawyerId,
        ClientData data,
        DateTimeOffset createdAtUtc,
        CancellationToken cancellationToken = default)
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var client = new Client
        {
            Id = Guid.CreateVersion7(),
            LawyerId = lawyerId,
            FirstName = data.FirstName,
            LastName = data.LastName,
            NationalId = data.NationalId,
            PhoneNumber = data.PhoneNumber,
            Email = data.Email,
            Address = data.Address,
            Notes = data.Notes,
            CreatedAtUtc = createdAtUtc,
        };

        dbContext.Clients.Add(client);

        await SaveChangesMappingDuplicateAsync(dbContext, cancellationToken);

        return client.Id;
    }

    public async Task<ClientUpdateOutcome> UpdateAsync(
        Guid lawyerId,
        Guid clientId,
        ClientData data,
        DateTimeOffset updatedAtUtc,
        CancellationToken cancellationToken = default)
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var client = await dbContext.Clients
            .SingleOrDefaultAsync(x => x.LawyerId == lawyerId && x.Id == clientId, cancellationToken);

        if (client is null)
        {
            return ClientUpdateOutcome.NotFound;
        }

        if (client.ArchivedAtUtc is not null)
        {
            return ClientUpdateOutcome.Archived;
        }

        client.FirstName = data.FirstName;
        client.LastName = data.LastName;
        client.NationalId = data.NationalId;
        client.PhoneNumber = data.PhoneNumber;
        client.Email = data.Email;
        client.Address = data.Address;
        client.Notes = data.Notes;
        client.UpdatedAtUtc = updatedAtUtc;

        await SaveChangesMappingDuplicateAsync(dbContext, cancellationToken);

        return ClientUpdateOutcome.Updated;
    }

    public async Task<bool> ArchiveAsync(
        Guid lawyerId,
        Guid clientId,
        DateTimeOffset archivedAtUtc,
        CancellationToken cancellationToken = default)
    {
        await using var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var affectedRows = await dbContext.Clients
            .Where(x => x.LawyerId == lawyerId && x.Id == clientId && x.ArchivedAtUtc == null)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(x => x.ArchivedAtUtc, archivedAtUtc)
                    .SetProperty(x => x.UpdatedAtUtc, archivedAtUtc),
                cancellationToken);

        return affectedRows == 1;
    }

    private static async Task SaveChangesMappingDuplicateAsync(
        AppDbContext dbContext,
        CancellationToken cancellationToken)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsActiveNationalIdViolation(exception))
        {
            throw new DuplicateNationalIdException(exception);
        }
    }

    private static bool IsActiveNationalIdViolation(DbUpdateException exception) =>
        exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: ActiveNationalIdIndexName,
        };

    /// <summary>
    /// کاراکترهای ویژه‌ی LIKE (% _ \) را escape می‌کند تا ورودی کاربر به‌عنوان متن ساده جست‌وجو شود.
    /// </summary>
    private static string EscapeLikePattern(string value) =>
        value
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("%", "\\%", StringComparison.Ordinal)
            .Replace("_", "\\_", StringComparison.Ordinal);
}
