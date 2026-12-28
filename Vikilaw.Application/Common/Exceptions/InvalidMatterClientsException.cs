namespace Vikilaw.Application.Common.Exceptions;

/// <summary>
/// حداقل یکی از موکلان انتخاب‌شده وجود ندارد، متعلق به وکیل دیگری است، یا بایگانی شده و تازه اضافه می‌شود.
/// </summary>
public sealed class InvalidMatterClientsException : Exception
{
    public InvalidMatterClientsException()
        : base("One or more selected clients are invalid for this matter.")
    {
    }
}
