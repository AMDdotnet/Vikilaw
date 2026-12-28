namespace Vikilaw.Application.Clients;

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
