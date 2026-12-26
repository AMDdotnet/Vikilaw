namespace Vikilaw.Application.Common.Exceptions;

/// <summary>
/// زمانی پرتاب می‌شود که ذخیره‌سازی به‌خاطر کد ملی تکراریِ یک موکل فعال از همان وکیل رد شود
/// (Unique Index فیلتردار UX_Clients_LawyerId_NationalId_Active).
/// این استثنا در Infrastructure پرتاب و در Handlerهای Application به پیام فارسی تبدیل می‌شود.
/// </summary>
public sealed class DuplicateNationalIdException : Exception
{
    public DuplicateNationalIdException()
        : base("An active client with the same national id already exists for this lawyer.")
    {
    }

    public DuplicateNationalIdException(Exception innerException)
        : base("An active client with the same national id already exists for this lawyer.", innerException)
    {
    }
}
