namespace Vikilaw.Application.Identity.Commands;

public sealed record RegisterLawyerCommand(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    string TimeZoneId)
{
    // جلوگیری از درز رمز عبور در لاگ‌ها: ToString پیش‌فرض Record همه‌ی خصوصیت‌ها را چاپ می‌کند.
    public override string ToString() => nameof(RegisterLawyerCommand);
}
