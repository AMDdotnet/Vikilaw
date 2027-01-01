using Vikilaw.Application.Abstractions.CurrentUser;
using Vikilaw.Application.Abstractions.Persistence;
using Vikilaw.Application.Clients;
using Vikilaw.Application.Common;
using Vikilaw.Application.Documents.DTOs;

namespace Vikilaw.Application.Documents.Queries;

public sealed class GetMatterDocumentsQueryHandler(ICurrentLawyer currentLawyer, IDocumentStore store)
{
    public async Task<Result<PagedResult<DocumentListItemDto>>> HandleAsync(
        GetMatterDocumentsQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var lawyerId = await currentLawyer.GetLawyerIdAsync(cancellationToken);

        var searchText = ClientInputNormalizer.NormalizeSearchText(query.SearchText);

        if (searchText?.Length > DocumentRules.SearchTextMaxLength)
        {
            searchText = searchText[..DocumentRules.SearchTextMaxLength];
        }

        var page = await store.SearchAsync(
            lawyerId,
            query.MatterId,
            searchText,
            Math.Max(query.Page, 1),
            Math.Clamp(query.PageSize, 1, DocumentRules.MaxPageSize),
            cancellationToken);

        return Result<PagedResult<DocumentListItemDto>>.Success(page);
    }
}
