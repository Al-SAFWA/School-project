using System;
using System.Collections.Generic;
using System.Data;
using School.Business.Abstractions;
using School.Business.Models;

namespace School.DataAccess.Repositories
{
    /// <summary>
    /// سجل التدقيق: INSERT فقط من التطبيق (DENY DELETE على مستوى SQL).
    /// OldValues/NewValues هنا JSON نصي للتدقيق فقط — وليست بيانات أعمال.
    /// </summary>
    public sealed class AuditRepository : IAuditRepository
    {
        private const int MaxPayload = 4000;
        private readonly SqlConnectionFactory _db;

        public AuditRepository(SqlConnectionFactory db) => _db = db;

        public void Write(int? userId, string entity, string entityId, string action,
                          string oldValues, string newValues, string ipAddress)
        {
            const string sql = @"
INSERT INTO AuditLog (UserId, EntityName, EntityId, Action, OldValues, NewValues, IPAddress)
VALUES (@u, @e, @id, @a, @old, @new, @ip);";

            _db.Execute(sql, new[]
            {
                SqlConnectionFactory.P("@u", userId),
                SqlConnectionFactory.P("@e", Truncate(entity, 60)),
                SqlConnectionFactory.P("@id", Truncate(entityId, 40)),
                SqlConnectionFactory.P("@a", action),
                SqlConnectionFactory.P("@old", Truncate(oldValues, MaxPayload)),
                SqlConnectionFactory.P("@new", Truncate(newValues, MaxPayload)),
                SqlConnectionFactory.P("@ip", Truncate(ipAddress, 45))
            });
        }

        public IReadOnlyList<AuditEntry> ReadRecent(int take)
        {
            if (take <= 0 || take > 500) take = 100;
            var dt = _db.Query(
                @"SELECT TOP (@take) a.AuditLogId, ISNULL(u.FullName, N'system') AS UserName,
                         a.EntityName, a.EntityId, a.Action, a.OccurredAtUtc
                  FROM AuditLog a LEFT JOIN Users u ON u.UserId = a.UserId
                  ORDER BY a.AuditLogId DESC;",
                new[] { SqlConnectionFactory.P("@take", take) });

            var list = new List<AuditEntry>(dt.Rows.Count);
            foreach (DataRow r in dt.Rows)
                list.Add(new AuditEntry
                {
                    AuditLogId = Convert.ToInt64(r["AuditLogId"]),
                    UserName = Convert.ToString(r["UserName"]),
                    EntityName = Convert.ToString(r["EntityName"]),
                    EntityId = Convert.ToString(r["EntityId"]),
                    Action = Convert.ToString(r["Action"]),
                    OccurredAtUtc = Convert.ToDateTime(r["OccurredAtUtc"])
                });
            return list;
        }

        private static string Truncate(string value, int max)
        {
            if (string.IsNullOrEmpty(value)) return null;
            return value.Length <= max ? value : value.Substring(0, max);
        }
    }
}
