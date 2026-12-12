using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using School.Business.Abstractions;
using School.Business.Authorization;
using School.Business.Models;
using School.Shared.Exceptions;

namespace School.Business.Services
{
    /// <summary>
    /// منطق إدارة الطلاب: التحقق من المدخلات + التحقق من الصلاحيات + التدقيق.
    /// العمليات الحسابية هنا، والوصول للقاعدة عبر IStudentRepository فقط.
    /// </summary>
    public sealed class StudentsService
    {
        private static readonly Regex PhoneRegex = new Regex(@"^[0-9+\-\s()]{6,25}$", RegexOptions.Compiled);

        private readonly IStudentRepository _students;
        private readonly IAuditRepository _audit;

        public StudentsService(IStudentRepository students, IAuditRepository audit)
        {
            _students = students ?? throw new ArgumentNullException(nameof(students));
            _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        }

        public IReadOnlyList<StudentRow> Search(SessionUser user, string query, int? classRoomId, bool includeInactive = false)
        {
            AuthorizationGuard.Require(user, Permissions.StudentsRead);
            query = (query ?? string.Empty).Trim();
            if (query.Length > 100) query = query.Substring(0, 100);
            return _students.Search(query, classRoomId, includeInactive);
        }

        public StudentRow Get(SessionUser user, int studentId)
        {
            AuthorizationGuard.Require(user, Permissions.StudentsRead);
            var row = _students.FindById(studentId);
            if (row == null) throw new BusinessException("ERR_NOT_FOUND", user.Language);
            return row;
        }

        public int Create(SessionUser user, StudentRow student, int? classRoomId, int? academicYearId)
        {
            AuthorizationGuard.Require(user, Permissions.StudentsWrite);
            Validate(student, user.Language);

            var id = _students.Create(student, classRoomId, academicYearId);
            _audit.Write(user.UserId, "Students", id.ToString(), "INSERT", null, student.FullName, null);
            return id;
        }

        public void Update(SessionUser user, StudentRow student)
        {
            AuthorizationGuard.Require(user, Permissions.StudentsWrite);
            if (student == null || student.StudentId <= 0)
                throw new BusinessException("ERR_NOT_FOUND", user.Language);
            Validate(student, user.Language);

            _students.Update(student);
            _audit.Write(user.UserId, "Students", student.StudentId.ToString(), "UPDATE", null, student.FullName, null);
        }

        /// <summary>حذف منطقي فقط (تنشيط/تعطيل) — لا حذف فيزيائي من التطبيق.</summary>
        public void SetActive(SessionUser user, int studentId, bool active)
        {
            AuthorizationGuard.Require(user, Permissions.StudentsDelete);
            _students.SetActive(studentId, active);
            _audit.Write(user.UserId, "Students", studentId.ToString(), "UPDATE",
                active ? "inactive" : "active", active ? "active" : "inactive", null);
        }

        public void LinkGuardian(SessionUser user, int studentId, string name, string phone, string address, bool primary)
        {
            AuthorizationGuard.Require(user, Permissions.StudentsWrite);
            if (string.IsNullOrWhiteSpace(name) || name.Trim().Length < 3)
                throw new BusinessException("ERR_VALIDATION", user.Language);

            _students.LinkGuardian(studentId, name.Trim(), phone?.Trim(), address?.Trim(), primary);
        }

        /* ------------------------- التحقق من المدخلات ------------------------ */
        private static void Validate(StudentRow s, string lang)
        {
            if (s == null) throw new BusinessException("ERR_VALIDATION", lang);
            if (string.IsNullOrWhiteSpace(s.StudentNo)) throw new BusinessException("ERR_VALIDATION", lang);
            if (string.IsNullOrWhiteSpace(s.FullName) || s.FullName.Trim().Length < 3)
                throw new BusinessException("ERR_VALIDATION", lang);
            if (s.Gender != "ذكر" && s.Gender != "أنثى")
                throw new BusinessException("ERR_VALIDATION", lang);
            if (!string.IsNullOrWhiteSpace(s.Phone) && !PhoneRegex.IsMatch(s.Phone))
                throw new BusinessException("ERR_VALIDATION", lang);
            if (s.BirthDate.HasValue && s.BirthDate.Value > DateTime.Today)
                throw new BusinessException("ERR_VALIDATION", lang);
            if (s.Email != null && s.Email.Length > 120)
                throw new BusinessException("ERR_VALIDATION", lang);

            s.StudentNo = s.StudentNo.Trim();
            s.FullName = s.FullName.Trim();
        }
    }
}
