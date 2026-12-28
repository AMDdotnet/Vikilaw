using Vikilaw.Domain.Enums;

namespace Vikilaw.Application.Matters.DTOs;

public sealed record MatterSearchCriteria(
    string? SearchText,
    MatterStatus? Status,
    Guid? ClientId,
    DateTimeOffset? CreatedFromUtc,
    DateTimeOffset? CreatedToUtcExclusive,
    bool IncludeArchived);
