<#
================================================================================
  install.ps1 — تثبيت نسخة مدرسة جديدة (نسخة مستقلة تماماً)
--------------------------------------------------------------------------------
  مثال:
    .\install.ps1 -Server ".\SQLEXPRESS" -Database "SchoolDB_Darcom" `
                  -SchoolNameAr "مدرسة داركم" -SchoolNameFr "Ecole Darcom" `
                  -Customer "داركم - نواكشوط" -DefaultLanguage ar

  النتيجة: قاعدة بيانات خاصة بهذه المدرسة فقط، ولا علاقة لها بأي مدرسة أخرى.
  لا نعدّل كوداً — نكتب إعدادات فقط.
================================================================================
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)] [string] $Server,
    [Parameter(Mandatory=$true)] [string] $Database,
    [Parameter(Mandatory=$true)] [string] $SchoolNameAr,
    [string] $SchoolNameFr = "",
    [string] $Customer = "",
    [ValidateSet('ar','fr')] [string] $DefaultLanguage = 'ar',
    [string] $Currency = 'MRU',
    [string] $CurrencySymbol = 'أوقية',
    [string] $SqlFolder = (Join-Path $PSScriptRoot '..\SQL'),
    [switch] $IntegratedSecurity,
    [string] $SqlUser = 'sa',
    [string] $SqlPassword
)

$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

function Write-Step($text) { Write-Host "`n==> $text" -ForegroundColor Cyan }
function Fail($text)       { Write-Host "`n[خطأ] $text" -ForegroundColor Red; exit 1 }

# ----------------------------- 1) التحقق من البيئة -----------------------------
Write-Step "التحقق من الأدوات"
$sqlcmd = Get-Command sqlcmd -ErrorAction SilentlyContinue
if (-not $sqlcmd) { Fail "sqlcmd غير مثبّت. ثبّته (SQL Server Command Line Utilities) أو استخدم -UseSsms يدوياً." }

if (-not (Test-Path $SqlFolder)) { Fail "مجلد السكربتات غير موجود: $SqlFolder" }

$scripts = @(
    '00_Recreated_SchoolDB.sql',
    '00b_SchoolSettings_And_Versioning.sql',
    '01_Seed_Reference_Data.sql',
    '02_Security_LeastPrivilege.sql',
    '03_Grant_NewTables.sql'
)
foreach ($s in $scripts) {
    if (-not (Test-Path (Join-Path $SqlFolder $s))) { Fail "سكربت مفقود: $s" }
}

if (-not $IntegratedSecurity -and -not $SqlPassword) {
    Fail "أدخل -IntegratedSecurity أو -SqlPassword لحساب SQL."
}

$authArgs = if ($IntegratedSecurity) { @('-E') } else { @('-U', $SqlUser, '-P', $SqlPassword) }

# ----------------------------- 2) منع الكتابة على قاعدة موجودة -----------------------------
Write-Step "التحقق من أن القاعدة ($Database) غير موجودة مسبقاً"
$exists = & sqlcmd -S $Server @authArgs -h -1 -W -Q `
    "SET NOCOUNT ON; SELECT COUNT(*) FROM sys.databases WHERE name = N'$Database';"
if ($exists -and $exists.Trim() -ne '0') {
    Fail "القاعدة '$Database' موجودة بالفعل. اختر اسماً آخر — لن نلمس بيانات مدرسة أخرى."
}

# ----------------------------- 3) تنفيذ سكربتات القاعدة -----------------------------
Write-Step "إنشاء القاعدة والجداول"
# السكربت 00 ينشئSchoolDB ثابت الاسم؛ نستبدله باسم المدرسة قبل التنفيذ (نسخة مؤقتة)
$tmp = Join-Path $env:TEMP ("school_install_{0}.sql" -f [guid]::NewGuid().ToString('N'))

foreach ($script in $scripts) {
    $path = Join-Path $SqlFolder $script
    Write-Host "   - $script" -ForegroundColor Gray

    $content = Get-Content -Path $path -Raw -Encoding UTF8
    # استبدال اسم القاعدة الثابت باسم هذه المدرسة (سطر CREATE DATABASE و USE فقط)
    $content = $content -replace 'CREATE DATABASE SchoolDB;', "CREATE DATABASE [$Database];"
    $content = $content -replace 'USE SchoolDB;', "USE [$Database];"
    $content = $content -replace 'ALTER DATABASE SchoolDB', "ALTER DATABASE [$Database]"
    $content = $content -replace 'DB_ID\(N''SchoolDB''\)', "DB_ID(N'$Database')"
    $content | Set-Content -Path $tmp -Encoding UTF8

    $out = & sqlcmd -S $Server @authArgs -b -i $tmp 2>&1
    if ($LASTEXITCODE -ne 0) {
        Remove-Item $tmp -ErrorAction SilentlyContinue
        Fail "فشل تنفيذ $script :`n$out"
    }
}
Remove-Item $tmp -ErrorAction SilentlyContinue

# ----------------------------- 4) كتابة هوية المدرسة -----------------------------
Write-Step "كتابة هوية المدرسة (اسم/لغة/عملة/عميل)"
if ([string]::IsNullOrWhiteSpace($SchoolNameFr)) { $SchoolNameFr = $SchoolNameAr }
if ([string]::IsNullOrWhiteSpace($Customer))    { $Customer = $SchoolNameAr }

function Esc([string] $s) { if ($null -eq $s) { '' } else { $s.Replace("'", "''") } }

$identitySql = @"
USE [$Database];
GO
UPDATE SchoolSettings SET SettingValue = N'$(Esc $SchoolNameAr)' WHERE SettingKey = N'SchoolNameAr';
UPDATE SchoolSettings SET SettingValue = N'$(Esc $SchoolNameFr)' WHERE SettingKey = N'SchoolNameFr';
UPDATE SchoolSettings SET SettingValue = N'$(Esc $DefaultLanguage)' WHERE SettingKey = N'DefaultLanguage';
UPDATE SchoolSettings SET SettingValue = N'$(Esc $Currency)' WHERE SettingKey = N'Currency';
UPDATE SchoolSettings SET SettingValue = N'$(Esc $CurrencySymbol)' WHERE SettingKey = N'CurrencySymbol';
UPDATE DeploymentInfo  SET CustomerName = N'$(Esc $Customer)', Edition = N'Standard',
                          InstalledBy = N'$(Esc $env:USERNAME)', InstalledAtUtc = SYSUTCDATETIME();
GO
"@
$identitySql | Set-Content -Path $tmp -Encoding UTF8
$out = & sqlcmd -S $Server @authArgs -b -i $tmp 2>&1
Remove-Item $tmp -ErrorAction SilentlyContinue
if ($LASTEXITCODE -ne 0) { Fail "فشل كتابة هوية المدرسة:`n$out" }

# ----------------------------- 5) ملف التهيئة لهذه المدرسة -----------------------------
Write-Step "إنشاء appsettings.json خاص بهذه المدرسة"
$appSettings = @{
    SchoolDb = @{
        ConnectionString = "Data Source=$Server;Initial Catalog=$Database;Encrypt=True;TrustServerCertificate=True;Application Name=SchoolSystem"
    }
    Login = @{ MaxFailedAttempts = 5; LockoutMinutes = 15 }
    School = @{ NameAr = $SchoolNameAr; DefaultLanguage = $DefaultLanguage }
} | ConvertTo-Json -Depth 5

$outFile = Join-Path $PSScriptRoot "appsettings.$Database.json"
[System.IO.File]::WriteAllText($outFile, $appSettings, [System.Text.UTF8Encoding]::new($false))
Write-Host "   تم: $outFile" -ForegroundColor Gray

# ----------------------------- 6) نسخة احتياطية أولى -----------------------------
Write-Step "نسخة احتياطية أولى (قبل أي إدخال بيانات)"
$backupDir = Join-Path $PSScriptRoot 'backups'
if (-not (Test-Path $backupDir)) { New-Item -ItemType Directory -Path $backupDir | Out-Null }
$bak = Join-Path $backupDir ("{0}_{1:yyyyMMdd_HHmm}.bak" -f $Database, (Get-Date))

$backupSql = "BACKUP DATABASE [$Database] TO DISK = N'$bak' WITH INIT, CHECKSUM;"
$backupSql | Set-Content -Path $tmp -Encoding UTF8
$out = & sqlcmd -S $Server @authArgs -b -i $tmp 2>&1
Remove-Item $tmp -ErrorAction SilentlyContinue
if ($LASTEXITCODE -ne 0) { Write-Host "   [تحذير] فشل النسخ الاحتياطي: $out" -ForegroundColor Yellow }
else { Write-Host "   تم: $bak" -ForegroundColor Gray }

# ----------------------------- 7) الملخص -----------------------------
Write-Host "`n============================================================" -ForegroundColor Green
Write-Host " تم إنشاء نسخة مستقلة لمدرسة: $SchoolNameAr" -ForegroundColor Green
Write-Host "============================================================" -ForegroundColor Green
Write-Host " السيرفر        : $Server"
Write-Host " قاعدة البيانات : $Database"
Write-Host " اللغة الافتراضية: $DefaultLanguage"
Write-Host " العميل         : $Customer"
Write-Host ""
Write-Host " الخطوات التالية:" -ForegroundColor Yellow
Write-Host "   1) انسخ مجلد البرنامج إلى جهاز المدرسة"
Write-Host "   2) ضع appsettings.$Database.json مكان appsettings.json"
Write-Host "   3) الدخول الأول: Admin / ChangeMe!2026  (سيُطلب تغيير كلمة المرور)"
Write-Host "   4) اكتب اسم المدرسة والشعار من شاشة الإعدادات"
Write-Host ""
