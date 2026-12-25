namespace Vikilaw.Application.Clients.Commands;

/// <summary>عمداً فیلد LawyerId ندارد؛ مالک همیشه وکیل احراز هویت‌شده‌ی جاری است.</summary>
public sealed record CreateClientCommand(
    string FirstName,
    string LastName,
    string NationalId,
    string? PhoneNumber,
    string? Email,
    string? Address,
    string? Notes) : IClientInput;
