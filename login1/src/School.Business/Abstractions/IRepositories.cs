using System;
using System.Collections.Generic;
using School.Business.Models;

namespace School.Business.Abstractions
{
    /* =====================================================================
       عقود طبقة الوصول للبيانات (Repositories).
       قاعدة مهمة: لا تُرجع أي واجهة هنا حقل PasswordHash إلى Business.
       التحقق يتم داخلياً داخل UserRepository عبر VerifyCredentials فقط.
       ===================================================================== */

    /// <summary>مستخدم للتحقق + بيانات الجلسة.</summary>
    public sealed class UserAuthRecord
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Language { get; set; }
        public bool IsActive { get; set; }
        public short FailedLoginCount { get; set; }
        public DateTime? LockedUntilUtc { get; set; }
        public bool MustChangePassword { get; set; }
    }

    public interface IUserRepository
    {
        /// <summary>قراءة بيانات المستخدم العامة (بلا هاش) للتحقق من القفل والحالة.</summary>
        UserAuthRecord FindByUsername(string username);

        /// <summary>بيانات المستخدم بالمعرّف (بلا هاش) — للجلسة/التدقيق.</summary>
        UserAuthRecord FindById(int userId);

        /// <summary>هل كلمة المرور صحيحة؟ التحقق يحدث داخل Data (الهاش لا يخرج).</summary>
        bool VerifyPassword(int userId, string password);

        /// <summary>تحديث الهاش وإعادة تعيين عدّاد المحاولات (يتم داخل Data).</summary>
        void UpdatePassword(int userId, string newPassword);

        void RegisterLoginResult(int userId, bool success, DateTime? lockUntilUtc);

        void SetLanguage(int userId, string language);

        IReadOnlyCollection<string> GetRoles(int userId);
        IReadOnlyCollection<string> GetPermissions(int userId);

    }

    public interface IStudentRepository
    {
        IReadOnlyList<StudentRow> Search(string query, int? classRoomId, bool includeInactive);
        StudentRow FindById(int studentId);
        int Create(StudentRow student, int? classRoomId, int? academicYearId);
        void Update(StudentRow student);
        void SetActive(int studentId, bool active);

        /* أولياء الأمور */
        void LinkGuardian(int studentId, string guardianName, string phone, string address, bool primary);

        /* التسجيل */
        IReadOnlyList<AttendanceRow> GetRosterForAttendance(int classRoomId, DateTime date);
        void SaveAttendance(IEnumerable<AttendanceRow> records, DateTime date, int userId);
    }

    public interface IAcademicRepository
    {
        IReadOnlyList<KeyValuePair<int, string>> GetAcademicYears();
        IReadOnlyList<KeyValuePair<int, string>> GetTerms(int academicYearId);
        IReadOnlyList<KeyValuePair<int, string>> GetGradeLevels();
        IReadOnlyList<KeyValuePair<int, string>> GetClassRooms(int academicYearId);
        IReadOnlyList<KeyValuePair<int, string>> GetSubjects();

        decimal? GetSubjectCoefficient(int subjectId);

        /* التقييمات */
        IReadOnlyList<KeyValuePair<int, string>> GetAssessments(int classRoomId, int termId);
        IReadOnlyList<ScoreEntryRow> GetScoreSheet(int assessmentId);
        void SaveScores(int assessmentId, IEnumerable<ScoreEntryRow> rows, int userId);

        /* نتائج خام تُحسب في Business */
        IReadOnlyList<StudentSubjectResult> GetRawSubjectResults(int enrollmentId, int termId);
        int GetAttendanceCount(int enrollmentId, int termId, string status);
    }

    public interface IAuditRepository
    {
        void Write(int? userId, string entity, string entityId, string action,
                   string oldValues, string newValues, string ipAddress);
        IReadOnlyList<AuditEntry> ReadRecent(int take);
    }

    /// <summary>إعدادات المدرسة والترخيص — الفرق بين نسخة وأخرى.</summary>
    public interface ISettingsRepository
    {
        SchoolProfile GetSchoolProfile();
        void SaveSchoolProfile(SchoolProfile profile);
        DeploymentInfo GetDeploymentInfo(string appVersion);
    }

    public interface IDashboardRepository
    {
        IReadOnlyList<DashboardCard> GetCards();
    }
}
