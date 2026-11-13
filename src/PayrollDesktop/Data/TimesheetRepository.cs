using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using PayrollDesktop.Models;

namespace PayrollDesktop.Data
{
    public class TimesheetRepository
    {
        private static readonly string[] DayColumns = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };

        public DataTable Search(TimesheetStatus? status, int? employeeId, int? departmentId)
        {
            var where = new StringBuilder(" WHERE 1 = 1");
            var args = new List<object>();
            if (status.HasValue) { where.Append(" AND t.Status = @s"); args.Add("@s"); args.Add(status.Value.ToString()); }
            if (employeeId.HasValue) { where.Append(" AND t.EmployeeId = @e"); args.Add("@e"); args.Add(employeeId.Value); }
            if (departmentId.HasValue) { where.Append(" AND e.DepartmentId = @d"); args.Add("@d"); args.Add(departmentId.Value); }

            using (var cn = Database.Open())
            {
                return Database.Query(cn, @"
SELECT t.Id, t.WeekStart AS [Week of], e.FirstName || ' ' || e.LastName AS Employee, d.Name AS Department,
       (t.Mon + t.Tue + t.Wed + t.Thu + t.Fri + t.Sat + t.Sun) AS Hours, t.Status, t.SubmittedAt AS Submitted,
       t.ReviewedBy AS [Reviewed by]
FROM Timesheets t
JOIN Employees e ON e.Id = t.EmployeeId
JOIN Departments d ON d.Id = e.DepartmentId" + where + @"
ORDER BY t.WeekStart DESC, e.LastName", args.ToArray());
            }
        }

        public Timesheet Get(int id)
        {
            using (var cn = Database.Open())
            using (var cmd = Database.Command(cn, @"
SELECT t.*, e.FirstName || ' ' || e.LastName AS EmployeeName, e.DepartmentId
FROM Timesheets t JOIN Employees e ON e.Id = t.EmployeeId WHERE t.Id = @id", "@id", id))
            using (var r = cmd.ExecuteReader())
            {
                if (!r.Read()) return null;
                var t = new Timesheet
                {
                    Id = r.GetInt("Id"),
                    EmployeeId = r.GetInt("EmployeeId"),
                    EmployeeName = r.GetString("EmployeeName"),
                    DepartmentId = r.GetInt("DepartmentId"),
                    WeekStart = r.GetDate("WeekStart"),
                    Status = r.GetEnum<TimesheetStatus>("Status"),
                    Notes = r.GetString("Notes"),
                    RejectionReason = r.GetString("RejectionReason"),
                    SubmittedAt = r.GetNullableDate("SubmittedAt"),
                    ReviewedBy = r.GetString("ReviewedBy"),
                    ReviewedAt = r.GetNullableDate("ReviewedAt")
                };
                for (var i = 0; i < 7; i++) t.Hours[i] = r.GetMoney(DayColumns[i]);
                return t;
            }
        }

        public bool ExistsForWeek(int employeeId, DateTime weekStart, int excludeId)
        {
            using (var cn = Database.Open())
            {
                return Database.Scalar<int>(cn, "SELECT COUNT(*) FROM Timesheets WHERE EmployeeId = @e AND WeekStart = @w AND Id <> @id",
                    "@e", employeeId, "@w", weekStart.Date, "@id", excludeId) > 0;
            }
        }

        public void Save(Timesheet t, string user)
        {
            using (var cn = Database.Open())
            {
                var h = t.Hours;
                if (t.Id == 0)
                {
                    t.Id = (int)Database.InsertAndGetId(cn, @"
INSERT INTO Timesheets (EmployeeId, WeekStart, Status, Mon, Tue, Wed, Thu, Fri, Sat, Sun, Notes)
VALUES (@e, @w, @s, @h0, @h1, @h2, @h3, @h4, @h5, @h6, @n)",
                        "@e", t.EmployeeId, "@w", t.WeekStart.Date, "@s", t.Status, "@h0", h[0], "@h1", h[1], "@h2", h[2],
                        "@h3", h[3], "@h4", h[4], "@h5", h[5], "@h6", h[6], "@n", t.Notes);
                    AuditRepository.Write(cn, user, "Create", "Timesheet", t.Id, string.Format("week of {0:yyyy-MM-dd}, {1:0.##} h", t.WeekStart, t.TotalHours));
                }
                else
                {
                    Database.Execute(cn, @"
UPDATE Timesheets SET EmployeeId = @e, WeekStart = @w, Status = @s, Mon = @h0, Tue = @h1, Wed = @h2, Thu = @h3,
       Fri = @h4, Sat = @h5, Sun = @h6, Notes = @n WHERE Id = @id",
                        "@e", t.EmployeeId, "@w", t.WeekStart.Date, "@s", t.Status, "@h0", h[0], "@h1", h[1], "@h2", h[2],
                        "@h3", h[3], "@h4", h[4], "@h5", h[5], "@h6", h[6], "@n", t.Notes, "@id", t.Id);
                    AuditRepository.Write(cn, user, "Update", "Timesheet", t.Id, string.Format("{0:0.##} h", t.TotalHours));
                }
            }
        }

        public void SetStatus(int id, TimesheetStatus status, string reason, string user)
        {
            using (var cn = Database.Open())
            {
                if (status == TimesheetStatus.Submitted)
                {
                    Database.Execute(cn, "UPDATE Timesheets SET Status = @s, SubmittedAt = @at, RejectionReason = NULL WHERE Id = @id",
                        "@s", status, "@at", Database.Stamp(DateTime.Now), "@id", id);
                }
                else
                {
                    Database.Execute(cn, "UPDATE Timesheets SET Status = @s, RejectionReason = @r, ReviewedBy = @by, ReviewedAt = @at WHERE Id = @id",
                        "@s", status, "@r", reason, "@by", user, "@at", Database.Stamp(DateTime.Now), "@id", id);
                }

                var action = status == TimesheetStatus.Submitted ? "Submit" : status == TimesheetStatus.Approved ? "Approve" : "Reject";
                AuditRepository.Write(cn, user, action, "Timesheet", id, reason);
            }
        }

        /// <summary>Total approved hours per employee and week for weeks starting inside the period.</summary>
        public Dictionary<int, List<decimal>> GetApprovedWeeklyHours(DateTime start, DateTime end)
        {
            var result = new Dictionary<int, List<decimal>>();
            using (var cn = Database.Open())
            using (var cmd = Database.Command(cn, @"
SELECT EmployeeId, (Mon + Tue + Wed + Thu + Fri + Sat + Sun) AS Total FROM Timesheets
WHERE Status = 'Approved' AND WeekStart >= @s AND WeekStart <= @e", "@s", start.Date, "@e", end.Date))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    var id = r.GetInt("EmployeeId");
                    List<decimal> list;
                    if (!result.TryGetValue(id, out list)) result[id] = list = new List<decimal>();
                    list.Add(r.GetMoney("Total"));
                }
            }
            return result;
        }

        public int CountPending(int? departmentId)
        {
            using (var cn = Database.Open())
            {
                return Database.Scalar<int>(cn, @"SELECT COUNT(*) FROM Timesheets t JOIN Employees e ON e.Id = t.EmployeeId
WHERE t.Status = 'Submitted' AND (@d IS NULL OR e.DepartmentId = @d)", "@d", departmentId);
            }
        }
    }
}
