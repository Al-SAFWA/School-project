using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using School.Business.Abstractions;
using School.Shared.Security;

namespace School.DataAccess.Repositories
{
    /// <summary>
    /// كل تعاملات المستخدم/الجلسات.
    /// ملاحظة أمنية: الهاش لا يخرج من هذا الملف — VerifyPassword ترجع bool فقط.
    /// </summary>
    public sealed class UserRepository : IUserRepository
    {
        private readonly SqlConnectionFactory _db;

        public UserRepository(SqlConnectionFactory db) => _db = db;

        public UserAuthRecord FindByUsername(string username)
        {
            const string sql = @"
SELECT TOP (1) UserId, Username, FullName, PreferredLanguage, IsActive,
       FailedLoginCount, LockedUntilUtc, MustChangePassword
FROM Users
WHERE Username = @u;";
            var dt = _db.Query(sql, new[] { SqlConnectionFactory.P("@u", username) });
            return dt.Rows.Count == 0 ? null : Map(dt.Rows[0]);
        }

        public UserAuthRecord FindById(int userId)
        {
            const string sql = @"
SELECT TOP (1) UserId, Username, FullName, PreferredLanguage, IsActive,
       FailedLoginCount, LockedUntilUtc, MustChangePassword
FROM Users WHERE UserId = @id;";
            var dt = _db.Query(sql, new[] { SqlConnectionFactory.P("@id", userId) });
            return dt.Rows.Count == 0 ? null : Map(dt.Rows[0]);
        }

        /// <summary>القراءة الوحيدة للهاش — تبقى داخل الطبقة، وتُقارن هنا فقط.</summary>
        public bool VerifyPassword(int userId, string password)
        {
            const string sql = "SELECT PasswordHash FROM Users WHERE UserId = @id AND IsActive = 1;";
            var hash = _db.Scalar(sql, new[] { SqlConnectionFactory.P("@id", userId) }) as string;
            if (string.IsNullOrEmpty(hash)) return false;
            return PasswordHasher.Verify(password, hash);
        }

        public void UpdatePassword(int userId, string newPassword)
        {
            // التشفير يحدث قبل الوصول للقاعدة — لا نص صريحاً في أي طبقة.
            var hash = PasswordHasher.Hash(newPassword);
            const string sql = @"
UPDATE Users
SET PasswordHash = @hash, MustChangePassword = 0, FailedLoginCount = 0, LockedUntilUtc = NULL
WHERE UserId = @id;";
            _db.Execute(sql, new[]
            {
                SqlConnectionFactory.P("@hash", hash),
                SqlConnectionFactory.P("@id", userId)
            });
        }

        public void RegisterLoginResult(int userId, bool success, DateTime? lockUntilUtc)
        {
            const string sqlSuccess = "UPDATE Users SET FailedLoginCount = 0, LockedUntilUtc = NULL WHERE UserId = @id;";
            const string sqlFailure = @"
UPDATE Users
SET FailedLoginCount = FailedLoginCount + 1,
    LockedUntilUtc = @lock
WHERE UserId = @id;";

            if (success)
                _db.Execute(sqlSuccess, new[] { SqlConnectionFactory.P("@id", userId) });
            else
                _db.Execute(sqlFailure, new[]
                {
                    SqlConnectionFactory.P("@lock", lockUntilUtc),
                    SqlConnectionFactory.P("@id", userId)
                });
        }

        public void SetLanguage(int userId, string language)
        {
            _db.Execute("UPDATE Users SET PreferredLanguage = @l WHERE UserId = @id;",
                new[] { SqlConnectionFactory.P("@l", language), SqlConnectionFactory.P("@id", userId) });
        }

        public IReadOnlyCollection<string> GetRoles(int userId)
        {
            const string sql = @"
SELECT r.Name FROM UserRoles ur JOIN Roles r ON r.RoleId = ur.RoleId WHERE ur.UserId = @id;";
            var dt = _db.Query(sql, new[] { SqlConnectionFactory.P("@id", userId) });
            var list = new List<string>(dt.Rows.Count);
            foreach (DataRow r in dt.Rows) list.Add(Convert.ToString(r[0]));
            return list;
        }

        public IReadOnlyCollection<string> GetPermissions(int userId)
        {
            const string sql = @"
SELECT DISTINCT p.Code
FROM UserRoles ur
JOIN RolePermissions rp ON rp.RoleId = ur.RoleId
JOIN Permissions p      ON p.PermissionId = rp.PermissionId
WHERE ur.UserId = @id;";
            var dt = _db.Query(sql, new[] { SqlConnectionFactory.P("@id", userId) });
            var list = new List<string>(dt.Rows.Count);
            foreach (DataRow r in dt.Rows) list.Add(Convert.ToString(r[0]));
            return list;
        }

        private static UserAuthRecord Map(DataRow row)
        {
            return new UserAuthRecord
            {
                UserId = Convert.ToInt32(row["UserId"]),
                Username = Convert.ToString(row["Username"]),
                FullName = Convert.ToString(row["FullName"]),
                Language = Convert.ToString(row["PreferredLanguage"]),
                IsActive = Convert.ToBoolean(row["IsActive"]),
                FailedLoginCount = Convert.ToInt16(row["FailedLoginCount"]),
                LockedUntilUtc = row["LockedUntilUtc"] == DBNull.Value
                    ? (DateTime?)null : Convert.ToDateTime(row["LockedUntilUtc"]),
                MustChangePassword = Convert.ToBoolean(row["MustChangePassword"])
            };
        }
    }
}
