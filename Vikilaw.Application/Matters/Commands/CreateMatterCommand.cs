using Vikilaw.Domain.Enums;

namespace Vikilaw.Application.Matters.Commands;

public sealed record CreateMatterCommand(
    string InternalNumber,
    string? CourtCaseNumber,
    string Title,
    string? Subject,
    string? Description,
    MatterStatus Status,
    IReadOnlyList<MatterClientInput> Clients) : IMatterInput;
