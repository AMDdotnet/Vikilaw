using Vikilaw.Domain.Enums;

namespace Vikilaw.Application.Matters.DTOs;

public sealed record MatterListItemDto(
    Guid Id,
    string ArchiveNumber,
    string CaseNumber,
    string Title,
    MatterStatus Status,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? ClosedAtUtc,
    bool IsArchived,
    IReadOnlyList<string> ClientNames);
