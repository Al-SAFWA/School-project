using System;

namespace School.Business.Models
{
    /// <summary>الطالب كما تعرضه الواجهة.</summary>
    public sealed class StudentRow
    {
        public int StudentId { get; set; }
        public string StudentNo { get; set; }
        public string FullName { get; set; }
        public string Gender { get; set; }
        public DateTime? BirthDate { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public bool IsActive { get; set; }
        public string ClassRoomName { get; set; }
        public string GradeLevelName { get; set; }
        public int? ClassRoomId { get; set; }
        public int? EnrollmentId { get; set; }
        public string GuardianName { get; set; }
        public string GuardianPhone { get; set; }
    }

    /// <summary>حالة الحضور في تقويم يومي.</summary>
    public sealed class AttendanceRow
    {
        public int EnrollmentId { get; set; }
        public string StudentNo { get; set; }
        public string StudentName { get; set; }
        public string Status { get; set; }      // Present / Late / Absent / Excused / null
        public string Remarks { get; set; }
    }

    /// <summary>صف في شاشة إدخال الدرجات.</summary>
    public sealed class ScoreEntryRow
    {
        public int EnrollmentId { get; set; }
        public int AssessmentId { get; set; }
        public string StudentNo { get; set; }
        public string StudentName { get; set; }
        public decimal? Score { get; set; }
        public decimal MaxScore { get; set; }
    }

    /// <summary>نتيجة طالب في مادة (تُحسب في Business لا في SQL).</summary>
    public sealed class StudentSubjectResult
    {
        public string SubjectName { get; set; }
        public decimal Coefficient { get; set; }
        public decimal WeightedScore { get; set; }   // مجموع (النقطة × وزن التقييم)
        public decimal TotalWeight { get; set; }
        public decimal Average { get; set; }         // WeightedScore / TotalWeight
        public decimal OutOf20 { get; set; }         // موحَّد إلى 20
        public string Grade { get; set; }            // ممتاز / جيد ... أو Lettre (A+, A,...)
    }

    /// <summary>كشف نقاط كامل مع المعدل العام والتقدير.</summary>
    public sealed class StudentReport
    {
        public string StudentName { get; set; }
        public string StudentNo { get; set; }
        public string ClassRoomName { get; set; }
        public string TermName { get; set; }
        public System.Collections.Generic.List<StudentSubjectResult> Subjects { get; set; }
        public decimal GeneralAverage { get; set; }  // على 20
        public string GeneralGrade { get; set; }
        public int Absences { get; set; }
        public int Lates { get; set; }

        /// <summary>ناجح إذا بلغ المعدل العام 10/20 أو أكثر.</summary>
        public bool IsPassed => GeneralAverage >= 10m;

        public StudentReport()
        {
            Subjects = new System.Collections.Generic.List<StudentSubjectResult>();
        }
    }
}

namespace School.Business.Models
{
    /// <summary>رقم واحد في لوحة التحكم (طلاب/غياب/فواتير...).</summary>
    public sealed class DashboardCard
    {
        public string Key { get; set; }
        public int Value { get; set; }
    }
}
