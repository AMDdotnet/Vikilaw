using FluentValidation;
using Vikilaw.Application.Clients.Commands;

namespace Vikilaw.Application.Clients.Validators;

public sealed class UpdateClientCommandValidator : ClientInputValidator<UpdateClientCommand>
{
    public UpdateClientCommandValidator()
    {
        RuleFor(x => x.ClientId)
            .NotEmpty().WithMessage(ClientMessages.NotFound);
    }
}
