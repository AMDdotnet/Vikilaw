using Vikilaw.Domain.Enums;

namespace Vikilaw.Application.Matters.DTOs;

public sealed record MatterClientLink(Guid ClientId, string? RoleInMatter, string? Notes);

/// <summary>داده‌ی نرمال‌شده و معتبر پرونده که به Persistence داده می‌شود.</summary>
public sealed record MatterData(
    string InternalNumber,
    string? CourtCaseNumber,
    string Title,
    string? Subject,
    string? Description,
    MatterStatus Status,
    IReadOnlyList<MatterClientLink> Clients);
