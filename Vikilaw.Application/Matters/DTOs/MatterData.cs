using Vikilaw.Domain.Enums;

namespace Vikilaw.Application.Matters.DTOs;

public sealed record MatterClientLink(Guid ClientId, string? RoleInMatter, string? Notes);

public sealed record MatterData(
    string ArchiveNumber,
    string CaseNumber,
    string Title,
    string? Subject,
    string? Description,
    MatterStatus Status,
    IReadOnlyList<MatterClientLink> Clients);
