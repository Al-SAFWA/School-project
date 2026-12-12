namespace School.Business.Authorization
{
    /// <summary>
    /// أكواد الصلاحيات — مطابقة تماماً لجدول Permissions في القاعدة (مصدر الحقيقة).
    /// تُستخدم كـ const لتفادي الأخطاء الإملائية في نقاط التحقق.
    /// </summary>
    public static class Permissions
    {
        public const string StudentsRead = "Students.Read";
        public const string StudentsWrite = "Students.Write";
        public const string StudentsDelete = "Students.Delete";
        public const string EnrollmentsWrite = "Enrollments.Write";
        public const string GradesRead = "Grades.Read";
        public const string GradesWrite = "Grades.Write";
        public const string AttendanceRead = "Attendance.Read";
        public const string AttendanceWrite = "Attendance.Write";
        public const string FeesRead = "Fees.Read";
        public const string FeesWrite = "Fees.Write";
        public const string EmployeesRead = "Employees.Read";
        public const string EmployeesWrite = "Employees.Write";
        public const string SettingsWrite = "Settings.Write";
        public const string UsersManage = "Users.Manage";
        public const string AuditRead = "Audit.Read";
    }

    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Director = "Director";
        public const string Teacher = "Teacher";
        public const string Accountant = "Accountant";
        public const string Parent = "Parent";
    }
}
