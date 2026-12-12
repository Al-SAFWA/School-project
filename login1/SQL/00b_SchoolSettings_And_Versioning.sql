/* ============================================================================
   SchoolDB  |  00b  إعدادات المدرسة + معلومات النسخة + ترقيم النسخ
   ----------------------------------------------------------------------------
   الغرض: نفس الكود ونفس هيكل الجداول لكل مدرسة، وما يتغيّر هو «البيانات»:
   اسم المدرسة، الشعار، اللغة، العملة، اسم العميل. لا نعدّل كوداً لكل مدرسة.
   نفّذ بعد 00_Recreated_SchoolDB.sql (مرة واحدة لكل قاعدة مدرسة جديدة).
   ============================================================================ */
USE SchoolDB;
GO

/* ---------------------------------------------------------------------------
   1) إعدادات المدرسة — جدول مفتاح/قيمة بنوع واضح (لا JSON)
   سبب اختيار مفتاح/قيمة: إضافة إعداد جديد لا تحتاج تغيير هيكل الجدول،
   مع بقاء القيمة نصية بسيطة يمكن فهرستها والتحقق منها.
   --------------------------------------------------------------------------- */
CREATE TABLE SchoolSettings (
    SettingKey   NVARCHAR(60)  NOT NULL,          -- SchoolNameAr / Logo / Currency ...
    SettingValue NVARCHAR(400) NULL,
    ValueType    NVARCHAR(20)  NOT NULL CONSTRAINT DF_SchoolSettings_Type DEFAULT (N'String'),
    UpdatedAtUtc DATETIME2(0)  NOT NULL CONSTRAINT DF_SchoolSettings_Updated DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_SchoolSettings PRIMARY KEY (SettingKey),
    CONSTRAINT CK_SchoolSettings_Type CHECK (ValueType IN (N'String', N'Int', N'Bool', N'Date', N'Decimal'))
);
GO

/* ---------------------------------------------------------------------------
   2) معلومات النسخة/العميل — تُكتب مرة عند التثبيت وتُعرض في شاشة «حول»
   --------------------------------------------------------------------------- */
CREATE TABLE DeploymentInfo (
    DeploymentId   INT IDENTITY(1,1) NOT NULL,
    CustomerName   NVARCHAR(150) NOT NULL,        -- اسم المدرسة/الجهة المالكة
    LicenseKey     NVARCHAR(64)  NULL,            -- مفتاح الترخيص (يمكن تفعيله لاحقاً)
    Edition        NVARCHAR(20)  NOT NULL CONSTRAINT DF_Deployment_Edition DEFAULT (N'Standard'),
    InstalledAtUtc DATETIME2(0)  NOT NULL CONSTRAINT DF_Deployment_Installed DEFAULT (SYSUTCDATETIME()),
    InstalledBy    NVARCHAR(100) NULL,
    CONSTRAINT PK_DeploymentInfo PRIMARY KEY (DeploymentId),
    CONSTRAINT CK_Deployment_Edition CHECK (Edition IN (N'Standard', N'Professional', N'Trial'))
);
GO

/* ---------------------------------------------------------------------------
   3) ترقيم النسخ — أي سكربت نُفّذ على هذه القاعدة ومتى
   الفائدة: عند إصدار تحديث ننفّذ فقط السكربتات الناقصة على كل مدرسة.
   --------------------------------------------------------------------------- */
CREATE TABLE SchemaVersions (
    Version      NVARCHAR(20) NOT NULL,           -- 1.0.0
    ScriptName   NVARCHAR(200) NOT NULL,
    AppliedAtUtc DATETIME2(0) NOT NULL CONSTRAINT DF_SchemaVersions_Date DEFAULT (SYSUTCDATETIME()),
    AppliedBy    NVARCHAR(100) NULL,
    CONSTRAINT PK_SchemaVersions PRIMARY KEY (Version, ScriptName)
);
GO

/* ---------------------------------------------------------------------------
   4) القيم الافتراضية — تُعدّل بعدها لكل مدرسة عبر سكربت التثبيت
   --------------------------------------------------------------------------- */
INSERT INTO SchoolSettings (SettingKey, SettingValue, ValueType) VALUES
 (N'SchoolNameAr',   N'مدرسة نموذجية',        N'String'),
 (N'SchoolNameFr',   N'École exemplaire',      N'String'),
 (N'SchoolAddressAr', N'نواكشوط، موريتانيا',   N'String'),
 (N'SchoolPhone',    N'00000000',              N'String'),
 (N'SchoolEmail',    N'contact@example.mr',    N'String'),
 (N'Logo',           N'',                      N'String'),
 (N'DefaultLanguage',N'ar',                    N'String'),
 (N'Currency',       N'MRU',                   N'String'),
 (N'CurrencySymbol', N'أوقية',                 N'String'),
 (N'AcademicYearId', N'1',                     N'Int'),
 (N'MaxFailedLogins',N'5',                     N'Int'),
 (N'LockoutMinutes', N'15',                    N'Int'),
 (N'GradeScale',     N'Arabic20',              N'String');   -- Arabic20 | Letter100

INSERT INTO DeploymentInfo (CustomerName, Edition, InstalledBy)
VALUES (N'نسخة تجريبية', N'Trial', N'install.ps1');

INSERT INTO SchemaVersions (Version, ScriptName, AppliedBy) VALUES
 ('1.0.0', N'00_Recreated_SchoolDB.sql',        N'install.ps1'),
 ('1.0.0', N'01_Seed_Reference_Data.sql',       N'install.ps1'),
 ('1.0.0', N'00b_SchoolSettings_And_Versioning.sql', N'install.ps1');
GO

PRINT N'جاهز: إعدادات المدرسة + معلومات الترخيص + ترقيم النسخ.';
GO
