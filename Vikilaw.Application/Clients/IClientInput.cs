namespace Vikilaw.Application.Clients;

/// <summary>
/// فیلدهای مشترک ورودی ثبت و ویرایش موکل. فیلد LawyerId عمداً وجود ندارد.
/// </summary>
public interface IClientInput
{
    string FirstName { get; }

    string LastName { get; }

    string NationalId { get; }

    string? PhoneNumber { get; }

    string? Email { get; }

    string? Address { get; }

    string? Notes { get; }
}
