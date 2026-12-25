namespace Vikilaw.Application.Clients;

internal static class ClientMessages
{
    // عمداً برای «وجود ندارد» و «متعلق به وکیل دیگر است» یک پیام یکسان استفاده می‌شود
    // تا وجود رکوردهای دیگران قابل کشف نباشد.
    public const string NotFound = "موکل پیدا نشد.";

    public const string DuplicateNationalId = "موکل فعالی با این کد ملی قبلاً ثبت شده است.";

    public const string ArchivedNotEditable = "موکل بایگانی‌شده قابل ویرایش نیست.";

    public const string ArchiveFailed = "موکل پیدا نشد یا قبلاً بایگانی شده است.";
}
