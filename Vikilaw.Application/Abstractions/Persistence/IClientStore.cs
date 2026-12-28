using Vikilaw.Application.Clients;
using Vikilaw.Application.Clients.DTOs;
using Vikilaw.Application.Common;

namespace Vikilaw.Application.Abstractions.Persistence;

public interface IClientStore
{
    Task<PagedResult<ClientListItemDto>> SearchAsync(
        Guid lawyerId,
        string? searchText,
        bool includeArchived,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<ClientDetailsDto?> GetByIdAsync(
        Guid lawyerId,
        Guid clientId,
        CancellationToken cancellationToken = default);

    /// <exception cref="Common.Exceptions.DuplicateNationalIdException">
    /// There is an active client of this same lawyer with the same national ID.
    /// </exception>
    Task<Guid> AddAsync(
        Guid lawyerId,
        ClientData data,
        DateTimeOffset createdAtUtc,
        CancellationToken cancellationToken = default);

    /// <exception cref="Common.Exceptions.DuplicateNationalIdException"/>
    Task<ClientUpdateOutcome> UpdateAsync(
        Guid lawyerId,
        Guid clientId,
        ClientData data,
        DateTimeOffset updatedAtUtc,
        CancellationToken cancellationToken = default);

    /// <returns>True, only if this lawyer's active client is archived right now.</returns>
    Task<bool> ArchiveAsync(
        Guid lawyerId,
        Guid clientId,
        DateTimeOffset archivedAtUtc,
        CancellationToken cancellationToken = default);
}
