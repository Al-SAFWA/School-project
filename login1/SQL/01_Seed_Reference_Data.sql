/* ============================================================================
   SchoolDB  |  01  البيانات المرجعية والصلاحيات والحساب الأولي
   نفّذ بعد 00_Recreated_SchoolDB.sql
   ============================================================================ */
USE SchoolDB;
GO

SET NOCOUNT ON;
GO

/* ------------------------------ السنة والفصول ------------------------------ */
INSERT INTO AcademicYears (Name, StartDate, EndDate) VALUES
 (N'2025-2026', '2025-09-01', '2026-06-30'),
 (N'2026-2027', '2026-09-01', '2027-06-30');

INSERT INTO Terms (AcademicYearId, Name, SequenceNo) VALUES
 (1, N'الفصل الأول',  1),
 (1, N'الفصل الثاني', 2),
 (1, N'الفصل الثالث', 3),
 (2, N'الفصل الأول',  1),
 (2, N'الفصل الثاني', 2),
 (2, N'الفصل الثالث', 3);
GO

/* ------------------------------ المراحل والصفوف --------------------------- */
INSERT INTO GradeLevels (Name, Stage, OrderNo) VALUES
 (N'السنة الأولى ابتدائي', N'ابتدائي', 1),
 (N'السنة الثانية ابتدائي', N'ابتدائي', 2),
 (N'السنة الأولى إعدادي',  N'إعدادي',  7),
 (N'السنة الثانية إعدادي', N'إعدادي',  8),
 (N'السنة الأولى ثانوي',   N'ثانوي',  10),
 (N'السنة الثانية ثانوي',  N'ثانوي',  11);

INSERT INTO ClassRooms (GradeLevelId, AcademicYearId, Name, Capacity, RoomLabel) VALUES
 (1, 1, N'أ', 30, N'قاعة 1-أ'),
 (1, 1, N'ب', 30, N'قاعة 1-ب'),
 (3, 1, N'أ', 35, N'قاعة 7-أ'),
 (5, 1, N'أ', 30, N'قاعة 10-أ');
GO

/* ------------------------------ المواد ----------------------------------- */
INSERT INTO Subjects (Name, Code, Coefficient, SubjectType) VALUES
 (N'الرياضيات',        N'MATH', 4, N'Core'),
 (N'اللغة العربية',     N'ARAB', 3, N'Core'),
 (N'اللغة الفرنسية',    N'FRAN', 3, N'Core'),
 (N'اللغة الإنجليزية',  N'ENGL', 2, N'Core'),
 (N'العلوم الطبيعية',   N'SCIE', 2, N'Core'),
 (N'التاريخ والجغرافيا', N'HIST', 1, N'Core'),
 (N'التربية الإسلامية', N'ISLM', 1, N'Core'),
 (N'التربية البدنية',   N'SPRT', 1, N'Activity');
GO

/* ------------------------------ الصلاحيات (RBAC) -------------------------- */
INSERT INTO Permissions (Code, Description) VALUES
 (N'Students.Read',      N'عرض الطلاب'),
 (N'Students.Write',     N'إضافة/تعديل الطلاب'),
 (N'Students.Delete',    N'حذف الطلاب'),
 (N'Enrollments.Write',  N'التسجيل في الصفوف'),
 (N'Grades.Read',        N'عرض الدرجات'),
 (N'Grades.Write',       N'إدخال وتعديل الدرجات'),
 (N'Attendance.Read',    N'عرض الحضور'),
 (N'Attendance.Write',   N'تسجيل الحضور'),
 (N'Fees.Read',          N'عرض الرسوم والفواتير'),
 (N'Fees.Write',         N'تحصيل المدفوعات'),
 (N'Employees.Read',     N'عرض الموظفين'),
 (N'Employees.Write',    N'إدارة الموظفين'),
 (N'Settings.Write',     N'إعدادات النظام'),
 (N'Users.Manage',       N'إدارة المستخدمين والأدوار'),
 (N'Audit.Read',         N'عرض سجل التدقيق');

INSERT INTO Roles (Name, Description) VALUES
 (N'Admin',      N'مدير النظام — كل الصلاحيات'),
 (N'Director',   N'مدير المدرسة — كل شيء ما عدا إدارة المستخدمين'),
 (N'Teacher',    N'أستاذ — درجات وحضور فصوله'),
 (N'Accountant', N'محاسب — الرسوم والمدفوعات'),
 (N'Parent',     N'ولي أمر — عرض نتائج وحضور ابنه فقط');

/* Admin: كل الصلاحيات */
INSERT INTO RolePermissions (RoleId, PermissionId)
SELECT 1, PermissionId FROM Permissions;

/* Director: كل شيء ما عدا إدارة المستخدمين */
INSERT INTO RolePermissions (RoleId, PermissionId)
SELECT 2, PermissionId FROM Permissions WHERE Code <> N'Users.Manage';

/* Teacher */
INSERT INTO RolePermissions (RoleId, PermissionId)
SELECT 3, PermissionId FROM Permissions
WHERE Code IN (N'Students.Read', N'Grades.Read', N'Grades.Write',
               N'Attendance.Read', N'Attendance.Write');

/* Accountant */
INSERT INTO RolePermissions (RoleId, PermissionId)
SELECT 4, PermissionId FROM Permissions
WHERE Code IN (N'Students.Read', N'Fees.Read', N'Fees.Write');

/* Parent */
INSERT INTO RolePermissions (RoleId, PermissionId)
SELECT 5, PermissionId FROM Permissions
WHERE Code IN (N'Grades.Read', N'Attendance.Read', N'Fees.Read');
GO

/* ------------------------------ الموظفون والتكليفات ----------------------- */
INSERT INTO Employees (FullName, Phone, Email, Gender, JobTitle) VALUES
 (N'محمد عبد الله',        N'22222222', N'mohamed@school.mr', N'ذكر',  N'أستاذ رياضيات'),
 (N'فاطمة بنت أحمد',       N'33333333', N'fatima@school.mr',  N'أنثى', N'أستاذة لغة عربية'),
 (N'سيدي محمد ولد سالم',   N'44444444', N'sidi@school.mr',    N'ذكر',  N'محاسب'),
 (N'مريم بنت الحسن',       N'55555555', N'mariem@school.mr',  N'أنثى', N'أستاذة فرنسية');

INSERT INTO TeachingAssignments (ClassRoomId, SubjectId, EmployeeId) VALUES
 (1, 1, 1), (1, 2, 2), (1, 3, 4),
 (2, 1, 1), (2, 2, 2),
 (3, 1, 1), (3, 5, 2),
 (4, 1, 1), (4, 3, 4);
GO

/* ------------------------------ الحساب الافتراضي -------------------------- */
/* المستخدم: Admin  |  كلمة المرور: ChangeMe!2026
   (Hash بنظام PBKDF2-SHA256 / 210,000 دورة — يفرض النظام تغييرها عند أول دخول) */
INSERT INTO Users (Username, PasswordHash, FullName, EmployeeId, PreferredLanguage, MustChangePassword)
VALUES (N'Admin',
        N'PBKDF2$210000$nypxDFTjGL1EB2qVMcgOcg==$TCUY38jLF2IqNIrpDn6ZaMQjz9eACj0J+35G5FZEK70=',
        N'مدير النظام', 1, N'ar', 1);

INSERT INTO UserRoles (UserId, RoleId) VALUES (1, 1);
GO

/* ------------------------------ بيانات تجريبية للطلاب --------------------- */
INSERT INTO Guardians (FullName, Phone, Address, Relation) VALUES
 (N'محمد ولد أحمد',  N'22220001', N'تفرغ زينة، نواكشوط', N'أب'),
 (N'سيدي ولد سالم',  N'22220002', N'لكصر، نواكشوط',      N'أب'),
 (N'بلال ولد عمر',   N'22220003', N'دار النعيم، نواكشوط', N'أب'),
 (N'موسى ولد عمر',   N'22220004', N'عرفات، نواكشوط',     N'أب'),
 (N'الحسن ولد سيدي', N'22220005', N'الميناء، نواكشوط',   N'أب');

INSERT INTO Students (StudentNo, FullName, BirthDate, Gender, Phone, Address) VALUES
 (N'ST2026001', N'أحمد ولد محمد',        '2018-03-14', N'ذكر',  N'22221001', N'تفرغ زينة، نواكشوط'),
 (N'ST2026002', N'مريم بنت سيدي',        '2018-07-02', N'أنثى', N'22221002', N'لكصر، نواكشوط'),
 (N'ST2026003', N'يوسف ولد بلال',        '2018-11-21', N'ذكر',  N'22221003', N'دار النعيم، نواكشوط'),
 (N'ST2026004', N'خديجة بنت أحمد',       '2018-01-09', N'أنثى', N'22221004', N'عرفات، نواكشوط'),
 (N'ST2026005', N'عبد الرحمن ولد لمر',   '2018-05-30', N'ذكر',  N'22221005', N'الميناء، نواكشوط'),
 (N'ST2026006', N'زينب بنت محمد',        '2018-09-17', N'أنثى', N'22221006', N'السبخة، نواكشوط'),
 (N'ST2026007', N'إبراهيم ولد الشيخ',    '2018-02-25', N'ذكر',  N'22221007', N'توجنين، نواكشوط'),
 (N'ST2026008', N'سلمى بنت موسى',        '2018-12-05', N'أنثى', N'22221008', N'الدار البيضاء'),
 (N'ST2026009', N'محمد الأمين ولد باب',  '2018-08-19', N'ذكر',  N'22221009', N'تفرغ زينة، نواكشوط'),
 (N'ST2026010', N'آمنة بنت الحسن',       '2018-04-11', N'أنثى', N'22221010', N'لكصر، نواكشوط');

INSERT INTO StudentGuardians (StudentId, GuardianId, IsPrimary) VALUES
 (1,1,1),(2,2,1),(3,3,1),(4,4,1),(5,5,1),
 (6,1,0),(7,2,0),(8,4,0),(9,3,0),(10,5,0);

INSERT INTO Enrollments (StudentId, ClassRoomId, AcademicYearId) VALUES
 (1,1,1),(2,1,1),(3,1,1),(4,2,1),(5,2,1),
 (6,2,1),(7,3,1),(8,3,1),(9,4,1),(10,4,1);
GO

PRINT N'قاعدة SchoolDB جاهزة: البيانات المرجعية + الصلاحيات + الحساب الافتراضي.';
PRINT N'الدخول: Admin / ChangeMe!2026  (سيُطلب تغييرها)';
GO
