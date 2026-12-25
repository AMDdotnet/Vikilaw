using Vikilaw.Application.Abstractions.CurrentUser;
using Vikilaw.Application.Abstractions.Persistence;
using Vikilaw.Application.Clients.DTOs;
using Vikilaw.Application.Common;

namespace Vikilaw.Application.Clients.Queries;

public sealed class GetClientByIdQueryHandler(ICurrentLawyer currentLawyer, IClientStore store)
{
    public async Task<Result<ClientDetailsDto>> HandleAsync(
        GetClientByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (query.ClientId == Guid.Empty)
        {
            return Result<ClientDetailsDto>.Failure(ClientMessages.NotFound);
        }

        var lawyerId = await currentLawyer.GetLawyerIdAsync(cancellationToken);

        var client = await store.GetByIdAsync(lawyerId, query.ClientId, cancellationToken);

        return client is null
            ? Result<ClientDetailsDto>.Failure(ClientMessages.NotFound)
            : Result<ClientDetailsDto>.Success(client);
    }
}
