using FluentValidation;
using Vikilaw.Application.Abstractions.CurrentUser;
using Vikilaw.Application.Abstractions.Persistence;
using Vikilaw.Application.Clients.DTOs;
using Vikilaw.Application.Common;

namespace Vikilaw.Application.Clients.Queries;

public sealed class GetClientsQueryHandler(
    IValidator<GetClientsQuery> validator,
    ICurrentLawyer currentLawyer,
    IClientStore store)
{
    public async Task<Result<PagedResult<ClientListItemDto>>> HandleAsync(
        GetClientsQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var validation = await validator.ValidateAsync(query, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<PagedResult<ClientListItemDto>>.Failure(
                validation.Errors.Select(x => x.ErrorMessage).Distinct());
        }

        var lawyerId = await currentLawyer.GetLawyerIdAsync(cancellationToken);

        var page = await store.SearchAsync(
            lawyerId,
            ClientInputNormalizer.NormalizeSearchText(query.SearchText),
            query.IncludeArchived,
            query.Page,
            query.PageSize,
            cancellationToken);

        return Result<PagedResult<ClientListItemDto>>.Success(page);
    }
}
