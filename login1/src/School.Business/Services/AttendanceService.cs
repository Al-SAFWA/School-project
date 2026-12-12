using System;
using System.Collections.Generic;
using System.Linq;
using School.Business.Abstractions;
using School.Business.Authorization;
using School.Business.Models;
using School.Shared.Exceptions;

namespace School.Business.Services
{
    /// <summary>
    /// الحضور: قائمة الفصل لتاريخ معين + حفظ الحالات مع منع الرموز غير المسموحة.
    /// </summary>
    public sealed class AttendanceService
    {
        public static readonly string[] AllowedStatuses = { "Present", "Late", "Absent", "Excused" };

        private readonly IStudentRepository _students;
        private readonly IAuditRepository _audit;

        public AttendanceService(IStudentRepository students, IAuditRepository audit)
        {
            _students = students ?? throw new ArgumentNullException(nameof(students));
            _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        }

        public IReadOnlyList<AttendanceRow> GetRoster(SessionUser user, int classRoomId, DateTime date)
        {
            AuthorizationGuard.Require(user, Permissions.AttendanceRead);
            if (classRoomId <= 0) throw new BusinessException("ERR_VALIDATION", user.Language);
            if (date.Date > DateTime.Today.AddDays(1))
                throw new BusinessException("ERR_VALIDATION", user.Language);
            return _students.GetRosterForAttendance(classRoomId, date.Date);
        }

        public void Save(SessionUser user, int classRoomId, DateTime date, IEnumerable<AttendanceRow> rows)
        {
            AuthorizationGuard.Require(user, Permissions.AttendanceWrite);
            if (rows == null) throw new BusinessException("ERR_VALIDATION", user.Language);

            var list = rows.Where(r => r != null).ToList();
            foreach (var r in list)
            {
                if (Array.IndexOf(AllowedStatuses, r.Status) < 0)
                    throw new BusinessException("ERR_VALIDATION", user.Language);
                if (r.Remarks != null && r.Remarks.Length > 200)
                    r.Remarks = r.Remarks.Substring(0, 200);
            }

            _students.SaveAttendance(list, date.Date, user.UserId);
            _audit.Write(user.UserId, "AttendanceRecords", classRoomId.ToString(), "UPDATE", null,
                "date=" + date.ToString("yyyy-MM-dd") + ";count=" + list.Count, null);
        }
    }
}
