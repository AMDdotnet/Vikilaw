using System.ComponentModel.DataAnnotations;
using Vikilaw.Application.Matters;
using Vikilaw.Application.Matters.Commands;
using Vikilaw.Application.Matters.DTOs;
using Vikilaw.Domain.Enums;

namespace Vikilaw.Web.Components.Pages.Matters;

public sealed class MatterClientFormItem
{
    public Guid ClientId { get; set; }

    public string DisplayName { get; set; } = string.Empty;

    public string NationalId { get; set; } = string.Empty;

    public bool IsClientArchived { get; set; }

    public string? RoleInMatter { get; set; }

    public string? Notes { get; set; }
}

/// <summary>
/// مدل فرم پرونده. اعتبارسنجی اینجا فقط برای بازخورد سریع است؛ مرجع اصلی FluentValidation در Application است.
/// </summary>
public sealed class MatterFormModel
{
    [Required(ErrorMessage = "شماره‌ی داخلی پرونده را وارد کنید.")]
    [StringLength(MatterRules.InternalNumberMaxLength, ErrorMessage = "شماره‌ی داخلی نباید بیش از {1} کاراکتر باشد.")]
    public string InternalNumber { get; set; } = string.Empty;

    [StringLength(MatterRules.CourtCaseNumberMaxLength, ErrorMessage = "شماره‌ی پرونده‌ی قضایی نباید بیش از {1} کاراکتر باشد.")]
    public string? CourtCaseNumber { get; set; }

    [Required(ErrorMessage = "عنوان پرونده را وارد کنید.")]
    [StringLength(MatterRules.TitleMaxLength, ErrorMessage = "عنوان نباید بیش از {1} کاراکتر باشد.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(MatterRules.SubjectMaxLength, ErrorMessage = "موضوع نباید بیش از {1} کاراکتر باشد.")]
    public string? Subject { get; set; }

    [StringLength(MatterRules.DescriptionMaxLength, ErrorMessage = "شرح پرونده نباید بیش از {1} کاراکتر باشد.")]
    public string? Description { get; set; }

    public MatterStatus Status { get; set; } = MatterStatus.Active;

    public List<MatterClientFormItem> Clients { get; } = [];

    private List<MatterClientInput> ToClientInputs() =>
        Clients.Select(x => new MatterClientInput(x.ClientId, x.RoleInMatter, x.Notes)).ToList();

    public CreateMatterCommand ToCreateCommand() =>
        new(InternalNumber, CourtCaseNumber, Title, Subject, Description, Status, ToClientInputs());

    public UpdateMatterCommand ToUpdateCommand(Guid matterId) =>
        new(matterId, InternalNumber, CourtCaseNumber, Title, Subject, Description, Status, ToClientInputs());

    public static MatterFormModel From(MatterDetailsDto matter)
    {
        var model = new MatterFormModel
        {
            InternalNumber = matter.InternalNumber,
            CourtCaseNumber = matter.CourtCaseNumber,
            Title = matter.Title,
            Subject = matter.Subject,
            Description = matter.Description,
            Status = matter.Status,
        };

        foreach (var client in matter.Clients)
        {
            model.Clients.Add(new MatterClientFormItem
            {
                ClientId = client.ClientId,
                DisplayName = $"{client.FirstName} {client.LastName}",
                NationalId = client.NationalId,
                IsClientArchived = client.IsClientArchived,
                RoleInMatter = client.RoleInMatter,
                Notes = client.Notes,
            });
        }

        return model;
    }
}
