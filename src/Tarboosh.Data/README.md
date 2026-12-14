# Tarboosh.Data

طبقة البيانات للمشروع التجريبي: EF Core بوضع Database-First، **قراءة فقط**،
على قاعدة SQL Server الفعلية EFA12025.

## قواعد ملزمة
- لا Migrations على EFA12025 أبداً — القاعدة هي المرجع، والكود يُرسم عليها.
- `EfaDbContext.SaveChanges` يرمي استثناءً عمداً: الكتابة ممنوعة برمجياً.
- مستخدم SQL الخاص بالتطبيق بصلاحية `db_datareader` فقط، فالكتابة مستحيلة
  من جهة السيرفر أيضاً.

## إنشاء مستخدم القراءة فقط (ينفذه حسين بنفسه على جهازه)
```sql
USE [master];
CREATE LOGIN [tarboosh_trial] WITH PASSWORD = N'YOUR_PASSWORD';
USE [EFA12025];
CREATE USER [tarboosh_trial] FOR LOGIN [tarboosh_trial];
ALTER ROLE [db_datareader] ADD MEMBER [tarboosh_trial];
```
كلمة المرور تُكتب على الجهاز مباشرة ولا تُرسل بالمحادثة ولا تُرفع لـ GitHub.

## سلسلة الاتصال
`appsettings.json` المرفوع لـ GitHub قالب فقط (كلمة مرور وهمية) — لا تُكتب فيه
كلمة مرور حقيقية أبداً. انسخه باسم `appsettings.local.json` بجانبه في مشروع
التطبيق، وحط سلسلة الاتصال الحقيقية هناك: الملف المحلي مُتجاهَل في `.gitignore`
فيستحيل رفعه بالغلط، والتطبيق يقرأه بعد القالب فيتقدّم عليه. مثال Windows Authentication:
```json
{
  "ConnectionStrings": {
    "Efa12025": "Server=.\\SQLEXPRESS;Database=EFA12025;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```
أو بـ SQL Login: `Server=...;Database=EFA12025;User Id=tarboosh_trial;Password=YOUR_PASSWORD;TrustServerCertificate=True`

## المحتوى الحالي (المرحلة 1)
- `Entities/Account.cs` — رسم جدول dbo.Account (الأعمدة المقروءة فقط).
- `EfaDbContext` — سياق قراءة فقط.
- `Services/ChartOfAccountsService` — شجرة الحسابات + بحث.
- `DependencyInjection.AddTarbooshData(connectionString)` — نقطة التسجيل الوحيدة.
