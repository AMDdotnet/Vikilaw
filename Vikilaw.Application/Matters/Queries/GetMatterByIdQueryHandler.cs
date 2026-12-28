using Vikilaw.Application.Abstractions.CurrentUser;
using Vikilaw.Application.Abstractions.Persistence;
using Vikilaw.Application.Common;
using Vikilaw.Application.Matters.DTOs;

namespace Vikilaw.Application.Matters.Queries;

public sealed class GetMatterByIdQueryHandler(ICurrentLawyer currentLawyer, IMatterStore store)
{
    public async Task<Result<MatterDetailsDto>> HandleAsync(
        GetMatterByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (query.MatterId == Guid.Empty)
        {
            return Result<MatterDetailsDto>.Failure(MatterMessages.NotFound);
        }

        var lawyerId = await currentLawyer.GetLawyerIdAsync(cancellationToken);

        var matter = await store.GetByIdAsync(lawyerId, query.MatterId, cancellationToken);

        return matter is null
            ? Result<MatterDetailsDto>.Failure(MatterMessages.NotFound)
            : Result<MatterDetailsDto>.Success(matter);
    }
}
