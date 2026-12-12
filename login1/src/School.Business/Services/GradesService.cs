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
    /// الدرجات والنتائج + الحسابات (المعدلات والتقديرات) — لا حساب في SQL ولا في الواجهة.
    /// لا توجد SUM/AVG في SQL — بل حقول خام تُحسب هنا.
    /// </summary>
    public sealed class GradesService
    {
        private readonly IAcademicRepository _academic;
        private readonly IAuditRepository _audit;

        public GradesService(IAcademicRepository academic, IAuditRepository audit)
        {
            _academic = academic ?? throw new ArgumentNullException(nameof(academic));
            _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        }

        public IReadOnlyList<ScoreEntryRow> GetSheet(SessionUser user, int assessmentId)
        {
            AuthorizationGuard.Require(user, Permissions.GradesRead);
            return _academic.GetScoreSheet(assessmentId);
        }

        public void SaveSheet(SessionUser user, int assessmentId, IEnumerable<ScoreEntryRow> rows)
        {
            AuthorizationGuard.Require(user, Permissions.GradesWrite);
            if (rows == null) throw new BusinessException("ERR_VALIDATION", user.Language);

            var list = rows.ToList();
            foreach (var r in list)
            {
                var error = ValidateScore(r.Score, r.MaxScore);
                if (error != null)
                    throw new BusinessException("ERR_VALIDATION:" + r.StudentName, user.Language);
            }

            _academic.SaveScores(assessmentId, list, user.UserId);
            _audit.Write(user.UserId, "Scores", assessmentId.ToString(), "UPDATE", null,
                "rows=" + list.Count, null);
        }

        /// <summary>كشف نقاط طالب: بيانات خام من Data → حساب كامل في Business.</summary>
        public StudentReport BuildReport(SessionUser user, int enrollmentId, int termId, string studentName,
                                         string studentNo, string classRoomName, string termName)
        {
            AuthorizationGuard.Require(user, Permissions.GradesRead);

            var subjects = _academic.GetRawSubjectResults(enrollmentId, termId).ToList();
            foreach (var s in subjects)
                s.Grade = Grade(s.OutOf20, user.Language);

            var report = new StudentReport
            {
                StudentName = studentName,
                StudentNo = studentNo,
                ClassRoomName = classRoomName,
                TermName = termName,
                Subjects = subjects,
                Absences = _academic.GetAttendanceCount(enrollmentId, termId, "Absent"),
                Lates = _academic.GetAttendanceCount(enrollmentId, termId, "Late")
            };

            report.GeneralAverage = GeneralAverage(subjects);
            report.GeneralGrade = Grade(report.GeneralAverage, user.Language);
            return report;
        }

        /* ==================== الحسابات (كانت ملفاً منفصلاً) ====================
           مقصودة هنا لأنها تُستعمل في هذا الصنف فقط — ملف أقل = مشروع أبسط.
           ==================================================================== */

        /// <summary>متوسط مادة موحَّد إلى 20: (Σ score/max × weight) ÷ Σ weight × 20</summary>
        public static decimal SubjectAverage20(decimal weightedSum, decimal totalWeight)
            => totalWeight <= 0 ? 0m : Math.Round(weightedSum / totalWeight * 20m, 2, MidpointRounding.AwayFromZero);

        /// <summary>المعدل العام = Σ(معدل المادة × المعامل) ÷ Σ(المعاملات)</summary>
        public static decimal GeneralAverage(IEnumerable<StudentSubjectResult> subjects)
        {
            if (subjects == null) return 0m;
            decimal num = 0m, den = 0m;
            foreach (var s in subjects)
            {
                if (s.Coefficient <= 0) continue;
                num += s.OutOf20 * s.Coefficient;
                den += s.Coefficient;
            }
            return den == 0m ? 0m : Math.Round(num / den, 2, MidpointRounding.AwayFromZero);
        }

        /// <summary>التقدير: عربي (ممتاز…) أو حروف فرنسية (A+…F) حسب لغة الواجهة.</summary>
        public static string Grade(decimal outOf20, string lang)
        {
            if (string.Equals(lang, "fr", StringComparison.OrdinalIgnoreCase))
            {
                var pct = outOf20 * 5m;
                if (pct >= 90m) return "A+";
                if (pct >= 80m) return "A";
                if (pct >= 70m) return "B+";
                if (pct >= 60m) return "B";
                if (pct >= 50m) return "C+";
                if (pct >= 40m) return "C";
                if (pct >= 30m) return "D";
                return "F";
            }
            if (outOf20 >= 16m) return "ممتاز";
            if (outOf20 >= 14m) return "جيد جداً";
            if (outOf20 >= 12m) return "جيد";
            if (outOf20 >= 10m) return "مقبول";
            return "راسب";
        }

        /// <summary>التقدير بالعربية فقط — يُستعمل للتقارير المطبوعة الرسمية.</summary>
        public static string ArabicGrade(decimal outOf20) => Grade(outOf20, "ar");

        /// <summary>التقدير بالحروف الفرنسية فقط (A+ … F).</summary>
        public static string LetterGrade(decimal outOf20) => Grade(outOf20, "fr");

        /// <summary>ترتيب قائمة تقارير تنازلياً بالمعدل العام وإرجاعها.</summary>
        public static List<StudentReport> Rank(IEnumerable<StudentReport> reports)
        {
            if (reports == null) return new List<StudentReport>();
            var list = new List<StudentReport>(reports);
            list.Sort((a, b) => b.GeneralAverage.CompareTo(a.GeneralAverage));
            return list;
        }

        /// <summary>التحقق من نقطة: null = صحيحة، أو رمز خطأ.</summary>
        public static string ValidateScore(decimal? score, decimal maxScore)
        {
            if (score == null) return null;
            return (score < 0m || score > maxScore) ? "ERR_VALIDATION" : null;
        }
    }
}
