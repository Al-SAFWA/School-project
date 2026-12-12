using System;
using System.Collections.Generic;
using System.Data;
using School.Business.Abstractions;
using School.Business.Models;

namespace School.DataAccess.Repositories
{
    /// <summary>أرقام لوحة التحكم — COUNT فقط (لا منطق عمل).</summary>
    public sealed class DashboardRepository : IDashboardRepository
    {
        private readonly SqlConnectionFactory _db;

        public DashboardRepository(SqlConnectionFactory db) => _db = db;

        public IReadOnlyList<DashboardCard> GetCards()
        {
            const string sql = @"
SELECT
  (SELECT COUNT(*) FROM Students WHERE IsActive = 1)                                          AS Students,
  (SELECT COUNT(*) FROM Employees WHERE IsActive = 1)                                         AS Employees,
  (SELECT COUNT(*) FROM ClassRooms WHERE AcademicYearId = (SELECT MAX(AcademicYearId) FROM AcademicYears)) AS Classes,
  (SELECT COUNT(*) FROM Subjects)                                                             AS Subjects,
  (SELECT COUNT(*) FROM AttendanceRecords WHERE [Date] = CAST(GETDATE() AS DATE) AND Status = N'Absent') AS AbsentToday,
  (SELECT COUNT(*) FROM Invoices WHERE Status IN (N'Unpaid', N'Partial'))                      AS OpenInvoices;";

            var dt = _db.Query(sql);
            var list = new List<DashboardCard>();
            if (dt.Rows.Count == 0) return list;

            var row = dt.Rows[0];
            foreach (DataColumn col in dt.Columns)
            {
                list.Add(new DashboardCard
                {
                    Key = col.ColumnName,
                    Value = row[col] == DBNull.Value ? 0 : Convert.ToInt32(row[col])
                });
            }
            return list;
        }
    }
}
