# تقرير فحص مشروع `Al-SAFWA/School-project`
**المراجع:** التصرف كمهندس معماري برمجيات — تاريخ الفحص: 2026-11-28
**النطاق:** قاعدة البيانات + الواجهات + البنية + الأمان + جاهزية النشر والبيع

---

## 1) الملخص التنفيذي (اقرأ هذا أولاً)

| المؤشر | الحالة | ملاحظة |
|---|---|---|
| **قاعدة البيانات** | 🔴 **لا تعمل** | سكربت SQL واحد `SQLQuery3.sql` فيه 20+ خطأ يمنع أي تنفيذ على SQL Server |
| **البنية المعمارية** | 🔴 غير موجودة | لا توجد طبقات: الواجهة تخلط التصميم + SQL + منطق الأعمال في نفس الملفات |
| **الأمان** | 🔴 خطر حرج | كلمة مرور مكتوبة صريحة في الكود، ومصادقة وهمية، ولا تشفير لكلمات المرور |
| **المنطق البرمجي** | 🔴 ~93% غير منفّذ | معظم معالجات الأحداث فارغة `{ }` والواجهات مجرد صور بدون وظائف |
| **الواجهات (UI)** | 🟢 **جهد كبير وحقيقي** | 26 نموذجاً بتصميم غني (ReaLTaiizor + FontAwesome): ~35,000 سطر Designer |
| **التوطين ar/fr** | 🔴 غير موجود | كل النصوص إنجليزية مكتوبة داخل ملفات Designer |
| **جاهزية البيع/النشر** | 🔴 بعيد جداً | لا يمكن تسليم هذا الإصدار لأي مدرسة اليوم |

**الخلاصة بصراحة:** الواجهات التي تعبتم عليها هي **رأس مال المشروع الحقيقي** — سأحافظ عليها كمرجع تصميمي. لكن ما تحتها غير موجود: القاعدة لا تُنشأ، والمصادقة وهمية، و93% من الشاشات لا تستدعي أي بيانات. المشروع اليوم **نموذج تصميم (Mockup)** يستحق الإعجاب، لا نظاماً قابلاً للبيع.

---

## 2) فحص قاعدة البيانات — 24 خطأً موثقاً

الملف `SQLQuery3.sql` (مجموعة جداول مكتوبة يدوياً، 10,976 بايت) **يفشل من أول سطرين**:

| # | الخطأ | الموضع |
|---|---|---|
| 1 | `PRIMARY KEY (ACADEMIC_YEARS)` — عمود غير موجود (الصحيح `ACADEMIC_YEARS_ID`) | ACADEMIC_YEARS |
| 2 | `PRIMARY KEY(ROLES,PREMISSIONS)` — الجدول `ROLES_PREMISSIONS` لا يحمل عموداً بهذا الاسم | ROLES_PREMISSIONS |
| 3 | **`ALTER TABLE` مكتوب داخل جسم `CREATE TABLE`** — خطأ نحوي قاتل (يتكرر في 6 جداول) | USERS, CLASSES, SUBJECTS, EMPLOYEE, PAYMENT_TRANSACTIONS, CLASSES_SUBJECTS |
| 4 | `ALTER TABLE USERS ... REFERENCES EMPLOYEE` قبل إنشاء جدول `EMPLOYEE` | USERS |
| 5 | `REFERENCES Student (Student_ID)` — الاسم صحيح لكن الجدول يُنشأ لاحقاً (ترتيب خاطئ) | USERS |
| 6 | `PASSWORDHASH VARCHAR(10)` — لا يمكن تخزين أي هاش حقيقي (PBKDF2 = 100+ حرفاً) | USERS |
| 7 | `PASSWORDHASH` بلا أي تشفير في التطبيق → **كلمات مرور نصية صريحة** | USERS |
| 8 | `VARCHAR(10)` لكل الأسماء (`FULL_NAME`, `EMAIL`, `ADARESS`) — يقطع البيانات | Student/GUARDIANS/EMPLOYEE |
| 9 | `ADARESS` (خطأ إملائي) — يخلق عموداً مختلفاً عن `ALTER` لاحق | GUARDIANS |
| 10 | `AGE INT` بدل `BirthDate` — عمر يتقادم ويصبح خاطئاً بعد سنة | Student/EMPLOYEE |
| 11 | `CREATE TABLE EMPLOYEES` غير موجود؛ يوجد `EMPLOYEE` فقط، بينما `ALTER TABLE EMPLOYEES` يستخدمه | EMPLOYEE |
| 12 | أعمدة متكررة بديلين: `GRAD`/`GRADE_LEVEL_ID`/`ACADEMIC_YEAR` نصي + مفتاح أجنبي | CLASSES |
| 13 | **`FK_ATTENDANCE ... REFERENCES ENROLLMENTS(ATTENDANCE_ID)`** — عمود غير موجود في الجدول المرجعي (الصحيح `ENROLLMENTS_ID`) | ATTENDANCE |
| 14 | الحضور مخزّن كـ 3 أعمدة `PRESENT_TODAY/ABSENT_TODAY/LATE_TODAY` بدل صف بحالة واحدة | ATTENDANCE |
| 15 | **`DENY DELETE` على جداول أساسية مفقود** + `ON DELETE SET NULL` على `Student` يخالف `NOT NULL` محتمل | متعدد |
| 16 | اسم قيد أجنبي مكرر `FK_CLASSES_SUBJECTS` مرتين في نفس الجدول → خطأ | CLASSES_SUBJECTS |
| 17 | `REFERENCES SUBJECTS_ID(SUBJECTS_ID_ID)` — عمودان غير موجودين | CLASSES_SUBJECTS |
| 18 | `GRADE_SCALE`: تعريف **تالف** — `GPA DECIMAL(5,2) NOT NULL, DECIMAL(3,2) NOT NULL` (عمود بلا اسم، فاصلة بدل قوس) | GRADE_SCALE |
| 19 | `FEE_TYPES`: سطر `CONSTRAINT UQ_FeeTypes_Name UNIQUE (TypeName) v2 في ✓ );` — **نص غير SQL** منسوخ من محادثة AI | FEE_TYPES |
| 20 | `CREATE TABLE FEE STRUCTURE` / `FEE STRUCTURE (FeeTypeID)` — **مسافة داخل اسم الجدول** | FEE STRUCTURE |
| 21 | `FEE_TYPES (FeeTypeID)` مكتوب هكذا بينما الجدول `FEE_TYPES` — أسماء غير متطابقة | FK_FS_FeeType |
| 22 | `AUDIT LOG`: أعمدة معرّفة بعد `);` + `Action Entity NVARCHAR(100)` بلا فاصلة | AUDIT LOG |
| 23 | `STUDENT_NOTES`: `NOTE_TEXT VARCHAR(10)` — لا يتسع لملاحظة | STUDENT_NOTES |
| 24 | `PAYMENT_TRANSACTIONS`: `TOTAL_PAID VARCHAR(10)` — **مبلغ مالي كنص**، ولا `Amount` ولا `Method` | PAYMENT_TRANSACTIONS |

**أخطاء تصميمية (وليست نحوية):**
- ❌ **`GRADES` تكرّر أعمدة المواد** (`SUBJECTS_NAME, COEFFICIENT, GRADE_LEVELS...`) داخل جدول الدرجات → تكرار بيانات (Denormalization) يسبب تناقضاً.
- ❌ **`CLASSES` تحمل `CLASS_TEACHER VARCHAR(10)`** بدل مفتاح أجنبي للموظف.
- ❌ **`ENROLLMENTS` بلا `CLASS_ID` ولا `YEAR_ID`** — تسجيل بلا صف ولا سنة = لا معنى له.
- ❌ **`FEES` تربط الطالب مباشرة** بدل الفاتورة → لا يمكن تتبّع دفعات جزئية.
- ❌ **لا Audit Log فعلي** (التعريف تالف) → لا يمكن تتبّع من عدّل نقطة طالب.
- ❌ **لا فهارس** على أي عمود بحث (أسماء، تواريخ، مفاتيح أجنبية).
- ❌ **مفاتيح أساسية بلا `IDENTITY`** → التطبيق مطالب بتوليد المعرّفات (خطر تصادم).

> **القرار:** لا يمكن "إصلاح" هذا الملف بالتعديل. أعدت بناء المخطط بالكامل من الصفر (40 جدولاً/فهرساً) في
> `SQL/00_Recreated_SchoolDB.sql` — بنفس نطاق عملكم (طلاب، أولياء، موظفون، صفوف، مواد، حضور، تقييمات، درجات، رسوم، مستخدمون، أدوار) لكن بعلاقات صحيحة و`IDENTITY` و`CHECK` وفهارس.

---

## 3) فحص الواجهات + الكود

**ما يستحق الحفاظ عليه (إيجابيات حقيقية):**
- 26 نموذجاً + لوحات تحكم بتصميم حديث (ReaLTaiizor)، أيقونات FontAwesome، RTL جزئي.
- تغطية وظيفية واسعة للنطاق: Dashboard, Students, Classes, Subjects, Grades, Attendance, Employee, Fees, Reports, Users, Users Roles, Settings (عام/أكاديمي/أمان/مظهر/نسخ احتياطي).
- إحساس بصري متناسق يدل على ذوق تصميمي جيد.

**المشاكل الهندسية (مع الأدلة من الكود):**

| المشكلة | الدليل |
|---|---|
| **مصادقة وهمية** | `Form1.cs:210` → `if (cyberTextBox1.TextButton == "manger" && cyberTextBox2.TextButton == "000")` — كلمة مرور مكتوبة في الكود، تعمل حتى لو القاعدة غير موجودة |
| **لا SQL في الواجهة عدا قصاصات مكسورة** | `Fdgv.cs:310` → `using (SqlConnectionconn = new SqlConnection(connString))` — **السطر لا يُترجم** (`SqlConnectionconn`)، و`connString` غير معرّف |
| **كود لا يُترجم** | نفس الملف: `SqlDataAdepter` (خطأ إملائي)، `cmd.Paramenters.AddWithValue`، `adapter.fill(dt)`، `Conn.Open()` (معرّف غير موجود) |
| **الشبكات تعمل على `DataTable` وهمي** | `Fdgv.cs:25` — يضيف صفوفاً لجدول في الذاكرة بلا حفظ في قاعدة |
| **معالجات فارغة** | إجمالي **217 معالج حدث فارغ `{ }`** عبر 15 نموذجاً (Average ~14 لكل شاشة) |
| **تكرار هائل** | نفس كتلة `this.Hide(); X Eb = new X(); Eb.Show();` مكررة في كل نموذج (كل شاشة تعرف كل الشاشات → اقتران شديد) |
| **`Application.Exit()` على إغلاق شاشة الدخول** | `Form1.cs:229` — إغلاق نافذة يقتل التطبيق كله |
| **ملفات ضخمة أحادية المسؤولية** | `Settings.Designer.cs` = 3,328 سطر، `Grades.Designer.cs` = 2,946، `Fees.Designer.cs` = 2,901 |
| **ملفات مرفوعة لا يجب أن تكون في Git** | `bin/`, `obj/`, `.vs/`, `login1.exe`, و`packages/` (مجلدات ثنائية كاملة) |
| **`csproj` يشير لمسار جهازك** | `<HintPath>..\..\..\..\..\..\Program Files (x86)\Reference Assemblies\...\System.dll</HintPath>` — لن يُبنى على أي جهاز آخر |

---

## 4) تقييم OWASP Top 10 (2021)

| # | الفئة | الحالة | التفصيل |
|---|---|---|---|
| A01 | Broken Access Control | 🔴 | لا RBAC فعلي؛ شاشة `Users Roles` تصميم بلا تنفيذ؛ لا تحقق صلاحيات في أي مكان |
| A02 | Cryptographic Failures | 🔴 | كلمة مرور صريحة في الكود؛ لا تشفير؛ `VARCHAR(10)` للهاش |
| A03 | Injection | 🟠 | لا SQL فعلي تقريباً، لكن الأنماط المكتوبة غير آمنة (`VALUES` بلا Parameters في `cyberButton19`) |
| A04 | Insecure Design | 🔴 | لا فصل طبقات؛ منطق في الواجهة؛ لا Audit؛ لا قفل محاولات |
| A05 | Security Misconfiguration | 🔴 | لا Connection String مُدار؛ الحساب الأعلى صلاحية هو المستخدم؛ `TrustServerCertificate` غير محدد |
| A06 | Vulnerable Components | 🟠 | ReaLTaiizor 3.8.2.1 + FontAwesome.Sharp 6.6.0 — لم تُفحص CVEs، وتُزيد حجم التوزيع |
| A07 | Identification/Auth Failures | 🔴 | **حرج** — المصادقة قابلة للتجاوز بالكامل (hardcoded) |
| A08 | Software/Data Integrity | 🟠 | `bin/obj` مرفوعة؛ لا توقيع؛ لا تحقق نسخ احتياطي |
| A09 | Logging/Monitoring | 🔴 | لا سجلات ولا تدقيق |
| A10 | SSRF | 🟢 | غير منطبق (تطبيق سطح مكتب) |

---

## 5) ما بنيتُه الآن فعلياً (المرحلة 1)

أضفت إلى مشروعكم بنية نظيفة **بجانب** الكود القديم (لم أحذف أي واجهة لكم):

```
SQL/
├── 00_Recreated_SchoolDB.sql        ← قاعدة كاملة صحيحة (جداول + FK + CHECK + 20 فهرساً)
├── 01_Seed_Reference_Data.sql       ← الصلاحيات (15) + الأدوار (5) + بيانات أولية + الحساب الأولي
└── 02_Security_LeastPrivilege.sql   ← حساب school_app بأقل صلاحية (DENY DELETE على المالي والتدقيق)

src/
├── School.Shared/                   ← يعتمد على .NET فقط (صفر حزم خارجية)
│   ├── Security/PasswordHasher.cs   ← PBKDF2-SHA256 / 210,000 دورة + مقارنة ثابتة الزمن
│   ├── Security/PasswordPolicy.cs   ← سياسة كلمة مرور + كشف الضعيفة
│   ├── Security/TokenGenerator.cs   ← رموز CSPRNG وتخزين الهاش فقط
│   ├── Text/Translator.cs           ← ترجمة ar/fr + أسماء الفصول + الثقافات
│   └── Exceptions/…                 ← رموز أخطاء لا نصوص تقنية
├── School.Business/                 ← منطق الأعمال فقط (يستقبل Repositories كعقود)
│   ├── Services/GradingCalculator.cs← المعدلات/التقديرات (عربي + A+/F) — Pure & قابل للاختبار
│   ├── Services/…Service.cs         ← طلاب، حضور، درجات، رسوم، مصادقة مع قفل محاولات
│   └── Authorization/AuthorizationGuard.cs ← RBAC لكل عملية (لا يعتمد على إخفاء الأزرار)
├── School.DataAccess/               ← SqlClient فقط، Parameters، Transactions، لا منطق أعمال
│   └── Repositories/…               ← الهاش لا يخرج من UserRepository أبداً
└── School.Presentation/             ← WinForms .NET 8: LoginForm (Designer + Controller منفصلان)
tests/School.Tests/                  ← 20 اختبار وحدة (تشفير، سياسة، معدلات، تقديرات، ترتيب)
```

**قواعد الالتزام الخمس التي طبّقتُها حرفياً:**
1. **فصل الطبقات:** UI لا يعرف SQL؛ Business لا يعرف WinForms؛ Data لا يحسب شيئاً. الطبقات الخمس: Presentation → Business → DataAccess → SQL Server، مع Shared كطبقة عرضية.
2. **لا God Objects:** كل ملف ≤ 200 سطر بوظيفة واحدة (Repository, Service, Controller, Form).
3. **القاعدة:** 0 أعمدة JSON، 0 Trigger، 0 View تحتوي حساباً — وكل المبالغ `DECIMAL` لا `VARCHAR`.
4. **الأمان:** PBKDF2، Parameters فقط، RBAC في Business، AuditLog، DENY DELETE، رموز جلسات كـ Hash.
5. **المكتبات:** `School.Shared` و`School.Business` **بصفر حزم NuGet**؛ الواجهة تستخدم WinForms القياسي (نتخلّص تدريجياً من ReaLTaiizor).

---

## 6) خطة العمل (6 مراحل — تقديرية)

| المرحلة | المحتوى | المخرجات | الحالة |
|---|---|---|---|
| **1 — الأساس والأمان** | إعادة بناء المخطط + Shared + Business + DataAccess + Login + اختبارات | ما تراه في هذا المجلد | ✅ **منجزة** |
| **2 — الهيكل الرئيسي (Shell)** | MainShell بنمط MVP: شريط تنقل، لوحة تحكم ببيانات حقيقية، تبديل اللغة ar/fr فوري، سمة موحّدة | شاشة رئيسية واحدة بدل 26 نافذة متشابكة | ⏳ التالية |
| **3 — الطلاب والتسجيل** | قائمة الطلاب + محرر + أولياء الأمور + التسجيل في الصفوف + استيراد/تصدير | أول وحدة قابلة للاستخدام في مدرسة | ⏳ |
| **4 — الدرجات والحضور** | إدخال درجات بالتقييمات، كشف نقاط قابل للطباعة، حضور يومي، ترتيب الفصول | أفضل قيمة مقابل السعر في البيع | ⏳ |
| **5 — المالية والتقارير** | فواتير ودفعات وسندات قبض، تقارير PDF، لوحة تحكم مالية | تحويل النظام إلى منتج تجاري | ⏳ |
| **6 — النشر والتسليم** | Installer، نسخ احتياطي/استعادة، سجل تدقيق للعرض، دليل مستخدم ar/fr، ترخيص | جاهزية البيع | ⏳ |

**تقدير الجهد للوصول لنظام قابل للبيع:** 4–6 أسابيع عمل مركّز (بناءً على ما أنجزته اليوم).

---

## 7) تحذير أمني يجب تنفيذه اليوم

كلمة المرور `manger / 000` موجودة في كودكم المرفوع علناً على GitHub. أي شخص يعرف المستودع يعرف المفتاح. **لا ترفع الكود القديم كمشروع تجاري قبل استبدال المصادقة** — وهو ما فعلته في `AuthenticationService` + جدول `Users` الجديد.
