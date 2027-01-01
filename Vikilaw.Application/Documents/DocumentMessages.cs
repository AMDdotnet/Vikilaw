namespace Vikilaw.Application.Documents;

internal static class DocumentMessages
{
    public const string NotFound = "سند پیدا نشد.";

    public const string MatterNotFound = "پرونده پیدا نشد.";

    public const string MatterArchived = "پرونده بایگانی شده است و اسناد آن قابل تغییر نیست.";

    public const string Duplicate = "این فایل قبلاً در همین پرونده آپلود شده است.";

    public const string FileNameRequired = "نام فایل معتبر نیست.";

    public const string FileNameTooLong = "نام فایل بیش از ۲۵۵ نویسه است.";

    public const string ExtensionNotAllowed = "این نوع فایل مجاز نیست.";

    public const string ContentMismatch = "محتوای فایل با پسوند آن هم‌خوانی ندارد.";

    public const string Empty = "فایل خالی است.";

    public const string TooLarge = "حجم فایل بیشتر از ۲۵ مگابایت است.";

    public const string DescriptionTooLong = "توضیحات نباید بیشتر از ۱۰۰۰ نویسه باشد.";

    public const string StorageUnavailable = "فضای ذخیره‌سازی فایل در دسترس نیست. کمی بعد دوباره تلاش کنید.";

    public static string? For(DocumentWriteOutcome outcome) => outcome switch
    {
        DocumentWriteOutcome.Success => null,
        DocumentWriteOutcome.MatterArchived => MatterArchived,
        DocumentWriteOutcome.Duplicate => Duplicate,
        _ => NotFound,
    };
}
