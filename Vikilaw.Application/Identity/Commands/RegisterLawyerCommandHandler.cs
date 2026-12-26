using FluentValidation;
using Vikilaw.Application.Abstractions.Security;
using Vikilaw.Application.Common;

namespace Vikilaw.Application.Identity.Commands;

public sealed class RegisterLawyerCommandHandler(
    IValidator<RegisterLawyerCommand> validator,
    ILawyerRegistrar registrar)
{
    public async Task<Result<Guid>> HandleAsync(
        RegisterLawyerCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var validation = await validator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<Guid>.Failure(
                validation.Errors.Select(x => x.ErrorMessage).Distinct());
        }

        var normalized = command with
        {
            FirstName = command.FirstName.Trim(),
            LastName = command.LastName.Trim(),
            Email = command.Email.Trim(),
            TimeZoneId = command.TimeZoneId.Trim(),
        };

        return await registrar.RegisterAsync(normalized, cancellationToken);
    }
}
