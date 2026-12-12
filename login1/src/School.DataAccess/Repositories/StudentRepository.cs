using System;
using System.Collections.Generic;
using System.Data;
using School.Business.Abstractions;
using School.Business.Models;

namespace School.DataAccess.Repositories
{
    /// <summary>
    /// استعلامات الطلاب والحضور — Parameters فقط، ولا بناء SQL بالنصوص المدخلة.
    /// </summary>
    public sealed class StudentRepository : IStudentRepository
    {
        private readonly SqlConnectionFactory _db;

        public StudentRepository(SqlConnectionFactory db) => _db = db;

        public IReadOnlyList<StudentRow> Search(string query, int? classRoomId, bool includeInactive)
        {
            const string sql = @"
SELECT s.StudentId, s.StudentNo, s.FullName, s.Gender, s.BirthDate, s.Phone, s.Email,
       s.Address, s.IsActive,
       cr.ClassRoomId, cr.Name AS ClassRoomName, gl.Name AS GradeLevelName,
       e.EnrollmentId,
       g.FullName AS GuardianName, g.Phone AS GuardianPhone
FROM Students s
LEFT JOIN Enrollments e ON e.StudentId = s.StudentId
     AND e.AcademicYearId = (SELECT MAX(AcademicYearId) FROM AcademicYears)
LEFT JOIN ClassRooms cr  ON cr.ClassRoomId = e.ClassRoomId
LEFT JOIN GradeLevels gl ON gl.GradeLevelId = cr.GradeLevelId
LEFT JOIN StudentGuardians sg ON sg.StudentId = s.StudentId AND sg.IsPrimary = 1
LEFT JOIN Guardians g ON g.GuardianId = sg.GuardianId
WHERE (@q = N'' OR s.FullName LIKE N'%' + @q + N'%' OR s.StudentNo LIKE N'%' + @q + N'%')
  AND (@classRoomId IS NULL OR cr.ClassRoomId = @classRoomId)
  AND (@includeInactive = 1 OR s.IsActive = 1)
ORDER BY s.StudentId;";

            var dt = _db.Query(sql, new[]
            {
                SqlConnectionFactory.P("@q", query ?? string.Empty),
                SqlConnectionFactory.P("@classRoomId", classRoomId),
                SqlConnectionFactory.P("@includeInactive", includeInactive ? 1 : 0)
            });

            var list = new List<StudentRow>(dt.Rows.Count);
            foreach (DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        public StudentRow FindById(int studentId)
        {
            const string sql = @"
SELECT s.StudentId, s.StudentNo, s.FullName, s.Gender, s.BirthDate, s.Phone, s.Email,
       s.Address, s.IsActive, cr.ClassRoomId, cr.Name AS ClassRoomName,
       gl.Name AS GradeLevelName, e.EnrollmentId,
       g.FullName AS GuardianName, g.Phone AS GuardianPhone
FROM Students s
LEFT JOIN Enrollments e ON e.StudentId = s.StudentId
     AND e.AcademicYearId = (SELECT MAX(AcademicYearId) FROM AcademicYears)
LEFT JOIN ClassRooms cr  ON cr.ClassRoomId = e.ClassRoomId
LEFT JOIN GradeLevels gl ON gl.GradeLevelId = cr.GradeLevelId
LEFT JOIN StudentGuardians sg ON sg.StudentId = s.StudentId AND sg.IsPrimary = 1
LEFT JOIN Guardians g ON g.GuardianId = sg.GuardianId
WHERE s.StudentId = @id;";

            var dt = _db.Query(sql, new[] { SqlConnectionFactory.P("@id", studentId) });
            return dt.Rows.Count == 0 ? null : Map(dt.Rows[0]);
        }

        public int Create(StudentRow s, int? classRoomId, int? academicYearId)
        {
            const string sql = @"
INSERT INTO Students (StudentNo, FullName, Gender, BirthDate, Phone, Email, Address, IsActive)
VALUES (@no, @name, @gender, @birth, @phone, @email, @address, 1);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            var id = Convert.ToInt32(_db.Scalar(sql, new[]
            {
                SqlConnectionFactory.P("@no", s.StudentNo),
                SqlConnectionFactory.P("@name", s.FullName),
                SqlConnectionFactory.P("@gender", s.Gender),
                SqlConnectionFactory.P("@birth", s.BirthDate),
                SqlConnectionFactory.P("@phone", s.Phone),
                SqlConnectionFactory.P("@email", s.Email),
                SqlConnectionFactory.P("@address", s.Address)
            }));

            if (classRoomId.HasValue && academicYearId.HasValue)
            {
                _db.Execute(@"
INSERT INTO Enrollments (StudentId, ClassRoomId, AcademicYearId) VALUES (@s, @c, @y);",
                    new[]
                    {
                        SqlConnectionFactory.P("@s", id),
                        SqlConnectionFactory.P("@c", classRoomId.Value),
                        SqlConnectionFactory.P("@y", academicYearId.Value)
                    });
            }

            return id;
        }

        public void Update(StudentRow s)
        {
            const string sql = @"
UPDATE Students
SET StudentNo = @no, FullName = @name, Gender = @gender, BirthDate = @birth,
    Phone = @phone, Email = @email, Address = @address
WHERE StudentId = @id;";
            _db.Execute(sql, new[]
            {
                SqlConnectionFactory.P("@no", s.StudentNo),
                SqlConnectionFactory.P("@name", s.FullName),
                SqlConnectionFactory.P("@gender", s.Gender),
                SqlConnectionFactory.P("@birth", s.BirthDate),
                SqlConnectionFactory.P("@phone", s.Phone),
                SqlConnectionFactory.P("@email", s.Email),
                SqlConnectionFactory.P("@address", s.Address),
                SqlConnectionFactory.P("@id", s.StudentId)
            });
        }

        public void SetActive(int studentId, bool active)
        {
            _db.Execute("UPDATE Students SET IsActive = @a WHERE StudentId = @id;", new[]
            {
                SqlConnectionFactory.P("@a", active),
                SqlConnectionFactory.P("@id", studentId)
            });
        }

        public void LinkGuardian(int studentId, string guardianName, string phone, string address, bool primary)
        {
            // إن وُجد ولي أمر بنفس الهاتف نُعيد استخدامه، وإلا ننشئ واحداً.
            var existing = phone == null ? null : _db.Scalar(
                "SELECT TOP (1) GuardianId FROM Guardians WHERE Phone = @p;",
                new[] { SqlConnectionFactory.P("@p", phone) });

            int guardianId;
            if (existing != null && existing != DBNull.Value)
            {
                guardianId = Convert.ToInt32(existing);
            }
            else
            {
                guardianId = Convert.ToInt32(_db.Scalar(
                    @"INSERT INTO Guardians (FullName, Phone, Address) VALUES (@n, @p, @a);
                      SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    new[]
                    {
                        SqlConnectionFactory.P("@n", guardianName),
                        SqlConnectionFactory.P("@p", phone),
                        SqlConnectionFactory.P("@a", address)
                    }));
            }

            _db.Execute(@"
IF NOT EXISTS (SELECT 1 FROM StudentGuardians WHERE StudentId = @s AND GuardianId = @g)
    INSERT INTO StudentGuardians (StudentId, GuardianId, IsPrimary) VALUES (@s, @g, @pr);
ELSE
    UPDATE StudentGuardians SET IsPrimary = @pr WHERE StudentId = @s AND GuardianId = @g;",
                new[]
                {
                    SqlConnectionFactory.P("@s", studentId),
                    SqlConnectionFactory.P("@g", guardianId),
                    SqlConnectionFactory.P("@pr", primary)
                });
        }

        public IReadOnlyList<AttendanceRow> GetRosterForAttendance(int classRoomId, DateTime date)
        {
            const string sql = @"
SELECT e.EnrollmentId, s.StudentNo, s.FullName AS StudentName,
       a.Status, a.Remarks
FROM Enrollments e
JOIN Students s ON s.StudentId = e.StudentId
LEFT JOIN AttendanceRecords a ON a.EnrollmentId = e.EnrollmentId AND a.[Date] = @d
WHERE e.ClassRoomId = @c AND s.IsActive = 1
ORDER BY s.FullName;";

            var dt = _db.Query(sql, new[]
            {
                SqlConnectionFactory.P("@d", date.Date),
                SqlConnectionFactory.P("@c", classRoomId)
            });

            var list = new List<AttendanceRow>(dt.Rows.Count);
            foreach (DataRow r in dt.Rows)
                list.Add(new AttendanceRow
                {
                    EnrollmentId = Convert.ToInt32(r["EnrollmentId"]),
                    StudentNo = Convert.ToString(r["StudentNo"]),
                    StudentName = Convert.ToString(r["StudentName"]),
                    Status = r["Status"] == DBNull.Value ? "Present" : Convert.ToString(r["Status"]),
                    Remarks = r["Remarks"] == DBNull.Value ? string.Empty : Convert.ToString(r["Remarks"])
                });
            return list;
        }

        public void SaveAttendance(IEnumerable<AttendanceRow> records, DateTime date, int userId)
        {
            using (var cn = _db.Create())
            using (var tx = cn.BeginTransaction())
            {
                try
                {
                    foreach (var r in records)
                    {
                        using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(@"
IF EXISTS (SELECT 1 FROM AttendanceRecords WHERE EnrollmentId = @e AND [Date] = @d)
    UPDATE AttendanceRecords SET Status = @s, Remarks = @r WHERE EnrollmentId = @e AND [Date] = @d;
ELSE
    INSERT INTO AttendanceRecords (EnrollmentId, [Date], Status, Remarks) VALUES (@e, @d, @s, @r);", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@e", r.EnrollmentId);
                            cmd.Parameters.AddWithValue("@d", date.Date);
                            cmd.Parameters.AddWithValue("@s", r.Status);
                            cmd.Parameters.AddWithValue("@r", (object)r.Remarks ?? DBNull.Value);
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

        private static StudentRow Map(DataRow r)
        {
            return new StudentRow
            {
                StudentId = Convert.ToInt32(r["StudentId"]),
                StudentNo = Convert.ToString(r["StudentNo"]),
                FullName = Convert.ToString(r["FullName"]),
                Gender = Convert.ToString(r["Gender"]),
                BirthDate = r["BirthDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["BirthDate"]),
                Phone = r["Phone"] == DBNull.Value ? null : Convert.ToString(r["Phone"]),
                Email = r["Email"] == DBNull.Value ? null : Convert.ToString(r["Email"]),
                Address = r["Address"] == DBNull.Value ? null : Convert.ToString(r["Address"]),
                IsActive = Convert.ToBoolean(r["IsActive"]),
                ClassRoomId = r["ClassRoomId"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["ClassRoomId"]),
                ClassRoomName = r["ClassRoomName"] == DBNull.Value ? null : Convert.ToString(r["ClassRoomName"]),
                GradeLevelName = r["GradeLevelName"] == DBNull.Value ? null : Convert.ToString(r["GradeLevelName"]),
                EnrollmentId = r["EnrollmentId"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["EnrollmentId"]),
                GuardianName = r["GuardianName"] == DBNull.Value ? null : Convert.ToString(r["GuardianName"]),
                GuardianPhone = r["GuardianPhone"] == DBNull.Value ? null : Convert.ToString(r["GuardianPhone"])
            };
        }
    }
}
