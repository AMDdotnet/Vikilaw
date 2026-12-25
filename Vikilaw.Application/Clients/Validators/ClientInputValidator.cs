using FluentValidation;

namespace Vikilaw.Application.Clients.Validators;

/// <summary>قواعد مشترک ثبت و ویرایش موکل.</summary>
public abstract class ClientInputValidator<T> : AbstractValidator<T>
    where T : IClientInput
{
    protected ClientInputValidator()
    {
        // برای هر فیلد فقط اولین خطا نمایش داده شود.
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("نام را وارد کنید.")
            .MaximumLength(ClientRules.NameMaxLength)
            .WithMessage("نام نباید بیش از {MaxLength} کاراکتر باشد.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("نام خانوادگی را وارد کنید.")
            .MaximumLength(ClientRules.NameMaxLength)
            .WithMessage("نام خانوادگی نباید بیش از {MaxLength} کاراکتر باشد.");

        RuleFor(x => x.NationalId)
            .NotEmpty().WithMessage("کد ملی را وارد کنید.")
            .MaximumLength(ClientRules.PhoneRawMaxLength)
            .WithMessage("کد ملی باید ۱۰ رقم باشد.")
            .Must(ClientInputNormalizer.IsValidNationalId)
            .WithMessage("کد ملی باید ۱۰ رقم باشد.");

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(ClientRules.PhoneRawMaxLength)
            .WithMessage("شماره‌ی تماس معتبر نیست.")
            .Must(ClientInputNormalizer.IsValidPhone)
            .WithMessage("شماره‌ی تماس معتبر نیست. فقط ارقام (با + اختیاری در ابتدا) و بین ۷ تا ۱۵ رقم وارد کنید.");

        RuleFor(x => x.Email)
            .MaximumLength(ClientRules.EmailMaxLength)
            .WithMessage("ایمیل نباید بیش از {MaxLength} کاراکتر باشد.")
            .EmailAddress().WithMessage("قالب ایمیل معتبر نیست.")
            .When(x => !string.IsNullOrWhiteSpace(x.Email));

        RuleFor(x => x.Address)
            .MaximumLength(ClientRules.AddressMaxLength)
            .WithMessage("نشانی نباید بیش از {MaxLength} کاراکتر باشد.");

        RuleFor(x => x.Notes)
            .MaximumLength(ClientRules.NotesMaxLength)
            .WithMessage("یادداشت نباید بیش از {MaxLength} کاراکتر باشد.");
    }
}
