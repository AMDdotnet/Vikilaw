using Vikilaw.Domain.Enums;

namespace Vikilaw.Application.Matters.Commands;

public sealed record UpdateMatterCommand(
    Guid MatterId,
    string ArchiveNumber,
    string CaseNumber,
    string Title,
    string? Subject,
    string? Description,
    MatterStatus Status,
    IReadOnlyList<MatterClientInput> Clients) : IMatterInput;
