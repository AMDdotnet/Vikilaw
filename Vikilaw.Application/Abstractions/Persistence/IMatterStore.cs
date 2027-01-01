using Vikilaw.Application.Common;
using Vikilaw.Application.Matters;
using Vikilaw.Application.Matters.DTOs;

namespace Vikilaw.Application.Abstractions.Persistence;

public interface IMatterStore
{
    Task<PagedResult<MatterListItemDto>> SearchAsync(
        Guid lawyerId,
        MatterSearchCriteria criteria,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<MatterDetailsDto?> GetByIdAsync(
        Guid lawyerId,
        Guid matterId,
        CancellationToken cancellationToken = default);

    /// <exception cref="Common.Exceptions.DuplicateArchiveNumberException"/>
    /// <exception cref="Common.Exceptions.DuplicateCaseNumberException"/>
    /// <exception cref="Common.Exceptions.InvalidMatterClientsException"/>
    Task<Guid> AddAsync(
        Guid lawyerId,
        MatterData data,
        DateTimeOffset createdAtUtc,
        CancellationToken cancellationToken = default);

    /// <exception cref="Common.Exceptions.DuplicateArchiveNumberException"/>
    /// <exception cref="Common.Exceptions.DuplicateCaseNumberException"/>
    /// <exception cref="Common.Exceptions.InvalidMatterClientsException"/>
    Task<MatterUpdateOutcome> UpdateAsync(
        Guid lawyerId,
        Guid matterId,
        MatterData data,
        DateTimeOffset updatedAtUtc,
        CancellationToken cancellationToken = default);

    Task<MatterArchiveOutcome> ArchiveAsync(
        Guid lawyerId,
        Guid matterId,
        DateTimeOffset archivedAtUtc,
        CancellationToken cancellationToken = default);

    Task<bool> UnarchiveAsync(
        Guid lawyerId,
        Guid matterId,
        DateTimeOffset updatedAtUtc,
        CancellationToken cancellationToken = default);
}
