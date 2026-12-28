namespace Vikilaw.Application.Clients;

public static class ClientRules
{
    public const int NameMaxLength = 50;

    public const int NationalIdLength = 10;

    public const int PhoneRawMaxLength = 50;

    public const int PhoneMinDigits = 7;

    public const int PhoneMaxDigits = 15;

    public const int EmailMaxLength = 256;

    public const int AddressMaxLength = 500;

    public const int NotesMaxLength = 2000;

    public const int SearchTextMaxLength = 100;

    public const int MaxSearchTokens = 5;

    public const int MaxPageSize = 100;

    public const int DefaultPageSize = 20;
}
