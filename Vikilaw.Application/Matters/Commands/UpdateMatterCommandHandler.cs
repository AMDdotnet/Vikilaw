using FluentValidation;
using Vikilaw.Application.Abstractions.CurrentUser;
using Vikilaw.Application.Abstractions.Persistence;
using Vikilaw.Application.Common;
using Vikilaw.Application.Common.Exceptions;

namespace Vikilaw.Application.Matters.Commands;

public sealed class UpdateMatterCommandHandler(
    IValidator<UpdateMatterCommand> validator,
    ICurrentLawyer currentLawyer,
    IMatterStore store,
    TimeProvider timeProvider)
{
    public async Task<Result> HandleAsync(
        UpdateMatterCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var validation = await validator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
        {
            return Result.Failure(validation.Errors.Select(x => x.ErrorMessage).Distinct());
        }

        var data = MatterInputNormalizer.ToData(command);
        var lawyerId = await currentLawyer.GetLawyerIdAsync(cancellationToken);

        try
        {
            var outcome = await store.UpdateAsync(
                lawyerId,
                command.MatterId,
                data,
                timeProvider.GetUtcNow(),
                cancellationToken);

            return outcome switch
            {
                MatterUpdateOutcome.Updated => Result.Success(),
                MatterUpdateOutcome.Archived => Result.Failure(MatterMessages.ArchivedNotEditable),
                _ => Result.Failure(MatterMessages.NotFound),
            };
        }
        catch (DuplicateArchiveNumberException)
        {
            return Result.Failure(MatterMessages.DuplicateArchiveNumber);
        }
        catch (DuplicateCaseNumberException)
        {
            return Result.Failure(MatterMessages.DuplicateCaseNumber);
        }
        catch (InvalidMatterClientsException)
        {
            return Result.Failure(MatterMessages.InvalidClients);
        }
    }
}
