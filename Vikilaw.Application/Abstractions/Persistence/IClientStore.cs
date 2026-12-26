using Vikilaw.Application.Clients;
using Vikilaw.Application.Clients.DTOs;
using Vikilaw.Application.Common;

namespace Vikilaw.Application.Abstractions.Persistence;

/// <summary>
/// دسترسی به موکلان در محدوده‌ی یک وکیل. همه‌ی متدها lawyerId را الزامی می‌گیرند
/// و فقط رکوردهای همان وکیل را می‌بینند. شناسه همیشه از ICurrentLawyer می‌آید.
/// </summary>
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
    /// موکل فعال دیگری از همین وکیل با همین کد ملی وجود دارد.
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

    /// <returns>true فقط اگر موکل فعالِ این وکیل همین حالا بایگانی شد.</returns>
    Task<bool> ArchiveAsync(
        Guid lawyerId,
        Guid clientId,
        DateTimeOffset archivedAtUtc,
        CancellationToken cancellationToken = default);
}
