using FluentValidation;
using Vikilaw.Application.Abstractions.CurrentUser;
using Vikilaw.Application.Abstractions.Persistence;
using Vikilaw.Application.Common;
using Vikilaw.Application.Common.Exceptions;

namespace Vikilaw.Application.Matters.Commands;

public sealed class CreateMatterCommandHandler(
    IValidator<CreateMatterCommand> validator,
    ICurrentLawyer currentLawyer,
    IMatterStore store,
    TimeProvider timeProvider)
{
    public async Task<Result<Guid>> HandleAsync(
        CreateMatterCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var validation = await validator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<Guid>.Failure(validation.Errors.Select(x => x.ErrorMessage).Distinct());
        }

        var data = MatterInputNormalizer.ToData(command);
        var lawyerId = await currentLawyer.GetLawyerIdAsync(cancellationToken);

        try
        {
            var matterId = await store.AddAsync(lawyerId, data, timeProvider.GetUtcNow(), cancellationToken);

            return Result<Guid>.Success(matterId);
        }
        catch (DuplicateArchiveNumberException)
        {
            return Result<Guid>.Failure(MatterMessages.DuplicateArchiveNumber);
        }
        catch (DuplicateCaseNumberException)
        {
            return Result<Guid>.Failure(MatterMessages.DuplicateCaseNumber);
        }
        catch (InvalidMatterClientsException)
        {
            return Result<Guid>.Failure(MatterMessages.InvalidClients);
        }
    }
}
