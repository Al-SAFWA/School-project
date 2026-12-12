# دليل التشغيل والرفع — خطوة بخطوة

> اتبع الأرقام بالترتيب. لا تحذف شيئاً من مستودعكم القديم.

---

# الجزء الأول — تشغيل النسخة على جهازك

## 1) ما تحتاجه أولاً (تحقق منه مرة واحدة)

| البرنامج | كيف تتأكد | إن لم يكن موجوداً |
|---|---|---|
| Windows 10/11 | — | — |
| **.NET 8 SDK** | `dotnet --version` يعطي `8.x` | https://dotnet.microsoft.com/download/dotnet/8.0 |
| **SQL Server** (Express كافٍ) | افتح SSMS واتصل | https://www.microsoft.com/sql-server/sql-server-downloads |
| **SSMS** | يفتح بلا خطأ | https://aka.ms/ssms |
| **Git** (للرفع فقط) | `git --version` | https://git-scm.com |

## 2) فك الحزمة

```
1. انقر يمين على SchoolSystem_git_repo.zip → Extract All
2. ستحصل على مجلد: School-project-git
3. انسخه إلى مكان بلا مسافات في المسار، مثل:  C:\Work\School
```

## 3) إنشاء قاعدة البيانات (SSMS)

افتح SSMS → **New Query** → ونفّذ الملفات بالترتيب من مجلد `SQL`:

| # | الملف | ماذا يفعل |
|---|---|---|
| 1 | `00_Recreated_SchoolDB.sql` | ينشئ قاعدة `SchoolDB` + كل الجداول والفهارس |
| 2 | `00b_SchoolSettings_And_Versioning.sql` | إعدادات المدرسة + الترخيص + ترقيم النسخ |
| 3 | `01_Seed_Reference_Data.sql` | الصلاحيات والأدوار والبيانات الأولية + الحساب `Admin` |
| 4 | `02_Security_LeastPrivilege.sql` | ينشئ حساب `school_app` بأقل صلاحية |
| 5 | `03_Grant_NewTables.sql` | صلاحيات جداول الإعدادات |

**بعد التنفيذ تحقق:**
```sql
USE SchoolDB;
SELECT COUNT(*) FROM Students;   -- يجب أن يعطي 10
SELECT Username FROM Users;      -- يجب أن يعطي Admin
```

## 4) ضبط الاتصال

افتح `src\School.Presentation\appsettings.json` وعدّل `Data Source`:

```json
"ConnectionString": "Data Source=.\\SQLEXPRESS;Initial Catalog=SchoolDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"
```

| سيرفرك | اكتب |
|---|---|
| SQL Server Express | `.\\SQLEXPRESS` |
| النسخة العادية | `.` أو `(local)` |
| سيرفر مسمّى | `SERVERNAME\\INSTANCE` |

> **لا تعرف اسم السيرفر؟** افتح SSMS، واقرأ الاسم في نافذة الاتصال، أو `SELECT @@SERVERNAME;`
>
> **بديل:** ضع السلسلة في متغير بيئة قبل التشغيل:
> ```powershell
> $env:SCHOOLDB_CONNECTION = "Data Source=.\SQLEXPRESS;Initial Catalog=SchoolDB;Integrated Security=True;TrustServerCertificate=True"
> ```

## 5) التشغيل

```powershell
cd C:\Work\School\School-project-git

dotnet restore
dotnet build
dotnet run --project src\School.Presentation
```

**الدخول:** `Admin` / `ChangeMe!2026` (سيُطلب تغييره إن فُعّل ذلك).

## 6) إن ظهر خطأ

| الرسالة | الحل |
|---|---|
| `تعذّر الاتصال بقاعدة البيانات` | راجع خطوة 4، وتأكد أن خدمة `SQL Server (SQLEXPRESS)` تعمل (Services.msc) |
| `Cannot open database "SchoolDB"` | لم تنفّذ السكربتات — ارجع لخطوة 3 |
| `Login failed for user` | استخدم `Integrated Security=True` أو حساب `sa` مع تفعيل Mixed Mode |
| `The type or namespace 'ReaLTaiizor' could not be found` | `dotnet restore` لم يكتمل — شغّله وحده ثم أعد البناء |
| `NETSDK1045` | نسخة .NET قديمة — ثبّت .NET 8 SDK |

**أرسل لي نص الخطأ كاملاً** (نسخاً ولصقاً) وسأصلحه — لا تحاول تعديل الكود بنفسك.

---

# الجزء الثاني — رفع النسخة إلى GitHub

## 7) افتح المجلد الصحيح

```powershell
cd C:\Work\School\School-project-git
git status
```
يجب أن ترى: `On branch main` و `nothing to commit, working tree clean`.

## 8) اربط مستودعكم

```powershell
git remote add origin https://github.com/Al-SAFWA/School-project.git
git fetch origin
```

## 9) ارفع على **فرع جديد** (لا تلمس main)

```powershell
git push -u origin main:feature/layered-architecture
```

> **ماذا يحدث؟** يُنشأ فرع `feature/layered-architecture` على GitHub يحتوي 11 commit جديدة.
> **فرع `main` القديم يبقى كما هو تماماً** — كودكم `login1/` بلا أي تغيير.

## 10) افتح Pull Request

1. اذهب إلى https://github.com/Al-SAFWA/School-project
2. سيظهر شريط أخضر: **Compare & pull request** → اضغطه
3. اكتب عنواناً: `المرحلة 0: الأساس التقني (5 طبقات + قاعدة جديدة + أمان)`
4. راجع الملفات → **Create pull request**
5. **لا تدمج الآن** حتى تُشغّل النسخة وتتأكد (خطوة 5).

## 11) بعد التأكد — الدمج

اضغط **Merge pull request** على GitHub. أو محلياً:

```powershell
git checkout -b main origin/main
git merge feature/layered-architecture
git push origin main
```

## 12) إن أردت التراجع عن كل شيء

```powershell
# احذف الفرع من GitHub (main لم يُلمس)
git push origin --delete feature/layered-architecture
```

**لن يضيع أي شيء من كودكم القديم.**

---

# قواعد يجب ألا تُخالفها

| ✅ افعل | ❌ لا تفعل |
|---|---|
| شغّل `dotnet build` قبل أي رفع | لا ترفع مجلد `bin` أو `obj` |
| ضع سلسلة الاتصال في `appsettings.json` على جهازك فقط | لا تضع كلمة مرور قاعدة البيانات في git |
| عدّل الكود عبر commit واضح | لا تعدّل ملفات `design-source/` |
| أرسل لي أي خطأ قبل التعديل | لا تحذف `login1/` حتى تقرر أنت |

---

# ما لم أستطع التحقق منه

بيئة عملي Linux بلا .NET، لذلك:

- **لم أُجرِ `dotnet build` ولا مرة.** الكود مكتوب بمراجعة يدوية دقيقة، لكن أول بناء حقيقي سيكون عندك.
- قد تختلف أسماء خصائص `ReaLTaiizor` بين الإصدارات (`TextButton`, `RoundingInt`, `PasswordChar`).
  **إن ظهر خطأ من هذا النوع، أرسله وسأصلحه في دقائق.**
- الشكل النهائي للشاشات لا يظهر إلا على Windows — أرسل لقطة بعد التشغيل.

---

# الحزم المرفقة

| الملف | الاستخدام |
|---|---|
| `SchoolSystem_git_repo.zip` | **فك الضغط والعمل + الرفع** (يحتوي كل شيء) |
| `SchoolSystem_commits.bundle` | نسخة git أخف — نفس المحتوى بالبصمة `d4798a4` |

كلتاهما من **نفس الـ commit** — لا فرق بينهما في المحتوى.
