using System.ComponentModel.DataAnnotations;
using Vikilaw.Application.Clients;
using Vikilaw.Application.Clients.Commands;
using Vikilaw.Application.Clients.DTOs;

namespace Vikilaw.Web.Components.Pages.Clients;

/// <summary>
/// مدل فرم ثبت/ویرایش موکل. اعتبارسنجی اینجا فقط برای بازخورد سریع به کاربر است؛
/// مرجع اصلی اعتبارسنجی، FluentValidation در لایه‌ی Application است.
/// </summary>
public sealed class ClientFormModel : IValidatableObject
{
    [Required(ErrorMessage = "نام را وارد کنید.")]
    [StringLength(ClientRules.NameMaxLength, ErrorMessage = "نام نباید بیش از {1} کاراکتر باشد.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "نام خانوادگی را وارد کنید.")]
    [StringLength(ClientRules.NameMaxLength, ErrorMessage = "نام خانوادگی نباید بیش از {1} کاراکتر باشد.")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "کد ملی را وارد کنید.")]
    [StringLength(ClientRules.PhoneRawMaxLength, ErrorMessage = "کد ملی باید ۱۰ رقم باشد.")]
    public string NationalId { get; set; } = string.Empty;

    [StringLength(ClientRules.PhoneRawMaxLength, ErrorMessage = "شماره‌ی تماس معتبر نیست.")]
    public string? PhoneNumber { get; set; }

    [StringLength(ClientRules.EmailMaxLength, ErrorMessage = "ایمیل نباید بیش از {1} کاراکتر باشد.")]
    public string? Email { get; set; }

    [StringLength(ClientRules.AddressMaxLength, ErrorMessage = "نشانی نباید بیش از {1} کاراکتر باشد.")]
    public string? Address { get; set; }

    [StringLength(ClientRules.NotesMaxLength, ErrorMessage = "یادداشت نباید بیش از {1} کاراکتر باشد.")]
    public string? Notes { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!string.IsNullOrWhiteSpace(NationalId) && !ClientInputNormalizer.IsValidNationalId(NationalId))
        {
            yield return new ValidationResult("کد ملی باید ۱۰ رقم باشد.", [nameof(NationalId)]);
        }

        if (!ClientInputNormalizer.IsValidPhone(PhoneNumber))
        {
            yield return new ValidationResult(
                "شماره‌ی تماس معتبر نیست. فقط ارقام (با + اختیاری در ابتدا) و بین ۷ تا ۱۵ رقم وارد کنید.",
                [nameof(PhoneNumber)]);
        }

        if (!string.IsNullOrWhiteSpace(Email) && !new EmailAddressAttribute().IsValid(Email.Trim()))
        {
            yield return new ValidationResult("قالب ایمیل معتبر نیست.", [nameof(Email)]);
        }
    }

    public CreateClientCommand ToCreateCommand() =>
        new(FirstName, LastName, NationalId, PhoneNumber, Email, Address, Notes);

    public UpdateClientCommand ToUpdateCommand(Guid clientId) =>
        new(clientId, FirstName, LastName, NationalId, PhoneNumber, Email, Address, Notes);

    public static ClientFormModel From(ClientDetailsDto client) => new()
    {
        FirstName = client.FirstName,
        LastName = client.LastName,
        NationalId = client.NationalId,
        PhoneNumber = client.PhoneNumber,
        Email = client.Email,
        Address = client.Address,
        Notes = client.Notes,
    };
}
