/* ============================================================================
   SchoolDB  |  00  إنشاء قاعدة البيانات   (SQL Server 2016+)
   ----------------------------------------------------------------------------
   قواعد المشروع:
   - لا منطق عمل داخل القاعدة (لا Triggers / لا Views تحتوي حسابات أعمال).
   - كل الحسابات (المعدل، التقدير، الرسوم) تحدث في طبقة Business.
   - المفاتيح الأساسية INT IDENTITY + INDEX على كل مفتاح أجنبي (FK).
   - لا JSON في الجداول العلائقية.
   التنفيذ في SSMS: افتح الملف ثم F5
   ============================================================================ */
USE master;
GO

IF DB_ID(N'SchoolDB') IS NOT NULL
BEGIN
    ALTER DATABASE SchoolDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE SchoolDB;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.sql_logins WHERE name = N'school_app')
    CREATE LOGIN school_app WITH PASSWORD = N'App#Str0ng!Pass2026', CHECK_POLICY = ON;
GO

CREATE DATABASE SchoolDB;
GO

ALTER DATABASE SchoolDB SET RECOVERY SIMPLE;
GO
USE SchoolDB;
GO

/* ------------------------------ الأنواع المشتركة --------------------------- */
-- لا نستخدم ENUM، بل جداول مرجعية + CHECK بسيط على القيم الثابتة جداً.
GO

/* ============================== 1) التنظيم الأكاديمي ====================== */
CREATE TABLE AcademicYears (
    AcademicYearId INT IDENTITY(1,1) NOT NULL,
    Name           NVARCHAR(20)  NOT NULL,          -- 2025-2026
    StartDate      DATE          NOT NULL,
    EndDate        DATE          NOT NULL,
    CONSTRAINT PK_AcademicYears PRIMARY KEY (AcademicYearId),
    CONSTRAINT UQ_AcademicYears_Name UNIQUE (Name),
    CONSTRAINT CK_AcademicYears_Range CHECK (EndDate > StartDate)
);
GO

CREATE TABLE Terms (
    TermId         INT IDENTITY(1,1) NOT NULL,
    AcademicYearId INT NOT NULL,
    Name           NVARCHAR(40) NOT NULL,           -- الفصل الأول
    SequenceNo     TINYINT      NOT NULL,           -- 1..3
    CONSTRAINT PK_Terms PRIMARY KEY (TermId),
    CONSTRAINT FK_Terms_AcademicYears FOREIGN KEY (AcademicYearId)
        REFERENCES AcademicYears (AcademicYearId),
    CONSTRAINT UQ_Terms_Year_Seq UNIQUE (AcademicYearId, SequenceNo),
    CONSTRAINT CK_Terms_Sequence CHECK (SequenceNo BETWEEN 1 AND 4)
);
CREATE INDEX IX_Terms_AcademicYearId ON Terms (AcademicYearId);
GO

CREATE TABLE GradeLevels (
    GradeLevelId INT IDENTITY(1,1) NOT NULL,
    Name         NVARCHAR(60) NOT NULL,             -- السنة الأولى إعدادي
    Stage        NVARCHAR(30) NOT NULL,             -- ابتدائي / إعدادي / ثانوي
    OrderNo      SMALLINT     NOT NULL,
    CONSTRAINT PK_GradeLevels PRIMARY KEY (GradeLevelId),
    CONSTRAINT UQ_GradeLevels_Name UNIQUE (Name),
    CONSTRAINT CK_GradeLevels_Stage CHECK (Stage IN (N'ابتدائي', N'إعدادي', N'ثانوي'))
);
GO

CREATE TABLE ClassRooms (
    ClassRoomId  INT IDENTITY(1,1) NOT NULL,
    GradeLevelId INT NOT NULL,
    AcademicYearId INT NOT NULL,
    Name         NVARCHAR(30) NOT NULL,             -- أ
    Capacity     SMALLINT     NOT NULL CONSTRAINT DF_ClassRooms_Capacity DEFAULT (30),
    RoomLabel    NVARCHAR(30) NULL,
    CONSTRAINT PK_ClassRooms PRIMARY KEY (ClassRoomId),
    CONSTRAINT FK_ClassRooms_GradeLevels FOREIGN KEY (GradeLevelId)
        REFERENCES GradeLevels (GradeLevelId),
    CONSTRAINT FK_ClassRooms_AcademicYears FOREIGN KEY (AcademicYearId)
        REFERENCES AcademicYears (AcademicYearId),
    CONSTRAINT UQ_ClassRooms_Year_Grade_Name UNIQUE (AcademicYearId, GradeLevelId, Name),
    CONSTRAINT CK_ClassRooms_Capacity CHECK (Capacity BETWEEN 1 AND 200)
);
CREATE INDEX IX_ClassRooms_GradeLevelId ON ClassRooms (GradeLevelId);
CREATE INDEX IX_ClassRooms_AcademicYearId ON ClassRooms (AcademicYearId);
GO

CREATE TABLE Subjects (
    SubjectId   INT IDENTITY(1,1) NOT NULL,
    Name        NVARCHAR(80) NOT NULL,
    Code        NVARCHAR(20) NOT NULL,
    Coefficient DECIMAL(4,2) NOT NULL CONSTRAINT DF_Subjects_Coef DEFAULT (1),
    SubjectType NVARCHAR(20) NOT NULL CONSTRAINT DF_Subjects_Type DEFAULT (N'Core'),
    CONSTRAINT PK_Subjects PRIMARY KEY (SubjectId),
    CONSTRAINT UQ_Subjects_Code UNIQUE (Code),
    CONSTRAINT CK_Subjects_Type CHECK (SubjectType IN (N'Core', N'Elective', N'Activity')),
    CONSTRAINT CK_Subjects_Coef CHECK (Coefficient > 0 AND Coefficient <= 10)
);
GO

/* ============================== 2) الموارد البشرية ======================== */
CREATE TABLE Employees (
    EmployeeId   INT IDENTITY(1,1) NOT NULL,
    FullName     NVARCHAR(120) NOT NULL,
    NationalId   NVARCHAR(30)  NULL,
    Phone        NVARCHAR(25)  NULL,
    Email        NVARCHAR(120) NULL,
    BirthDate    DATE          NULL,
    Gender       NVARCHAR(10)  NOT NULL,
    JobTitle     NVARCHAR(60)  NOT NULL,
    HireDate     DATE          NOT NULL CONSTRAINT DF_Employees_HireDate DEFAULT (CAST(GETDATE() AS DATE)),
    IsActive     BIT           NOT NULL CONSTRAINT DF_Employees_Active DEFAULT (1),
    CONSTRAINT PK_Employees PRIMARY KEY (EmployeeId),
    CONSTRAINT CK_Employees_Gender CHECK (Gender IN (N'ذكر', N'أنثى')),
    CONSTRAINT UQ_Employees_NationalId UNIQUE (NationalId)
);
CREATE INDEX IX_Employees_FullName ON Employees (FullName);
GO

/* إسناد أستاذ لمادة داخل قسم (هنا تُحلّ مشكلة CLASSES_SUBJECTS المتضاربة) */
CREATE TABLE TeachingAssignments (
    TeachingAssignmentId INT IDENTITY(1,1) NOT NULL,
    ClassRoomId  INT NOT NULL,
    SubjectId    INT NOT NULL,
    EmployeeId   INT NOT NULL,
    CONSTRAINT PK_TeachingAssignments PRIMARY KEY (TeachingAssignmentId),
    CONSTRAINT FK_TeachingAssignments_ClassRooms FOREIGN KEY (ClassRoomId)
        REFERENCES ClassRooms (ClassRoomId),
    CONSTRAINT FK_TeachingAssignments_Subjects FOREIGN KEY (SubjectId)
        REFERENCES Subjects (SubjectId),
    CONSTRAINT FK_TeachingAssignments_Employees FOREIGN KEY (EmployeeId)
        REFERENCES Employees (EmployeeId),
    CONSTRAINT UQ_TeachingAssignments UNIQUE (ClassRoomId, SubjectId),
    CONSTRAINT CK_TeachingAssignments_NoEmpty CHECK (SubjectId > 0)
);
CREATE INDEX IX_TeachingAssignments_EmployeeId ON TeachingAssignments (EmployeeId);
CREATE INDEX IX_TeachingAssignments_SubjectId ON TeachingAssignments (SubjectId);
GO

/* ============================== 3) الطلاب وأولياء الأمور ================== */
CREATE TABLE Students (
    StudentId    INT IDENTITY(1,1) NOT NULL,
    StudentNo    NVARCHAR(20)  NOT NULL,            -- رقم التسجيل
    FullName     NVARCHAR(120) NOT NULL,
    NationalId   NVARCHAR(30)  NULL,
    BirthDate    DATE          NULL,
    Gender       NVARCHAR(10)  NOT NULL,
    Phone        NVARCHAR(25)  NULL,
    Email        NVARCHAR(120) NULL,
    Address      NVARCHAR(200) NULL,
    IsActive     BIT           NOT NULL CONSTRAINT DF_Students_Active DEFAULT (1),
    CONSTRAINT PK_Students PRIMARY KEY (StudentId),
    CONSTRAINT UQ_Students_StudentNo UNIQUE (StudentNo),
    CONSTRAINT UQ_Students_NationalId UNIQUE (NationalId),
    CONSTRAINT CK_Students_Gender CHECK (Gender IN (N'ذكر', N'أنثى'))
);
CREATE INDEX IX_Students_FullName ON Students (FullName);
GO

CREATE TABLE Guardians (
    GuardianId INT IDENTITY(1,1) NOT NULL,
    FullName   NVARCHAR(120) NOT NULL,
    Phone      NVARCHAR(25)  NULL,
    Email      NVARCHAR(120) NULL,
    Address    NVARCHAR(200) NULL,
    Relation   NVARCHAR(30)  NULL,                  -- أب / أم / وصي
    CONSTRAINT PK_Guardians PRIMARY KEY (GuardianId)
);
CREATE INDEX IX_Guardians_Phone ON Guardians (Phone);
GO

CREATE TABLE StudentGuardians (
    StudentId  INT NOT NULL,
    GuardianId INT NOT NULL,
    IsPrimary  BIT NOT NULL CONSTRAINT DF_StudentGuardians_Primary DEFAULT (0),
    CONSTRAINT PK_StudentGuardians PRIMARY KEY (StudentId, GuardianId),
    CONSTRAINT FK_StudentGuardians_Students FOREIGN KEY (StudentId)
        REFERENCES Students (StudentId) ON DELETE CASCADE,
    CONSTRAINT FK_StudentGuardians_Guardians FOREIGN KEY (GuardianId)
        REFERENCES Guardians (GuardianId) ON DELETE CASCADE
);
CREATE INDEX IX_StudentGuardians_GuardianId ON StudentGuardians (GuardianId);
GO

/* ============================== 4) التسجيل (Enrollment) =================== */
CREATE TABLE Enrollments (
    EnrollmentId INT IDENTITY(1,1) NOT NULL,
    StudentId    INT NOT NULL,
    ClassRoomId  INT NOT NULL,
    AcademicYearId INT NOT NULL,
    EnrolledOn   DATE NOT NULL CONSTRAINT DF_Enrollments_Date DEFAULT (CAST(GETDATE() AS DATE)),
    Status       NVARCHAR(20) NOT NULL CONSTRAINT DF_Enrollments_Status DEFAULT (N'Active'),
    CONSTRAINT PK_Enrollments PRIMARY KEY (EnrollmentId),
    CONSTRAINT FK_Enrollments_Students FOREIGN KEY (StudentId)
        REFERENCES Students (StudentId),
    CONSTRAINT FK_Enrollments_ClassRooms FOREIGN KEY (ClassRoomId)
        REFERENCES ClassRooms (ClassRoomId),
    CONSTRAINT FK_Enrollments_AcademicYears FOREIGN KEY (AcademicYearId)
        REFERENCES AcademicYears (AcademicYearId) ON DELETE CASCADE,
    CONSTRAINT UQ_Enrollments_Student_Year UNIQUE (StudentId, AcademicYearId),
    CONSTRAINT CK_Enrollments_Status CHECK (Status IN (N'Active', N'Withdrawn', N'Graduated'))
);
CREATE INDEX IX_Enrollments_ClassRoomId ON Enrollments (ClassRoomId);
CREATE INDEX IX_Enrollments_StudentId ON Enrollments (StudentId);
GO

/* ============================== 5) الحضور ================================ */
CREATE TABLE AttendanceRecords (
    AttendanceRecordId INT BIGINT IDENTITY(1,1) NOT NULL,
    EnrollmentId BIGINT NOT NULL,
    [Date]       DATE NOT NULL,
    Status       NVARCHAR(15) NOT NULL,             -- Present / Late / Absent / Excused
    Remarks      NVARCHAR(200) NULL,
    CONSTRAINT PK_AttendanceRecords PRIMARY KEY (AttendanceRecordId),
    CONSTRAINT FK_AttendanceRecords_Enrollments FOREIGN KEY (EnrollmentId)
        REFERENCES Enrollments (EnrollmentId) ON DELETE CASCADE,
    CONSTRAINT UQ_Attendance_Enrollment_Date UNIQUE (EnrollmentId, [Date]),
    CONSTRAINT CK_Attendance_Status CHECK (Status IN (N'Present', N'Late', N'Absent', N'Excused'))
);
CREATE INDEX IX_Attendance_Date ON AttendanceRecords ([Date]);
GO

/* ============================== 6) التقييم والدرجات ====================== */
CREATE TABLE Assessments (
    AssessmentId INT IDENTITY(1,1) NOT NULL,
    TeachingAssignmentId INT NOT NULL,
    TermId       INT NOT NULL,
    Title        NVARCHAR(80) NOT NULL,             -- فرض 1 / اختبار
    MaxScore     DECIMAL(5,2) NOT NULL,
    Weight       DECIMAL(4,2) NOT NULL CONSTRAINT DF_Assessments_Weight DEFAULT (1),
    CONSTRAINT PK_Assessments PRIMARY KEY (AssessmentId),
    CONSTRAINT FK_Assessments_TeachingAssignments FOREIGN KEY (TeachingAssignmentId)
        REFERENCES TeachingAssignments (TeachingAssignmentId) ON DELETE CASCADE,
    CONSTRAINT FK_Assessments_Terms FOREIGN KEY (TermId)
        REFERENCES Terms (TermId),
    CONSTRAINT CK_Assessments_MaxScore CHECK (MaxScore > 0 AND MaxScore <= 100),
    CONSTRAINT CK_Assessments_Weight CHECK (Weight > 0 AND Weight <= 10)
);
CREATE INDEX IX_Assessments_TermId ON Assessments (TermId);
CREATE INDEX IX_Assessments_AssignmentId ON Assessments (TeachingAssignmentId);
GO

CREATE TABLE Scores (
    ScoreId      INT IDENTITY(1,1) NOT NULL,
    AssessmentId INT NOT NULL,
    EnrollmentId INT NOT NULL,
    Score        DECIMAL(5,2) NOT NULL,
    RecordedBy   INT NULL,
    RecordedAt   DATETIME2(0) NOT NULL CONSTRAINT DF_Scores_RecordedAt DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_Scores PRIMARY KEY (ScoreId),
    CONSTRAINT FK_Scores_Assessments FOREIGN KEY (AssessmentId)
        REFERENCES Assessments (AssessmentId) ON DELETE CASCADE,
    CONSTRAINT FK_Scores_Enrollments FOREIGN KEY (EnrollmentId)
        REFERENCES Enrollments (EnrollmentId) ON DELETE CASCADE,
    CONSTRAINT UQ_Scores_Assessment_Enrollment UNIQUE (AssessmentId, EnrollmentId),
    CONSTRAINT CK_Scores_NotNegative CHECK (Score >= 0)
);   -- مفتاح RecordedBy يُضاف لاحقاً بعد إنشاء جدول Users
CREATE INDEX IX_Scores_EnrollmentId ON Scores (EnrollmentId);
GO

/* ============================== 7) الأمان: المستخدمون والصلاحيات ========== */
CREATE TABLE Users (
    UserId       INT IDENTITY(1,1) NOT NULL,
    Username     NVARCHAR(50)  NOT NULL,
    PasswordHash NVARCHAR(200) NOT NULL,            -- PBKDF2$iters$salt$hash
    FullName     NVARCHAR(120) NOT NULL,            -- للعرض فقط (لا يُستخدم للتحقق)
    EmployeeId   INT NULL,
    StudentId    INT NULL,
    PreferredLanguage NVARCHAR(5) NOT NULL CONSTRAINT DF_Users_Lang DEFAULT (N'ar'),
    IsActive     BIT NOT NULL CONSTRAINT DF_Users_Active DEFAULT (1),
    FailedLoginCount SMALLINT NOT NULL CONSTRAINT DF_Users_Failed DEFAULT (0),
    LockedUntilUtc DATETIME2(0) NULL,
    MustChangePassword BIT NOT NULL CONSTRAINT DF_Users_MustChange DEFAULT (1),
    CreatedAtUtc DATETIME2(0) NOT NULL CONSTRAINT DF_Users_Created DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_Users PRIMARY KEY (UserId),
    CONSTRAINT UQ_Users_Username UNIQUE (Username),
    CONSTRAINT FK_Users_Employees FOREIGN KEY (EmployeeId)
        REFERENCES Employees (EmployeeId) ON DELETE SET NULL,
    CONSTRAINT FK_Users_Students FOREIGN KEY (StudentId)
        REFERENCES Students (StudentId) ON DELETE SET NULL,
    CONSTRAINT CK_Users_OneOwner CHECK (EmployeeId IS NULL OR StudentId IS NULL),
    CONSTRAINT CK_Users_Lang CHECK (PreferredLanguage IN (N'ar', N'fr'))
);
CREATE INDEX IX_Users_EmployeeId ON Users (EmployeeId);
CREATE INDEX IX_Users_StudentId ON Users (StudentId);
GO

/* ترتيب الإنشاء: Users قبل المفاتيح التي تشير إليه */
ALTER TABLE Scores ADD CONSTRAINT FK_Scores_RecordedBy
    FOREIGN KEY (RecordedBy) REFERENCES Users (UserId) ON DELETE SET NULL;
GO

CREATE TABLE Roles (
    RoleId     INT IDENTITY(1,1) NOT NULL,
    Name       NVARCHAR(40) NOT NULL,               -- Admin / Director / Teacher / Accountant / Parent
    Description NVARCHAR(200) NULL,
    CONSTRAINT PK_Roles PRIMARY KEY (RoleId),
    CONSTRAINT UQ_Roles_Name UNIQUE (Name)
);
GO

CREATE TABLE Permissions (
    PermissionId INT IDENTITY(1,1) NOT NULL,
    Code         NVARCHAR(60) NOT NULL,             -- Students.Read / Grades.Write
    Description  NVARCHAR(200) NULL,
    CONSTRAINT PK_Permissions PRIMARY KEY (PermissionId),
    CONSTRAINT UQ_Permissions_Code UNIQUE (Code)
);
GO

CREATE TABLE RolePermissions (
    RoleId       INT NOT NULL,
    PermissionId INT NOT NULL,
    CONSTRAINT PK_RolePermissions PRIMARY KEY (RoleId, PermissionId),
    CONSTRAINT FK_RolePermissions_Roles FOREIGN KEY (RoleId)
        REFERENCES Roles (RoleId) ON DELETE CASCADE,
    CONSTRAINT FK_RolePermissions_Permissions FOREIGN KEY (PermissionId)
        REFERENCES Permissions (PermissionId) ON DELETE CASCADE
);
CREATE INDEX IX_RolePermissions_PermissionId ON RolePermissions (PermissionId);
GO

CREATE TABLE UserRoles (
    UserId INT NOT NULL,
    RoleId INT NOT NULL,
    CONSTRAINT PK_UserRoles PRIMARY KEY (UserId, RoleId),
    CONSTRAINT FK_UserRoles_Users FOREIGN KEY (UserId)
        REFERENCES Users (UserId) ON DELETE CASCADE,
    CONSTRAINT FK_UserRoles_Roles FOREIGN KEY (RoleId)
        REFERENCES Roles (RoleId) ON DELETE CASCADE
);
CREATE INDEX IX_UserRoles_RoleId ON UserRoles (RoleId);
GO

/* ============================== 8) المعاملات المالية ===================== */
CREATE TABLE FeeTypes (
    FeeTypeId INT IDENTITY(1,1) NOT NULL,
    Name      NVARCHAR(80) NOT NULL,
    IsActive  BIT NOT NULL CONSTRAINT DF_FeeTypes_Active DEFAULT (1),
    CONSTRAINT PK_FeeTypes PRIMARY KEY (FeeTypeId),
    CONSTRAINT UQ_FeeTypes_Name UNIQUE (Name)
);
GO

CREATE TABLE FeeStructures (
    FeeStructureId INT IDENTITY(1,1) NOT NULL,
    FeeTypeId      INT NOT NULL,
    AcademicYearId INT NOT NULL,
    TermId         INT NULL,                        -- NULL = للسنة كلها
    GradeLevelId   INT NULL,                        -- NULL = كل المراحل
    Amount         DECIMAL(10,2) NOT NULL,
    DueDate        DATE NULL,
    IsActive       BIT NOT NULL CONSTRAINT DF_FeeStructures_Active DEFAULT (1),
    CONSTRAINT PK_FeeStructures PRIMARY KEY (FeeStructureId),
    CONSTRAINT FK_FeeStructures_FeeTypes FOREIGN KEY (FeeTypeId)
        REFERENCES FeeTypes (FeeTypeId),
    CONSTRAINT FK_FeeStructures_AcademicYears FOREIGN KEY (AcademicYearId)
        REFERENCES AcademicYears (AcademicYearId),
    CONSTRAINT FK_FeeStructures_Terms FOREIGN KEY (TermId)
        REFERENCES Terms (TermId),
    CONSTRAINT FK_FeeStructures_GradeLevels FOREIGN KEY (GradeLevelId)
        REFERENCES GradeLevels (GradeLevelId),
    CONSTRAINT CK_FeeStructures_Amount CHECK (Amount >= 0)
);
CREATE INDEX IX_FeeStructures_Year ON FeeStructures (AcademicYearId);
CREATE INDEX IX_FeeStructures_Term ON FeeStructures (TermId);
GO

CREATE TABLE Invoices (
    InvoiceId    BIGINT IDENTITY(1,1) NOT NULL,
    EnrollmentId INT NOT NULL,
    FeeStructureId INT NOT NULL,
    Amount       DECIMAL(10,2) NOT NULL,
    IssuedOn     DATE NOT NULL CONSTRAINT DF_Invoices_Date DEFAULT (CAST(GETDATE() AS DATE)),
    Status       NVARCHAR(15) NOT NULL CONSTRAINT DF_Invoices_Status DEFAULT (N'Unpaid'),
    CONSTRAINT PK_Invoices PRIMARY KEY (InvoiceId),
    CONSTRAINT FK_Invoices_Enrollments FOREIGN KEY (EnrollmentId)
        REFERENCES Enrollments (EnrollmentId) ON DELETE CASCADE,
    CONSTRAINT FK_Invoices_FeeStructures FOREIGN KEY (FeeStructureId)
        REFERENCES FeeStructures (FeeStructureId),
    CONSTRAINT UQ_Invoices_Enrollment_Fee UNIQUE (EnrollmentId, FeeStructureId),
    CONSTRAINT CK_Invoices_Status CHECK (Status IN (N'Unpaid', N'Partial', N'Paid', N'Cancelled')),
    CONSTRAINT CK_Invoices_Amount CHECK (Amount >= 0)
);
CREATE INDEX IX_Invoices_EnrollmentId ON Invoices (EnrollmentId);
CREATE INDEX IX_Invoices_Status ON Invoices (Status);
GO

CREATE TABLE Payments (
    PaymentId   BIGINT IDENTITY(1,1) NOT NULL,
    InvoiceId   BIGINT NOT NULL,
    Amount      DECIMAL(10,2) NOT NULL,
    PaidOn      DATETIME2(0) NOT NULL CONSTRAINT DF_Payments_Date DEFAULT (SYSUTCDATETIME()),
    Method      NVARCHAR(20) NOT NULL,              -- Cash / Bank / Check
    ReceiptNo   NVARCHAR(30) NOT NULL,
    ReceivedBy  INT NULL,
    CONSTRAINT PK_Payments PRIMARY KEY (PaymentId),
    CONSTRAINT FK_Payments_Invoices FOREIGN KEY (InvoiceId)
        REFERENCES Invoices (InvoiceId) ON DELETE CASCADE,
    CONSTRAINT FK_Payments_Users FOREIGN KEY (ReceivedBy)
        REFERENCES Users (UserId) ON DELETE SET NULL,
    CONSTRAINT UQ_Payments_ReceiptNo UNIQUE (ReceiptNo),
    CONSTRAINT CK_Payments_Amount CHECK (Amount > 0),
    CONSTRAINT CK_Payments_Method CHECK (Method IN (N'Cash', N'Bank', N'Check'))
);
CREATE INDEX IX_Payments_InvoiceId ON Payments (InvoiceId);
GO

/* ============================== 9) التحقق والتدقيق ====================== */
CREATE TABLE AuditLog (
    AuditLogId  BIGINT IDENTITY(1,1) NOT NULL,
    UserId      INT NULL,
    EntityName  NVARCHAR(60) NOT NULL,              -- Students / Invoices ...
    EntityId    NVARCHAR(40) NOT NULL,
    Action      NVARCHAR(10) NOT NULL,              -- INSERT/UPDATE/DELETE/LOGIN
    OldValues   NVARCHAR(MAX) NULL,
    NewValues   NVARCHAR(MAX) NULL,
    OccurredAtUtc DATETIME2(0) NOT NULL CONSTRAINT DF_AuditLog_Date DEFAULT (SYSUTCDATETIME()),
    IPAddress   NVARCHAR(45) NULL,
    CONSTRAINT PK_AuditLog PRIMARY KEY (AuditLogId),
    CONSTRAINT FK_AuditLog_Users FOREIGN KEY (UserId)
        REFERENCES Users (UserId) ON DELETE SET NULL,
    CONSTRAINT CK_AuditLog_Action CHECK (Action IN (N'INSERT', N'UPDATE', N'DELETE', N'LOGIN', N'LOGOUT'))
);
CREATE INDEX IX_AuditLog_Entity ON AuditLog (EntityName, EntityId);
CREATE INDEX IX_AuditLog_Date ON AuditLog (OccurredAtUtc);
GO
