namespace Vikilaw.Application.Documents.Queries;

public sealed record GetMatterDocumentsQuery(
    Guid MatterId,
    string? SearchText,
    int Page = 1,
    int PageSize = DocumentRules.DefaultPageSize);
