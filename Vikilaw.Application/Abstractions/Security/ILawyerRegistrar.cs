using Vikilaw.Application.Common;
using Vikilaw.Application.Identity.Commands;

namespace Vikilaw.Application.Abstractions.Security;

/// <summary>
/// حساب کاربری (Identity) و پروفایل وکیل را به‌صورت یک عملیات منطقی واحد می‌سازد.
/// پیاده‌سازی در Infrastructure است، چون Application نباید به انواع ASP.NET Core Identity وابسته باشد.
/// </summary>
public interface ILawyerRegistrar
{
    /// <summary>
    /// در صورت موفقیت، شناسه‌ی حساب (برابر شناسه‌ی Lawyer) را برمی‌گرداند.
    /// در صورت شکست هیچ حساب یا پروفایل نیمه‌کاره‌ای باقی نمی‌ماند.
    /// </summary>
    Task<Result<Guid>> RegisterAsync(RegisterLawyerCommand command, CancellationToken cancellationToken = default);
}
