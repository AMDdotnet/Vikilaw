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

public sealed class MatterFormModel
{
    [Required(ErrorMessage = "شماره بایگانی پرونده را وارد کنید.")]
    [StringLength(MatterRules.ArchiveNumberMaxLength, ErrorMessage = "شماره بایگانی نباید بیش از {1} کاراکتر باشد.")]
    public string ArchiveNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "شماره پرونده را وارد کنید.")]
    [StringLength(MatterRules.CaseNumberMaxLength, ErrorMessage = "شماره پرونده نباید بیش از {1} کاراکتر باشد.")]
    public string CaseNumber { get; set; } = string.Empty;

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
        new(ArchiveNumber, CaseNumber, Title, Subject, Description, Status, ToClientInputs());

    public UpdateMatterCommand ToUpdateCommand(Guid matterId) =>
        new(matterId, ArchiveNumber, CaseNumber, Title, Subject, Description, Status, ToClientInputs());

    public static MatterFormModel From(MatterDetailsDto matter)
    {
        var model = new MatterFormModel
        {
            ArchiveNumber = matter.ArchiveNumber,
            CaseNumber = matter.CaseNumber,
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
