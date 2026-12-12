# SchoolSystem — نظام إدارة مدرسة (C# / .NET 8 / SQL Server)
**نسخة معمارية نظيفة — 5 طبقات، عربية + فرنسية، أمان OWASP**

المشروع مبني على واجهات مشروع `Al-SAFWA/School-project` (المحفوظة كمرجع تصميمي)، لكن الكود أعيد تأسيسه من الصفر وفق قواعد هندسية صارمة.

---

## 1) لماذا لا يعمل مشروعكم الحالي؟ (نتيجة الفحص)

- ❌ `SQLQuery3.sql`: **24 خطأً** تمنع تنفيذ السكربت — أولها `PRIMARY KEY (ACADEMIC_YEARS)` وعمود غير موجود، و`ALTER TABLE` داخل `CREATE TABLE`.
- ❌ المصادقة وهمية: كلمة المرور `manger / 000` مكتوبة في الكود (`Form1.cs`).
- ❌ 217 معالج حدث فارغ؛ لا استعلام بيانات واحد يعمل؛ `Fdgv.cs` لا يُترجم.
- ✅ الواجهات: 26 نموذجاً بتصميم جيد — **هذا ما نبنيه عليه**.

📄 التقرير الكامل مع الأدلة: [`docs/01_Audit_Report.md`](docs/01_Audit_Report.md) • الخطة: [`docs/02_Roadmap.md`](docs/02_Roadmap.md)

---

## 2) البنية — 5 طبقات بلا API

```
┌──────────────────────────────────────────────┐
│ 1. Presentation (WinForms .NET 8)            │  ← شاشات + Controllers، بلا SQL
├──────────────────────────────────────────────┤
│ 2. Business (Services + Authorization)       │  ← كل القواعد والحسابات
├──────────────────────────────────────────────┤
│ 3. DataAccess (Repositories + SqlClient)     │  ← Parameters فقط، Transactions
├──────────────────────────────────────────────┤
│ 4. Shared (Security / i18n / Exceptions)     │  ← عرضية، صفر حزم
├──────────────────────────────────────────────┤
│ 5. SQL Server (SchoolDB)                     │  ← علاقات وقيود وفهارس، لا منطق
└──────────────────────────────────────────────┘
```

| المشروع | يعتمد على | الغرض |
|---|---|---|
| `School.Shared` | — | PBKDF2، سياسة كلمات المرور، الرموز، الترجمة ar/fr، رموز الأخطاء |
| `School.Business` | Shared | الخدمات، RBAC، حساب المعدلات والتقديرات |
| `School.DataAccess` | Business, Shared | المستودعات (Repositories) و`SqlConnectionFactory` |
| `School.Presentation` | الكل | WinForms + Composition Root (بلا حزمة DI) |
| `School.Tests` | Shared, Business | اختبارات الوحدة (xUnit) |

**الاتجاه أحادي:** الواجهة لا تُستدعى من الخدمات، وقاعدة البيانات لا تحتوي أي منطق.

---

## 3) الأمان المطبّق

| التهديد | الإجراء |
|---|---|
| كلمات مرور مسروقة | **PBKDF2-HMAC-SHA256 / 210,000 دورة** + Salt عشوائي لكل مستخدم + مقارنة ثابتة الزمن |
| تخمين كلمة المرور | قفل 15 دقيقة بعد 5 محاولات (يُسجَّل في `Users` وفي `AuditLog`) |
| جلسات مسروقة | الرمز عشوائي 256-bit، وتُخزَّن **هاشه** فقط في `UserSessions` |
| كشف معلومات الحساب | رسالة خطأ واحدة: `ERR_INVALID_CREDENTIALS` (لا نفرّق بين مستخدم غير موجود وكلمة مرور خاطئة) |
| SQL Injection | كل الاستعلامات `SqlParameter`، ولا بناء SQL بالنصوص |
| تصعيد الصلاحيات | `AuthorizationGuard.Require(user, permission)` في **كل** دالة خدمة — لا الاعتماد على إخفاء الأزرار |
| تسريب بيانات حساسة | الهاش لا يخرج من `UserRepository`؛ الواجهة لا تستقبل ولا تعرض أي حقل حساس |
| حذف/تعديل خبيث | `DENY DELETE` على `Payments/Invoices/AuditLog/Students` للحساب `school_app` |
| فقدان الأثر | `AuditLog` لكل إضافة/تعديل/دخول |
| أسرار في Git | السلسلة من `appsettings.json` أو `SCHOOLDB_CONNECTION`؛ `.gitignore` يمنع `*.env`, `secrets.json`, `*.bak` |

> ملاحظة صريحة: لا يوجد نظام «غير قابل للاختراق». هذه إجراءات تخفض الاحتمال والخسارة بشكل حقيقي، والأهم: نمط كود يجعل الأخطاء الأمنية مرئية وقابلة للسد.

---

## 4) التشغيل

### أ) قاعدة البيانات (SSMS)
```sql
-- بالترتيب
:r 00_Recreated_SchoolDB.sql      -- إنشاء SchoolDB
:r 01_Seed_Reference_Data.sql     -- الصلاحيات + الأدوار + بيانات أولية
:r 02_Security_LeastPrivilege.sql -- حساب التطبيق بأقل صلاحية
```
أو افتح كل ملف في SSMS واضغط **F5** بالترتيب.

**الحساب الأولي:** `Admin` / `ChangeMe!2026` — يُطلب تغييره عند أول دخول.

### ب) التطبيق
```powershell
dotnet user-secrets init --project src\School.Presentation   # محلياً فقط
# أو متغير بيئة:
$env:SCHOOLDB_CONNECTION = "Data Source=.\SQLEXPRESS;Initial Catalog=SchoolDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"

dotnet build SchoolSystem.sln
dotnet test  SchoolSystem.sln
dotnet run   --project src\School.Presentation
```

> بيئة العمل هنا Linux — لم أستطع تنفيذ `dotnet build` فعلياً. الكود مكتوب يدوياً، وطبقاته ذاكرية (Stateless). افتح الحل على Windows وسأصلح أي خطأ ترجمة فوراً إن ظهر.

---

## 5) بنية الملفات

```
SchoolSystem.sln
SQL/
  00_Recreated_SchoolDB.sql
  01_Seed_Reference_Data.sql
  02_Security_LeastPrivilege.sql
src/
  School.Shared/
    Security/PasswordHasher.cs      PasswordPolicy.cs      TokenGenerator.cs
    Text/Translator.cs              Exceptions/BusinessException.cs
  School.Business/
    Abstractions/IAuthenticationService.cs  IRepositories.cs
    Authorization/AuthorizationGuard.cs      Permissions.cs
    Models/SessionUser.cs  AcademicModels.cs  FinanceModels.cs
    Services/AuthenticationService.cs  StudentsService.cs  AttendanceService.cs
             GradesService.cs  FinanceService.cs  GradingCalculator.cs
  School.DataAccess/
    SqlConnectionFactory.cs
    Repositories/UserRepository.cs StudentRepository.cs AcademicRepository.cs
                 FinanceRepository.cs AuditRepository.cs DashboardRepository.cs
  School.Presentation/
    Program.cs  AppSession.cs  appsettings.json
    Composition/CompositionRoot.cs  ApplicationHost.cs
    Helpers/UiTheme.cs
    Login/LoginForm.cs LoginForm.Designer.cs LoginController.cs
    Shell/MainForm.cs MainForm.Designer.cs          ← الشاشة الرئيسية
    Views/DashboardView.cs PlaceholderView.cs      ← لوحة تحكم + صفحات مؤقتة
tests/School.Tests/
  PasswordHasherTests.cs  PasswordPolicyTests.cs  GradingCalculatorTests.cs
docs/01_Audit_Report.md  02_Roadmap.md  03_Product_And_Deployment.md  04_Simplification_Log.md
```

---

## 6) الترجمة (ar/fr)

- `Translator` يغطي رموز النظام، وأسماء الفصول، والثقافة الرقمية (`ar-MR` / `fr-MR`).
- `AppSession.Language` يحدد `RightToLeft` والـ Culture في مكان واحد.
- في الواجهة: **لا تكتب نصاً مباشراً** — استخدم `_app.T("CODE")`، وأضف المفتاح في `UiText` أو `.resx`.
- الواجهة تعرض التقدير العربي (ممتاز/جيد) في العربية و`A+/B/F` في الفرنسية.

## 6.1) مبدأ البساطة (قاعدة ملزمة)

> كل شاشة جديدة = `View` واحد + `Designer` واحد. **لا نضيف خدمة أو جدولاً أو مشروعاً إلا إذا طلبته شاشة تعمل فعلاً.**

- لا جلسات مخزّنة ولا «تذكّرني» (تطبيق سطح مكتب = دخول بسيط).
- لا خدمة مالية قبل بناء شاشتها (الجداول جاهزة، الخدمة تُضاف عند الحاجة).
- حسابات المعدلات داخل `GradesService` — ملف واحد يخدم مكان استخدامه.
- تفاصيل ما حُذف ولماذا: [`docs/04_Simplification_Log.md`](docs/04_Simplification_Log.md)

## 7) المساهمة — قواعد ثابتة

1. لا SQL داخل `School.Presentation`.
2. لا حساب داخل SQL (لا SUM/AVG منطقية، لا Triggers).
3. كل عملية جديدة: `Permission` + `AuthorizationGuard` + سطر تدقيق.
4. كل ملف: مسؤولية واحدة، وأقل من 250 سطراً.
5. لا حزمة NuGet جديدة بلا مبرر مكتوب في PR.
6. كل نص واجهة عبر مفاتيح ترجمة (ar/fr).
