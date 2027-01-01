# Vikilaw (ویکیلو)

سامانه‌ی مدیریت پرونده‌ی وکلا — ASP.NET Core 10، Blazor Web App (Interactive Server)، EF Core 10 و PostgreSQL.

## ذخیره‌سازی اسناد

فایل‌های پرونده در یک bucket خصوصی سازگار با S3 نگهداری می‌شوند.

برای توسعه روی Windows می‌توان از [SeaweedFS](https://github.com/seaweedfs/seaweedfs/releases) استفاده کرد. فایل `weed.exe` را دریافت و در PowerShell اجرا کنید:

```powershell
$env:AWS_ACCESS_KEY_ID = "<access-key>"
$env:AWS_SECRET_ACCESS_KEY = "<secret-key>"
$env:S3_BUCKET = "vikilaw-documents"
.\weed.exe mini -dir="C:\vikilaw-storage"
```

سپس همان کلیدها را در User Secrets ثبت کنید:

```powershell
dotnet user-secrets set "Storage:S3:AccessKey" "<access-key>" --project Vikilaw.Web
dotnet user-secrets set "Storage:S3:SecretKey" "<secret-key>" --project Vikilaw.Web
```

سرویس محلی را در معرض شبکه قرار ندهید. در محیط عملیاتی از HTTPS، کلیدهای محدود به همین bucket و bucket بدون دسترسی عمومی استفاده کنید.
