using System;

namespace School.Business.Models
{
    /// <summary>عنصر في سجل التدقيق — للعرض لصاحب صلاحية Audit.Read فقط.</summary>
    public sealed class AuditEntry
    {
        public long AuditLogId { get; set; }
        public string UserName { get; set; }
        public string EntityName { get; set; }
        public string EntityId { get; set; }
        public string Action { get; set; }
        public DateTime OccurredAtUtc { get; set; }
    }
}
