using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using PayrollDesktop.Models;

namespace PayrollDesktop.Data
{
    public class PayRunRepository
    {
        private const string PayslipSelect = @"
SELECT p.*, e.EmployeeNumber, e.FirstName || ' ' || e.LastName AS EmployeeName, e.JobTitle, d.Name AS DepartmentName,
       r.Name AS PayRunName, r.PeriodStart, r.PeriodEnd, r.PayDate, r.Status AS PayRunStatus
FROM Payslips p
JOIN Employees e ON e.Id = p.EmployeeId
JOIN Departments d ON d.Id = e.DepartmentId
JOIN PayRuns r ON r.Id = p.PayRunId";

        public DataTable GetList()
        {
            using (var cn = Database.Open())
            {
                return Database.Query(cn, @"
SELECT r.Id, r.Name, r.PeriodStart AS [Period start], r.PeriodEnd AS [Period end], r.PayDate AS [Pay date], r.Status,
       (SELECT COUNT(*) FROM Payslips p WHERE p.PayRunId = r.Id) AS Payslips,
       (SELECT IFNULL(SUM(Gross), 0) FROM Payslips p WHERE p.PayRunId = r.Id) AS Gross,
       (SELECT IFNULL(SUM(Net), 0) FROM Payslips p WHERE p.PayRunId = r.Id) AS Net
FROM PayRuns r ORDER BY r.PeriodStart DESC");
            }
        }

        public PayRun Get(int id)
        {
            using (var cn = Database.Open())
            using (var cmd = Database.Command(cn, "SELECT * FROM PayRuns WHERE Id = @id", "@id", id))
            using (var r = cmd.ExecuteReader())
            {
                return r.Read() ? Map(r) : null;
            }
        }

        public PayRun GetLatest(PayRunStatus status)
        {
            using (var cn = Database.Open())
            using (var cmd = Database.Command(cn, "SELECT * FROM PayRuns WHERE Status = @s ORDER BY PeriodStart DESC LIMIT 1", "@s", status))
            using (var r = cmd.ExecuteReader())
            {
                return r.Read() ? Map(r) : null;
            }
        }

        public PayRun GetNextUnpaid()
        {
            using (var cn = Database.Open())
            using (var cmd = Database.Command(cn, "SELECT * FROM PayRuns WHERE Status <> 'Paid' ORDER BY PayDate LIMIT 1"))
            using (var r = cmd.ExecuteReader())
            {
                return r.Read() ? Map(r) : null;
            }
        }

        public bool Overlaps(DateTime start, DateTime end)
        {
            using (var cn = Database.Open())
            {
                return Database.Scalar<int>(cn, "SELECT COUNT(*) FROM PayRuns WHERE PeriodStart <= @e AND PeriodEnd >= @s",
                    "@s", start.Date, "@e", end.Date) > 0;
            }
        }

        public DateTime? GetLastPeriodEnd()
        {
            using (var cn = Database.Open())
            {
                var value = Database.Scalar<string>(cn, "SELECT MAX(PeriodEnd) FROM PayRuns");
                return string.IsNullOrEmpty(value) ? (DateTime?)null : DateTime.Parse(value);
            }
        }

        public int Insert(PayRun run, string user)
        {
            using (var cn = Database.Open())
            {
                run.Id = (int)Database.InsertAndGetId(cn, @"
INSERT INTO PayRuns (Name, PeriodStart, PeriodEnd, PayDate, Status, CreatedBy) VALUES (@n, @s, @e, @p, @st, @by)",
                    "@n", run.Name, "@s", run.PeriodStart.Date, "@e", run.PeriodEnd.Date, "@p", run.PayDate.Date,
                    "@st", run.Status, "@by", user);
                AuditRepository.Write(cn, user, "Create", "PayRun", run.Id, run.Name);
                return run.Id;
            }
        }

        public void ReplacePayslips(int payRunId, IList<Payslip> payslips, string user)
        {
            using (var cn = Database.Open())
            using (var tx = cn.BeginTransaction())
            {
                Database.Execute(cn, "DELETE FROM Payslips WHERE PayRunId = @id", "@id", payRunId);
                decimal gross = 0;
                foreach (var p in payslips)
                {
                    InsertPayslip(cn, payRunId, p);
                    gross += p.Gross;
                }
                Database.Execute(cn, "UPDATE PayRuns SET Status = 'Calculated', CalculatedAt = @at WHERE Id = @id",
                    "@at", Database.Stamp(DateTime.Now), "@id", payRunId);
                AuditRepository.Write(cn, user, "Calculate", "PayRun", payRunId,
                    string.Format("{0} payslips, gross {1:0.00}", payslips.Count, gross));
                tx.Commit();
            }
        }

        internal static void InsertPayslip(SQLiteConnection cn, int payRunId, Payslip p)
        {
            Database.Execute(cn, @"
INSERT INTO Payslips (PayRunId, EmployeeId, PayType, Rate, RegularHours, OvertimeHours, Gross, IncomeTax,
                      SocialContribution, Pension, OtherDeductions, Net)
VALUES (@r, @e, @t, @rate, @rh, @oh, @g, @tax, @soc, @pen, @oth, @net)",
                "@r", payRunId, "@e", p.EmployeeId, "@t", p.PayType, "@rate", p.Rate, "@rh", p.RegularHours,
                "@oh", p.OvertimeHours, "@g", p.Gross, "@tax", p.IncomeTax, "@soc", p.SocialContribution,
                "@pen", p.Pension, "@oth", p.OtherDeductions, "@net", p.Net);
        }

        public void SetStatus(int id, PayRunStatus status, string user)
        {
            using (var cn = Database.Open())
            {
                var stamp = Database.Stamp(DateTime.Now);
                if (status == PayRunStatus.Approved)
                    Database.Execute(cn, "UPDATE PayRuns SET Status = @s, ApprovedBy = @by, ApprovedAt = @at WHERE Id = @id",
                        "@s", status, "@by", user, "@at", stamp, "@id", id);
                else if (status == PayRunStatus.Paid)
                    Database.Execute(cn, "UPDATE PayRuns SET Status = @s, PaidAt = @at WHERE Id = @id",
                        "@s", status, "@at", stamp, "@id", id);
                else
                    Database.Execute(cn, "UPDATE PayRuns SET Status = @s WHERE Id = @id", "@s", status, "@id", id);

                AuditRepository.Write(cn, user, status == PayRunStatus.Paid ? "MarkPaid" : status.ToString(), "PayRun", id, null);
            }
        }

        public void Delete(int id, string user)
        {
            using (var cn = Database.Open())
            {
                Database.Execute(cn, "DELETE FROM PayRuns WHERE Id = @id", "@id", id);
                AuditRepository.Write(cn, user, "Delete", "PayRun", id, null);
            }
        }

        public List<Payslip> GetPayslips(int payRunId)
        {
            return ReadPayslips(PayslipSelect + " WHERE p.PayRunId = @id ORDER BY e.LastName, e.FirstName", "@id", payRunId);
        }

        public List<Payslip> GetPayslipsForEmployee(int employeeId, bool finalisedOnly)
        {
            var sql = PayslipSelect + " WHERE p.EmployeeId = @id";
            if (finalisedOnly) sql += " AND r.Status IN ('Approved', 'Paid')";
            return ReadPayslips(sql + " ORDER BY r.PeriodStart DESC", "@id", employeeId);
        }

        public Payslip GetPayslip(int id)
        {
            var list = ReadPayslips(PayslipSelect + " WHERE p.Id = @id", "@id", id);
            return list.Count == 0 ? null : list[0];
        }

        public DataTable GetCostByDepartment(DateTime from, DateTime to)
        {
            using (var cn = Database.Open())
            {
                return Database.Query(cn, @"
SELECT d.Name AS Department, COUNT(DISTINCT p.EmployeeId) AS Employees, COUNT(*) AS Payslips,
       ROUND(SUM(p.Gross), 2) AS Gross, ROUND(SUM(p.IncomeTax), 2) AS [Income tax],
       ROUND(SUM(p.SocialContribution), 2) AS Social, ROUND(SUM(p.Pension), 2) AS Pension,
       ROUND(SUM(p.OtherDeductions), 2) AS Other, ROUND(SUM(p.Net), 2) AS Net
FROM Payslips p
JOIN PayRuns r ON r.Id = p.PayRunId
JOIN Employees e ON e.Id = p.EmployeeId
JOIN Departments d ON d.Id = e.DepartmentId
WHERE r.Status IN ('Approved', 'Paid') AND r.PeriodStart >= @f AND r.PeriodEnd <= @t
GROUP BY d.Name ORDER BY d.Name", "@f", from.Date, "@t", to.Date);
            }
        }

        private static List<Payslip> ReadPayslips(string sql, params object[] args)
        {
            var list = new List<Payslip>();
            using (var cn = Database.Open())
            using (var cmd = Database.Command(cn, sql, args))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    list.Add(new Payslip
                    {
                        Id = r.GetInt("Id"),
                        PayRunId = r.GetInt("PayRunId"),
                        EmployeeId = r.GetInt("EmployeeId"),
                        EmployeeNumber = r.GetString("EmployeeNumber"),
                        EmployeeName = r.GetString("EmployeeName"),
                        DepartmentName = r.GetString("DepartmentName"),
                        JobTitle = r.GetString("JobTitle"),
                        PayType = r.GetEnum<PayType>("PayType"),
                        Rate = r.GetNullableMoney("Rate"),
                        RegularHours = r.GetMoney("RegularHours"),
                        OvertimeHours = r.GetMoney("OvertimeHours"),
                        Gross = r.GetMoney("Gross"),
                        IncomeTax = r.GetMoney("IncomeTax"),
                        SocialContribution = r.GetMoney("SocialContribution"),
                        Pension = r.GetMoney("Pension"),
                        OtherDeductions = r.GetMoney("OtherDeductions"),
                        Net = r.GetMoney("Net"),
                        PayRunName = r.GetString("PayRunName"),
                        PeriodStart = r.GetDate("PeriodStart"),
                        PeriodEnd = r.GetDate("PeriodEnd"),
                        PayDate = r.GetDate("PayDate"),
                        PayRunStatus = r.GetEnum<PayRunStatus>("PayRunStatus")
                    });
                }
            }
            return list;
        }

        private static PayRun Map(IDataRecord r)
        {
            return new PayRun
            {
                Id = r.GetInt("Id"),
                Name = r.GetString("Name"),
                PeriodStart = r.GetDate("PeriodStart"),
                PeriodEnd = r.GetDate("PeriodEnd"),
                PayDate = r.GetDate("PayDate"),
                Status = r.GetEnum<PayRunStatus>("Status"),
                CreatedBy = r.GetString("CreatedBy"),
                CalculatedAt = r.GetNullableDate("CalculatedAt"),
                ApprovedBy = r.GetString("ApprovedBy"),
                ApprovedAt = r.GetNullableDate("ApprovedAt"),
                PaidAt = r.GetNullableDate("PaidAt")
            };
        }
    }
}
