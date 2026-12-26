using FluentValidation;
using Vikilaw.Application.Identity.Commands;

namespace Vikilaw.Application.Identity.Validators;

public sealed class UpdateLawyerProfileCommandValidator : AbstractValidator<UpdateLawyerProfileCommand>
{
    public UpdateLawyerProfileCommandValidator()
    {
        // برای هر فیلد فقط اولین خطا نمایش داده شود.
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("نام را وارد کنید.")
            .MaximumLength(IdentityRules.NameMaxLength)
            .WithMessage("نام نباید بیش از {MaxLength} کاراکتر باشد.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("نام خانوادگی را وارد کنید.")
            .MaximumLength(IdentityRules.NameMaxLength)
            .WithMessage("نام خانوادگی نباید بیش از {MaxLength} کاراکتر باشد.");

        RuleFor(x => x.TimeZoneId)
            .Must(SupportedTimeZones.IsSupported)
            .WithMessage("منطقه‌ی زمانی انتخاب‌شده معتبر نیست.");
    }
}
