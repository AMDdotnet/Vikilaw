# Vikilaw (ویکیلو)

سامانه‌ی مدیریت پرونده‌ی وکلا — ASP.NET Core 10، Blazor Web App (Interactive Server)، EF Core 10 و PostgreSQL.

## راه‌اندازی محلی

رشته‌ی اتصال دیتابیس در Git نگهداری نمی‌شود. آن را با User Secrets تنظیم کنید:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=VikilawDb;Username=postgres;Password=<password>" --project Vikilaw.Web
```

سپس Migration را اعمال کنید (Package Manager Console، پروژه‌ی پیش‌فرض: `Vikilaw.Infrastructure`):

```powershell
Update-Database -Project Vikilaw.Infrastructure -StartupProject Vikilaw.Web
```

برای اجرای `dotnet ef` رشته‌ی اتصال از User Secrets همین پروژه (یا متغیر محیطی `ConnectionStrings__DefaultConnection`) خوانده می‌شود.
