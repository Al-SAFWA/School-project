using System;
using System.Collections.Generic;
using System.Data;
using School.Business.Abstractions;
using School.Business.Models;

namespace School.DataAccess.Repositories
{
    /// <summary>
    /// البيانات الأكاديمية: القوائم المرجعية، أوراق الدرجات، والنتائج الخام.
    /// لا تحسب هذه الطبقة أي معدل — تُرجع مبالغ وأوزان فقط (Business يحسب).
    /// </summary>
    public sealed class AcademicRepository : IAcademicRepository
    {
        private readonly SqlConnectionFactory _db;

        public AcademicRepository(SqlConnectionFactory db) => _db = db;

        public IReadOnlyList<KeyValuePair<int, string>> GetAcademicYears()
            => Lookup("SELECT AcademicYearId, Name FROM AcademicYears ORDER BY StartDate DESC;");

        public IReadOnlyList<KeyValuePair<int, string>> GetTerms(int academicYearId)
            => Lookup("SELECT TermId, Name FROM Terms WHERE AcademicYearId = @id ORDER BY SequenceNo;", academicYearId);

        public IReadOnlyList<KeyValuePair<int, string>> GetGradeLevels()
            => Lookup("SELECT GradeLevelId, Name FROM GradeLevels ORDER BY OrderNo;");

        public IReadOnlyList<KeyValuePair<int, string>> GetClassRooms(int academicYearId)
            => Lookup(@"SELECT cr.ClassRoomId,
                               gl.Name + N' - ' + cr.Name AS Name
                        FROM ClassRooms cr
                        JOIN GradeLevels gl ON gl.GradeLevelId = cr.GradeLevelId
                        WHERE cr.AcademicYearId = @id
                        ORDER BY gl.OrderNo, cr.Name;", academicYearId);

        public IReadOnlyList<KeyValuePair<int, string>> GetSubjects()
            => Lookup("SELECT SubjectId, Name FROM Subjects ORDER BY Name;");

        public decimal? GetSubjectCoefficient(int subjectId)
        {
            var v = _db.Scalar("SELECT Coefficient FROM Subjects WHERE SubjectId = @id;",
                new[] { SqlConnectionFactory.P("@id", subjectId) });
            return v == null || v == DBNull.Value ? (decimal?)null : Convert.ToDecimal(v);
        }

        public IReadOnlyList<KeyValuePair<int, string>> GetAssessments(int classRoomId, int termId)
        {
            const string sql = @"
SELECT a.AssessmentId,
       sub.Name + N' — ' + a.Title + N' (/' + CAST(a.MaxScore AS NVARCHAR(10)) + N')' AS Name
FROM Assessments a
JOIN TeachingAssignments ta ON ta.TeachingAssignmentId = a.TeachingAssignmentId
JOIN Subjects sub ON sub.SubjectId = ta.SubjectId
WHERE ta.ClassRoomId = @c AND a.TermId = @t
ORDER BY sub.Name, a.Title;";

            var dt = _db.Query(sql, new[]
            {
                SqlConnectionFactory.P("@c", classRoomId),
                SqlConnectionFactory.P("@t", termId)
            });
            return MapLookup(dt);
        }

        public IReadOnlyList<ScoreEntryRow> GetScoreSheet(int assessmentId)
        {
            const string sql = @"
SELECT e.EnrollmentId, a.AssessmentId, s.StudentNo, s.FullName AS StudentName,
       sc.Score, a.MaxScore
FROM Assessments a
JOIN TeachingAssignments ta ON ta.TeachingAssignmentId = a.TeachingAssignmentId
JOIN Enrollments e ON e.ClassRoomId = ta.ClassRoomId
JOIN Students s ON s.StudentId = e.StudentId AND s.IsActive = 1
LEFT JOIN Scores sc ON sc.AssessmentId = a.AssessmentId AND sc.EnrollmentId = e.EnrollmentId
WHERE a.AssessmentId = @a
ORDER BY s.FullName;";

            var dt = _db.Query(sql, new[] { SqlConnectionFactory.P("@a", assessmentId) });
            var list = new List<ScoreEntryRow>(dt.Rows.Count);
            foreach (DataRow r in dt.Rows)
                list.Add(new ScoreEntryRow
                {
                    EnrollmentId = Convert.ToInt32(r["EnrollmentId"]),
                    AssessmentId = Convert.ToInt32(r["AssessmentId"]),
                    StudentNo = Convert.ToString(r["StudentNo"]),
                    StudentName = Convert.ToString(r["StudentName"]),
                    Score = r["Score"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(r["Score"]),
                    MaxScore = Convert.ToDecimal(r["MaxScore"])
                });
            return list;
        }

        public void SaveScores(int assessmentId, IEnumerable<ScoreEntryRow> rows, int userId)
        {
            using (var cn = _db.Create())
            using (var tx = cn.BeginTransaction())
            {
                try
                {
                    foreach (var r in rows)
                    {
                        if (r.Score == null) continue;
                        using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(@"
IF EXISTS (SELECT 1 FROM Scores WHERE AssessmentId = @a AND EnrollmentId = @e)
    UPDATE Scores SET Score = @s, RecordedBy = @u, RecordedAt = SYSUTCDATETIME()
    WHERE AssessmentId = @a AND EnrollmentId = @e;
ELSE
    INSERT INTO Scores (AssessmentId, EnrollmentId, Score, RecordedBy)
    VALUES (@a, @e, @s, @u);", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@a", assessmentId);
                            cmd.Parameters.AddWithValue("@e", r.EnrollmentId);
                            cmd.Parameters.AddWithValue("@s", r.Score.Value);
                            cmd.Parameters.AddWithValue("@u", userId);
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

        /// <summary>
        /// يرجع: اسم المادة، المعامل، Σ(score/max × weight)، Σ(weight).
        /// الحساب النهائي (على 20) في Business.
        /// </summary>
        public IReadOnlyList<StudentSubjectResult> GetRawSubjectResults(int enrollmentId, int termId)
        {
            const string sql = @"
SELECT sub.Name AS SubjectName,
       sub.Coefficient,
       SUM((sc.Score / a.MaxScore) * a.Weight) AS WeightedSum,
       SUM(a.Weight)                           AS TotalWeight
FROM Scores sc
JOIN Assessments a ON a.AssessmentId = sc.AssessmentId
JOIN TeachingAssignments ta ON ta.TeachingAssignmentId = a.TeachingAssignmentId
JOIN Subjects sub ON sub.SubjectId = ta.SubjectId
WHERE sc.EnrollmentId = @e AND a.TermId = @t
GROUP BY sub.Name, sub.Coefficient
ORDER BY sub.Name;";

            var dt = _db.Query(sql, new[]
            {
                SqlConnectionFactory.P("@e", enrollmentId),
                SqlConnectionFactory.P("@t", termId)
            });

            var list = new List<StudentSubjectResult>(dt.Rows.Count);
            foreach (DataRow r in dt.Rows)
            {
                var result = new StudentSubjectResult
                {
                    SubjectName = Convert.ToString(r["SubjectName"]),
                    Coefficient = Convert.ToDecimal(r["Coefficient"]),
                    WeightedScore = Convert.ToDecimal(r["WeightedSum"]),
                    TotalWeight = Convert.ToDecimal(r["TotalWeight"])
                };
                result.Average = result.TotalWeight == 0m ? 0m : result.WeightedScore / result.TotalWeight;
                result.OutOf20 = Math.Round(result.Average * 20m, 2, MidpointRounding.AwayFromZero);
                list.Add(result);
            }
            return list;
        }

        public int GetAttendanceCount(int enrollmentId, int termId, string status)
        {
            const string sql = @"
SELECT COUNT(*)
FROM AttendanceRecords a
JOIN Terms t ON t.TermId = @t
JOIN AcademicYears y ON y.AcademicYearId = t.AcademicYearId
WHERE a.EnrollmentId = @e AND a.Status = @s
  AND a.[Date] >= y.StartDate AND a.[Date] <= y.EndDate;";

            var v = _db.Scalar(sql, new[]
            {
                SqlConnectionFactory.P("@e", enrollmentId),
                SqlConnectionFactory.P("@t", termId),
                SqlConnectionFactory.P("@s", status)
            });
            return v == null || v == DBNull.Value ? 0 : Convert.ToInt32(v);
        }

        /* ------------------------------- Helpers ------------------------------ */
        private IReadOnlyList<KeyValuePair<int, string>> Lookup(string sql, int? id = null)
        {
            var parameters = id.HasValue
                ? new[] { SqlConnectionFactory.P("@id", id.Value) }
                : null;
            return MapLookup(_db.Query(sql, parameters));
        }

        private static IReadOnlyList<KeyValuePair<int, string>> MapLookup(DataTable dt)
        {
            var list = new List<KeyValuePair<int, string>>(dt.Rows.Count);
            foreach (DataRow r in dt.Rows)
                list.Add(new KeyValuePair<int, string>(
                    Convert.ToInt32(r[0]), Convert.ToString(r[1])));
            return list;
        }
    }
}
