using System;
using System.Collections.Generic;
using System.Data;
using School.Business.Abstractions;
using School.Business.Models;

namespace School.DataAccess.Repositories
{
    /// <summary>
    /// قراءة/كتابة إعدادات المدرسة ومعلومات الترخيص.
    /// كل شيء هنا «بيانات» — لذلك يمكن نسخ القاعدة لمدرسة أخرى وتغيير 6 صفوف فقط.
    /// </summary>
    public sealed class SettingsRepository : ISettingsRepository
    {
        private readonly SqlConnectionFactory _db;

        public SettingsRepository(SqlConnectionFactory db) => _db = db;

        public SchoolProfile GetSchoolProfile()
        {
            var values = ReadAll();

            var profile = new SchoolProfile
            {
                NameAr   = Get(values, "SchoolNameAr", "مدرسة"),
                NameFr   = Get(values, "SchoolNameFr", "École"),
                AddressAr = Get(values, "SchoolAddressAr", string.Empty),
                Phone    = Get(values, "SchoolPhone", string.Empty),
                Email    = Get(values, "SchoolEmail", string.Empty),
                LogoPath = Get(values, "Logo", string.Empty),
                Currency = Get(values, "Currency", "MRU"),
                CurrencySymbol = Get(values, "CurrencySymbol", "أوقية")
            };

            var lang = Get(values, "DefaultLanguage", "ar");
            profile.DefaultLanguage = string.Equals(lang, "fr", StringComparison.OrdinalIgnoreCase) ? "fr" : "ar";

            int yearId;
            profile.AcademicYearId = int.TryParse(Get(values, "AcademicYearId", "1"), out yearId) ? yearId : 1;

            return profile;
        }

        public void SaveSchoolProfile(SchoolProfile p)
        {
            if (p == null) throw new ArgumentNullException(nameof(p));

            // Upsert لكل مفتاح — معاملة واحدة حتى لا يبقى نصف الإعدادات محفوظاً
            using (var cn = _db.Create())
            using (var tx = cn.BeginTransaction())
            {
                try
                {
                    var items = new Dictionary<string, string>
                    {
                        ["SchoolNameAr"]   = p.NameAr,
                        ["SchoolNameFr"]   = p.NameFr,
                        ["SchoolAddressAr"] = p.AddressAr,
                        ["SchoolPhone"]    = p.Phone,
                        ["SchoolEmail"]    = p.Email,
                        ["Logo"]           = p.LogoPath,
                        ["DefaultLanguage"] = p.DefaultLanguage,
                        ["Currency"]       = p.Currency,
                        ["CurrencySymbol"] = p.CurrencySymbol,
                        ["AcademicYearId"] = p.AcademicYearId.ToString()
                    };

                    foreach (var pair in items)
                    {
                        using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(@"
IF EXISTS (SELECT 1 FROM SchoolSettings WHERE SettingKey = @k)
    UPDATE SchoolSettings SET SettingValue = @v, UpdatedAtUtc = SYSUTCDATETIME() WHERE SettingKey = @k;
ELSE
    INSERT INTO SchoolSettings (SettingKey, SettingValue) VALUES (@k, @v);", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@k", pair.Key);
                            cmd.Parameters.AddWithValue("@v", (object)pair.Value ?? DBNull.Value);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public DeploymentInfo GetDeploymentInfo(string appVersion)
        {
            var dt = _db.Query(@"
SELECT TOP (1) CustomerName, LicenseKey, Edition, InstalledAtUtc
FROM DeploymentInfo ORDER BY DeploymentId DESC;");

            if (dt.Rows.Count == 0)
                return new DeploymentInfo { CustomerName = "—", Edition = "Trial", Version = appVersion };

            var row = dt.Rows[0];
            var license = row["LicenseKey"] == DBNull.Value ? string.Empty : Convert.ToString(row["LicenseKey"]);

            return new DeploymentInfo
            {
                CustomerName = Convert.ToString(row["CustomerName"]),
                Edition = Convert.ToString(row["Edition"]),
                InstalledAtUtc = Convert.ToDateTime(row["InstalledAtUtc"]),
                // لا نعرض المفتاح كاملاً — آخر 4 أحرف فقط (منع تسريبه في الواجهة/لقطة شاشة)
                LicenseKeyMasked = string.IsNullOrEmpty(license)
                    ? "—"
                    : new string('•', Math.Max(0, license.Length - 4)) + license.Substring(Math.Max(0, license.Length - 4)),
                Version = appVersion
            };
        }

        private Dictionary<string, string> ReadAll()
        {
            var dt = _db.Query("SELECT SettingKey, SettingValue FROM SchoolSettings;");
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow r in dt.Rows)
                map[Convert.ToString(r["SettingKey"])] =
                    r["SettingValue"] == DBNull.Value ? string.Empty : Convert.ToString(r["SettingValue"]);
            return map;
        }

        private static string Get(Dictionary<string, string> map, string key, string fallback)
        {
            string value;
            return map.TryGetValue(key, out value) && !string.IsNullOrWhiteSpace(value) ? value : fallback;
        }
    }
}
