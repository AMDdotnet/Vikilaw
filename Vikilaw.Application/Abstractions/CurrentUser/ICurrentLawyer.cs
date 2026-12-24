namespace Vikilaw.Application.Abstractions.CurrentUser;

/// <summary>
/// شناسه‌ی وکیل احراز هویت‌شده را در اختیار Use Caseها می‌گذارد.
/// شناسه هرگز از ورودی کاربر (فرم، URL، DTO) خوانده نمی‌شود؛ فقط از هویت سمت سرور.
/// پیاده‌سازی در لایه‌ی Web قرار دارد تا Application به هیچ نوع وب‌محور وابسته نباشد.
/// </summary>
public interface ICurrentLawyer
{
    /// <summary>
    /// شناسه‌ی وکیل جاری را برمی‌گرداند.
    /// </summary>
    /// <exception cref="Common.Exceptions.NotAuthenticatedException">کاربر احراز هویت نشده یا شناسه‌ی او معتبر نیست.</exception>
    ValueTask<Guid> GetLawyerIdAsync(CancellationToken cancellationToken = default);
}
