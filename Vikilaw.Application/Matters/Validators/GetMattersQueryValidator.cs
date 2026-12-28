using FluentValidation;
using Vikilaw.Application.Matters.Queries;

namespace Vikilaw.Application.Matters.Validators;

public sealed class GetMattersQueryValidator : AbstractValidator<GetMattersQuery>
{
    public GetMattersQueryValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1).WithMessage("شماره‌ی صفحه نامعتبر است.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, MatterRules.MaxPageSize)
            .WithMessage("تعداد نتایج هر صفحه نامعتبر است.");

        RuleFor(x => x.SearchText)
            .MaximumLength(MatterRules.SearchTextMaxLength)
            .WithMessage("متن جست‌وجو نباید بیش از {MaxLength} کاراکتر باشد.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("وضعیت پرونده نامعتبر است.")
            .When(x => x.Status is not null);

        RuleFor(x => x.CreatedFrom)
            .Must(IsReasonableDate).WithMessage("تاریخ شروع نامعتبر است.")
            .When(x => x.CreatedFrom is not null);

        RuleFor(x => x.CreatedTo)
            .Must(IsReasonableDate).WithMessage("تاریخ پایان نامعتبر است.")
            .When(x => x.CreatedTo is not null);

        RuleFor(x => x)
            .Must(x => x.CreatedFrom!.Value <= x.CreatedTo!.Value)
            .WithMessage("تاریخ شروع نباید بعد از تاریخ پایان باشد.")
            .When(x => x.CreatedFrom is not null && x.CreatedTo is not null);
    }

    private static bool IsReasonableDate(DateOnly? date) =>
        date is { } value
        && value.Year >= MatterRules.MinFilterYear
        && value.Year <= MatterRules.MaxFilterYear;
}
