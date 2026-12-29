using FluentValidation;

namespace Vikilaw.Application.Matters.Validators;

public abstract class MatterInputValidator<T> : AbstractValidator<T>
    where T : IMatterInput
{
    protected MatterInputValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.ArchiveNumber)
            .NotEmpty().WithMessage("شماره بایگانی پرونده را وارد کنید.")
            .MaximumLength(MatterRules.ArchiveNumberMaxLength)
            .WithMessage("شماره بایگانی نباید بیش از {MaxLength} کاراکتر باشد.");

        RuleFor(x => x.CaseNumber)
            .NotEmpty().WithMessage("شماره پرونده را وارد کنید.")
            .MaximumLength(MatterRules.CaseNumberMaxLength)
            .WithMessage("شماره پرونده نباید بیش از {MaxLength} کاراکتر باشد.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("عنوان پرونده را وارد کنید.")
            .MaximumLength(MatterRules.TitleMaxLength)
            .WithMessage("عنوان نباید بیش از {MaxLength} کاراکتر باشد.");

        RuleFor(x => x.Subject)
            .MaximumLength(MatterRules.SubjectMaxLength)
            .WithMessage("موضوع نباید بیش از {MaxLength} کاراکتر باشد.");

        RuleFor(x => x.Description)
            .MaximumLength(MatterRules.DescriptionMaxLength)
            .WithMessage("شرح پرونده نباید بیش از {MaxLength} کاراکتر باشد.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("وضعیت پرونده نامعتبر است.");

        RuleFor(x => x.Clients)
            .NotNull().WithMessage("حداقل یک موکل برای پرونده انتخاب کنید.")
            .Must(clients => clients.Count > 0).WithMessage("حداقل یک موکل برای پرونده انتخاب کنید.")
            .Must(clients => clients.Count <= MatterRules.MaxClientsPerMatter)
            .WithMessage($"تعداد موکلان یک پرونده نباید بیش از {MatterRules.MaxClientsPerMatter} باشد.")
            .Must(clients => clients.All(c => c.ClientId != Guid.Empty))
            .WithMessage(MatterMessages.InvalidClients)
            .Must(clients => clients.Select(c => c.ClientId).Distinct().Count() == clients.Count)
            .WithMessage("یک موکل نمی‌تواند چند بار به پرونده اضافه شود.");

        RuleForEach(x => x.Clients).ChildRules(client =>
        {
            client.RuleLevelCascadeMode = CascadeMode.Stop;

            client.RuleFor(c => c.RoleInMatter)
                .MaximumLength(MatterRules.RoleInMatterMaxLength)
                .WithMessage("نقش موکل در پرونده نباید بیش از {MaxLength} کاراکتر باشد.");

            client.RuleFor(c => c.Notes)
                .MaximumLength(MatterRules.LinkNotesMaxLength)
                .WithMessage("یادداشت موکل در پرونده نباید بیش از {MaxLength} کاراکتر باشد.");
        }).When(x => x.Clients is not null);
    }
}
