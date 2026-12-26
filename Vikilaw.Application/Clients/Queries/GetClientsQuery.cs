namespace Vikilaw.Application.Clients.Queries;

public sealed record GetClientsQuery(
    string? SearchText,
    bool IncludeArchived,
    int Page = 1,
    int PageSize = ClientRules.DefaultPageSize);
