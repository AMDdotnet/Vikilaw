using Vikilaw.Application.Common;
using Vikilaw.Application.Matters;
using Vikilaw.Application.Matters.DTOs;

namespace Vikilaw.Application.Abstractions.Persistence;

/// <summary>همه‌ی متدها در محدوده‌ی یک وکیل کار می‌کنند؛ lawyerId همیشه از ICurrentLawyer می‌آید.</summary>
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

    /// <exception cref="Common.Exceptions.DuplicateInternalNumberException"/>
    /// <exception cref="Common.Exceptions.InvalidMatterClientsException"/>
    Task<Guid> AddAsync(
        Guid lawyerId,
        MatterData data,
        DateTimeOffset createdAtUtc,
        CancellationToken cancellationToken = default);

    /// <exception cref="Common.Exceptions.DuplicateInternalNumberException"/>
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

    /// <returns>true فقط اگر پرونده‌ی بایگانی‌شده‌ی این وکیل همین حالا از بایگانی خارج شد.</returns>
    Task<bool> UnarchiveAsync(
        Guid lawyerId,
        Guid matterId,
        DateTimeOffset updatedAtUtc,
        CancellationToken cancellationToken = default);
}
