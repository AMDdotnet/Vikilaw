using FluentValidation;
using Vikilaw.Application.Clients.Queries;

namespace Vikilaw.Application.Clients.Validators;

public sealed class GetClientsQueryValidator : AbstractValidator<GetClientsQuery>
{
    public GetClientsQueryValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1).WithMessage("شماره‌ی صفحه نامعتبر است.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, ClientRules.MaxPageSize)
            .WithMessage("تعداد نتایج هر صفحه نامعتبر است.");

        RuleFor(x => x.SearchText)
            .MaximumLength(ClientRules.SearchTextMaxLength)
            .WithMessage("متن جست‌وجو نباید بیش از {MaxLength} کاراکتر باشد.");
    }
}
