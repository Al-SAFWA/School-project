using School.Business.Abstractions;
using School.Business.Services;
using School.DataAccess;
using School.DataAccess.Repositories;

namespace School.Presentation.Composition
{
    /// <summary>
    /// تركيب الاعتماديات (Dependency Composition) — يدوي، بلا حزمة DI خارجية.
    /// كل الطبقات تُبنى من هنا فقط، والواجهات لا تعرف أي تنفيذ.
    /// </summary>
    public sealed class CompositionRoot
    {
        public SqlConnectionFactory Db { get; }
        public IUserRepository Users { get; }
        public IStudentRepository Students { get; }
        public IAcademicRepository Academic { get; }
        public IAuditRepository Audit { get; }
        public IDashboardRepository Dashboard { get; }
        public ISettingsRepository Settings { get; }

        public IAuthenticationService AuthService { get; }
        public StudentsService StudentsService { get; }
        public AttendanceService AttendanceService { get; }
        public GradesService GradesService { get; }
        public SettingsService SettingsService { get; }

        public CompositionRoot(string connectionString)
        {
            Db = new SqlConnectionFactory(connectionString);

            Users     = new UserRepository(Db);
            Students  = new StudentRepository(Db);
            Academic  = new AcademicRepository(Db);
            Audit     = new AuditRepository(Db);
            Dashboard = new DashboardRepository(Db);
            Settings  = new SettingsRepository(Db);

            AuthService       = new AuthenticationService(Users, Audit);
            StudentsService   = new StudentsService(Students, Audit);
            AttendanceService = new AttendanceService(Students, Audit);
            GradesService     = new GradesService(Academic, Audit);
            SettingsService   = new SettingsService(Settings, Audit);
        }

        public static CompositionRoot Create()
        {
            return new CompositionRoot(SqlConnectionFactory.FromConfiguration().ConnectionString);
        }
    }
}
