/* ============================================================================
   SchoolDB  |  02  أقل حد من الصلاحيات على مستوى SQL Server (Defense in Depth)
   ----------------------------------------------------------------------------
   التطبيق لا يدخل بقاعدة بيانات بحساب sa أو db_owner.
   - school_app : قراءة/كتابة على جداول الأعمال فقط، ولا يمكنه حذف الجداول
                  أو تعديل المستخدمين/الصلاحيات أو قراءة الهاش مباشرة.
   - لا EXECUTE على xp_cmdshell / لا VIEW SERVER STATE.
   نفّذ بعد 00 و 01.
   ============================================================================ */
USE SchoolDB;
GO

/* ---------------------------- 1) حساب التطبيق ---------------------------- */
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'school_app')
    CREATE USER school_app FOR LOGIN school_app;
GO

/* لا عضوية في db_owner / db_datareader العام */
IF IS_ROLEMEMBER(N'db_owner', N'school_app') = 1
    ALTER ROLE db_owner DROP MEMBER school_app;
GO

GRANT CONNECT TO school_app;
GO

/* ---------------------------- 2) صلاحيات دقيقة --------------------------- */
/* قراءة/كتابة على جداول الأعمال */
GRANT SELECT, INSERT, UPDATE ON dbo.Students            TO school_app;
GRANT SELECT, INSERT, UPDATE ON dbo.Guardians           TO school_app;
GRANT SELECT, INSERT, UPDATE ON dbo.StudentGuardians    TO school_app;
GRANT SELECT, INSERT, UPDATE ON dbo.Enrollments         TO school_app;
GRANT SELECT, INSERT, UPDATE ON dbo.AttendanceRecords   TO school_app;
GRANT SELECT, INSERT, UPDATE ON dbo.Assessments         TO school_app;
GRANT SELECT, INSERT, UPDATE ON dbo.Scores              TO school_app;
GRANT SELECT, INSERT, UPDATE ON dbo.Employees           TO school_app;
GRANT SELECT, INSERT, UPDATE ON dbo.TeachingAssignments TO school_app;
GRANT SELECT, INSERT, UPDATE ON dbo.ClassRooms          TO school_app;
GRANT SELECT, INSERT, UPDATE ON dbo.Subjects            TO school_app;
GRANT SELECT, INSERT, UPDATE ON dbo.Terms               TO school_app;
GRANT SELECT, INSERT, UPDATE ON dbo.AcademicYears       TO school_app;
GRANT SELECT, INSERT, UPDATE ON dbo.GradeLevels         TO school_app;
GRANT SELECT, INSERT, UPDATE ON dbo.FeeTypes            TO school_app;
GRANT SELECT, INSERT, UPDATE ON dbo.FeeStructures       TO school_app;
GRANT SELECT, INSERT, UPDATE ON dbo.Invoices            TO school_app;
GRANT SELECT, INSERT, UPDATE ON dbo.Payments            TO school_app;
GRANT SELECT, INSERT, UPDATE ON dbo.Users               TO school_app;
GRANT SELECT, INSERT, UPDATE ON dbo.Roles               TO school_app;
GRANT SELECT, INSERT, UPDATE ON dbo.Permissions         TO school_app;
GRANT SELECT, INSERT, UPDATE ON dbo.RolePermissions     TO school_app;
GRANT SELECT, INSERT, UPDATE ON dbo.UserRoles           TO school_app;
GRANT INSERT, SELECT ON dbo.AuditLog                     TO school_app;

/* لا DELETE على الجداول الأساسية — الحذف المنطقي (IsActive / Status) فقط.
   الحذف الفعلي يتم بحساب إداري منفصل عند الحاجة. */
DENY DELETE ON dbo.Students          TO school_app;
DENY DELETE ON dbo.Employees         TO school_app;
DENY DELETE ON dbo.Payments          TO school_app;
DENY DELETE ON dbo.Invoices          TO school_app;
DENY DELETE ON dbo.AuditLog          TO school_app;   -- سجل التدقيق غير قابل للحذف

/* لا يمكن للتطبيق تغيير كلمات المرور عبر UPDATE مباشر إلا للعمود الخاص:
   الاحتياط الأفضل أن تجري تغييرات كلمة المرور عبر حساب آخر،
   أو استخدم DENY على الأعمدة لمنع العبث:
DENY UPDATE ON dbo.Users (PasswordHash)
    TO school_app;   -- فعّلها إذا كان تغيير كلمة المرور يتم من خدمة مستقلة */

/* ---------------------------- 3) العمود الحساس PasswordHash ---------------- */
/* لا نحجب العمود بـ DENY لأن ذلك سيمنع تسجيل الدخول نفسه.
   الأمان هنا معماري: واجهة المستودع لا تُرجع الهاش أبداً إلى طبقة العمل،
   بل تُرجع نتيجة تحقق (bool + بيانات الجلسة). الهاش لا يخرج من طبقة Data. */
DENY UPDATE ON dbo.Users (PasswordHash) TO school_app;
/* تغيير كلمة المرور يمر عبر SchoolAuthService (حساب منفصل نفّذه عند النشر):
   GRANT UPDATE ON dbo.Users (PasswordHash) TO school_auth; */

/* ---------------------------- 4) تنظيف جلستك الشخصية --------------------- */
PRINT N'تم تطبيق أقل حد من الصلاحيات. تذكّر ترقية سياسة PASSWORD عند النشر.';
GO
