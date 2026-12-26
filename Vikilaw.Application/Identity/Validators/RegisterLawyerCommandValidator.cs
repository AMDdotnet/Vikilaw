using FluentValidation;
using Vikilaw.Application.Identity.Commands;

namespace Vikilaw.Application.Identity.Validators;

public sealed class RegisterLawyerCommandValidator : AbstractValidator<RegisterLawyerCommand>
{
    public RegisterLawyerCommandValidator()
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

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("ایمیل را وارد کنید.")
            .MaximumLength(IdentityRules.EmailMaxLength)
            .WithMessage("ایمیل نباید بیش از {MaxLength} کاراکتر باشد.")
            .EmailAddress().WithMessage("قالب ایمیل معتبر نیست.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("رمز عبور را وارد کنید.")
            .MinimumLength(IdentityRules.PasswordMinLength)
            .WithMessage("رمز عبور باید حداقل {MinLength} کاراکتر باشد.")
            .MaximumLength(IdentityRules.PasswordMaxLength)
            .WithMessage("رمز عبور نباید بیش از {MaxLength} کاراکتر باشد.");

        RuleFor(x => x.TimeZoneId)
            .Must(SupportedTimeZones.IsSupported)
            .WithMessage("منطقه‌ی زمانی انتخاب‌شده معتبر نیست.");
    }
}
