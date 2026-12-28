using FluentValidation;
using Vikilaw.Application.Matters.Commands;

namespace Vikilaw.Application.Matters.Validators;

public sealed class UpdateMatterCommandValidator : MatterInputValidator<UpdateMatterCommand>
{
    public UpdateMatterCommandValidator()
    {
        RuleFor(x => x.MatterId)
            .NotEmpty().WithMessage(MatterMessages.NotFound);
    }
}
