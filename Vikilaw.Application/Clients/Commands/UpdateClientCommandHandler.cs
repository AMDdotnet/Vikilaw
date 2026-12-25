using FluentValidation;
using Vikilaw.Application.Abstractions.CurrentUser;
using Vikilaw.Application.Abstractions.Persistence;
using Vikilaw.Application.Common;
using Vikilaw.Application.Common.Exceptions;

namespace Vikilaw.Application.Clients.Commands;

public sealed class UpdateClientCommandHandler(
    IValidator<UpdateClientCommand> validator,
    ICurrentLawyer currentLawyer,
    IClientStore store,
    TimeProvider timeProvider)
{
    public async Task<Result> HandleAsync(
        UpdateClientCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var validation = await validator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
        {
            return Result.Failure(validation.Errors.Select(x => x.ErrorMessage).Distinct());
        }

        var data = ClientInputNormalizer.ToData(command);
        var lawyerId = await currentLawyer.GetLawyerIdAsync(cancellationToken);

        try
        {
            var outcome = await store.UpdateAsync(
                lawyerId,
                command.ClientId,
                data,
                timeProvider.GetUtcNow(),
                cancellationToken);

            return outcome switch
            {
                ClientUpdateOutcome.Updated => Result.Success(),
                ClientUpdateOutcome.Archived => Result.Failure(ClientMessages.ArchivedNotEditable),
                _ => Result.Failure(ClientMessages.NotFound),
            };
        }
        catch (DuplicateNationalIdException)
        {
            return Result.Failure(ClientMessages.DuplicateNationalId);
        }
    }
}
