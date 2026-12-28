using Vikilaw.Domain.Enums;

namespace Vikilaw.Application.Matters.DTOs;

public sealed record MatterClientDto(
    Guid ClientId,
    string FirstName,
    string LastName,
    string NationalId,
    bool IsClientArchived,
    string? RoleInMatter,
    string? Notes);

public sealed record MatterDetailsDto(
    Guid Id,
    string InternalNumber,
    string? CourtCaseNumber,
    string Title,
    string? Subject,
    string? Description,
    MatterStatus Status,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? UpdatedAtUtc,
    DateTimeOffset? ClosedAtUtc,
    DateTimeOffset? ArchivedAtUtc,
    IReadOnlyList<MatterClientDto> Clients)
{
    public bool IsArchived => ArchivedAtUtc is not null;
}
