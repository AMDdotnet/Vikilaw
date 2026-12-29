using Vikilaw.Domain.Enums;

namespace Vikilaw.Application.Matters.Queries;

public sealed record GetMattersQuery(
    string? SearchText,
    MatterStatus? Status,
    Guid? ClientId,
    DateOnly? CreatedFrom,
    DateOnly? CreatedTo,
    bool IncludeArchived,
    int Page = 1,
    int PageSize = MatterRules.DefaultPageSize);
