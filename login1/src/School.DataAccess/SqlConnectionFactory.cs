using System;
using System.Configuration;
using System.IO;
using System.Text.Json;
using System.Data;
using Microsoft.Data.SqlClient;

namespace School.DataAccess
{
    /// <summary>
    /// مصدر واحد لاتصالات SQL Server.
    /// - لا أسرار داخل الكود: السلسلة تُقرأ من appsettings.json / متغير بيئة.
    /// - Integrated Security مفضّلة؛ وعند الحاجة لحساب SQL استخدم school_app (أقل صلاحية).
    /// </summary>
    public sealed class SqlConnectionFactory
    {
        private readonly string _connectionString;

        public SqlConnectionFactory(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string is required.", nameof(connectionString));
            _connectionString = connectionString;
        }

        /// <summary>سلسلة الاتصال المقروءة (للتمرير إلى مصنع آخر أو للتشخيص).</summary>
        public string ConnectionString
        {
            get { return _connectionString; }
        }

        /// <summary>
        /// قراءة سلسلة الاتصال بترتيب أولوية واضح:
        ///   1) متغير البيئة SCHOOLDB_CONNECTION   (للتشغيل المؤقت/السيرفر)
        ///   2) appsettings.json → SchoolDb:ConnectionString  (النسخة الموصى بها)
        ///   3) App.config → connectionStrings/SchoolDB       (النسخة القديمة)
        /// لا توجد أي سلسلة مكتوبة في الكود.
        /// </summary>
        public static SqlConnectionFactory FromConfiguration()
        {
            var cs = Environment.GetEnvironmentVariable("SCHOOLDB_CONNECTION");
            if (string.IsNullOrWhiteSpace(cs)) cs = ReadFromAppSettings();
            if (string.IsNullOrWhiteSpace(cs)) cs = ReadFromAppConfig();

            if (string.IsNullOrWhiteSpace(cs))
                throw new InvalidOperationException(
                    "لم يتم العثور على سلسلة الاتصال SchoolDB." + Environment.NewLine +
                    "ضعها في appsettings.json (SchoolDb:ConnectionString) أو App.config أو متغير البيئة SCHOOLDB_CONNECTION.");

            return new SqlConnectionFactory(cs);
        }

        /// <summary>قراءة appsettings.json المجاور للملف التنفيذي.</summary>
        private static string ReadFromAppSettings()
        {
            try
            {
                var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
                if (!File.Exists(path)) return null;

                using (var stream = File.OpenRead(path))
                {
                    var root = JsonDocument.Parse(stream).RootElement;
                    JsonElement section, value;
                    if (root.TryGetProperty("SchoolDb", out section) &&
                        section.TryGetProperty("ConnectionString", out value))
                        return value.GetString();
                }
            }
            catch (Exception)
            {
                // ملف تالف أو غير مقروء → ننتقل إلى المصدر التالي
            }
            return null;
        }

        /// <summary>قراءة App.config (توافق مع المشاريع القديمة).</summary>
        private static string ReadFromAppConfig()
        {
            try
            {
                var setting = ConfigurationManager.ConnectionStrings["SchoolDB"];
                return setting == null ? null : setting.ConnectionString;
            }
            catch (ConfigurationErrorsException)
            {
                return null;
            }
        }

        public SqlConnection Create()
        {
            var cn = new SqlConnection(_connectionString);
            cn.Open();
            return cn;
        }

        /// <summary>مساعد تنفيذ موحّد: Parameters فقط، Timeout محدود، Transaction اختياري.</summary>
        public DataTable Query(string sql, SqlParameter[] parameters = null,
                               SqlTransaction tx = null, int commandTimeout = 30)
        {
            using (var cn = tx?.Connection ?? Create())
            using (var cmd = new SqlCommand(sql, cn, tx))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.CommandTimeout = commandTimeout;
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public int Execute(string sql, SqlParameter[] parameters = null, SqlTransaction tx = null)
        {
            using (var cn = tx?.Connection ?? Create())
            using (var cmd = new SqlCommand(sql, cn, tx))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteNonQuery();
            }
        }

        public object Scalar(string sql, SqlParameter[] parameters = null, SqlTransaction tx = null)
        {
            using (var cn = tx?.Connection ?? Create())
            using (var cmd = new SqlCommand(sql, cn, tx))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteScalar();
            }
        }

        public static SqlParameter P(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }
    }
}
