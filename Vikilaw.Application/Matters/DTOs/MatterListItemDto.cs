using Vikilaw.Domain.Enums;

namespace Vikilaw.Application.Matters.DTOs;

public sealed record MatterListItemDto(
    Guid Id,
    string InternalNumber,
    string? CourtCaseNumber,
    string Title,
    MatterStatus Status,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? ClosedAtUtc,
    bool IsArchived,
    IReadOnlyList<string> ClientNames);
