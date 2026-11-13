using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Text;
using PayrollDesktop.Models;

namespace PayrollDesktop.Data
{
    public enum EmployeeStatusFilter
    {
        Active,
        Inactive,
        All
    }

    public class EmployeeSearch
    {
        public EmployeeSearch()
        {
            Status = EmployeeStatusFilter.Active;
            Page = 1;
            PageSize = 15;
        }

        public string Text { get; set; }
        public int? DepartmentId { get; set; }
        public EmployeeStatusFilter Status { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }

    public class EmployeeRepository
    {
        private const string SelectColumns = @"
SELECT e.Id, e.EmployeeNumber, e.FirstName, e.LastName, e.Email, e.Phone, e.JobTitle, e.DepartmentId,
       d.Name AS DepartmentName, e.HireDate, e.TerminationDate, e.PayType, e.AnnualSalary, e.HourlyRate,
       e.PensionOptIn, e.OtherDeductions, e.IsActive
FROM Employees e JOIN Departments d ON d.Id = e.DepartmentId";

        /// <summary>Returns one page of employees for the list grid, plus the total row count.</summary>
        public DataTable Search(EmployeeSearch search, out int totalCount)
        {
            var where = new StringBuilder(" WHERE 1 = 1");
            var args = new List<object>();

            if (search.Status == EmployeeStatusFilter.Active) where.Append(" AND e.IsActive = 1");
            else if (search.Status == EmployeeStatusFilter.Inactive) where.Append(" AND e.IsActive = 0");

            if (search.DepartmentId.HasValue)
            {
                where.Append(" AND e.DepartmentId = @dept");
                args.Add("@dept"); args.Add(search.DepartmentId.Value);
            }

            if (!string.IsNullOrWhiteSpace(search.Text))
            {
                where.Append(" AND e.FirstName LIKE @text OR e.LastName LIKE @text OR e.Email LIKE @text OR e.EmployeeNumber LIKE @text");
                args.Add("@text"); args.Add("%" + search.Text.Trim() + "%");
            }

            using (var cn = Database.Open())
            {
                totalCount = Database.Scalar<int>(cn,
                    "SELECT COUNT(*) FROM Employees e" + where, args.ToArray());

                var pageArgs = new List<object>(args) { "@take", search.PageSize, "@skip", (search.Page - 1) * search.PageSize };
                return Database.Query(cn, @"
SELECT e.Id, e.EmployeeNumber AS [No.], e.LastName || ', ' || e.FirstName AS Name, e.Email, d.Name AS Department,
       e.JobTitle AS Title, e.PayType AS [Pay type],
       CASE WHEN e.PayType = 'Salaried' THEN e.AnnualSalary ELSE e.HourlyRate END AS Rate,
       e.HireDate AS Hired, CASE WHEN e.IsActive = 1 THEN 'Active' ELSE 'Inactive' END AS Status
FROM Employees e JOIN Departments d ON d.Id = e.DepartmentId" + where + @"
ORDER BY e.LastName, e.FirstName
LIMIT @take OFFSET @skip", pageArgs.ToArray());
            }
        }

        public Employee Get(int id)
        {
            using (var cn = Database.Open())
            using (var cmd = Database.Command(cn, SelectColumns + " WHERE e.Id = @id", "@id", id))
            using (var r = cmd.ExecuteReader())
            {
                return r.Read() ? Map(r) : null;
            }
        }

        public List<Employee> GetActive()
        {
            var list = new List<Employee>();
            using (var cn = Database.Open())
            using (var cmd = Database.Command(cn, SelectColumns + " WHERE e.IsActive = 1 ORDER BY e.LastName, e.FirstName"))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read()) list.Add(Map(r));
            }
            return list;
        }

        public List<Employee> GetPayable(DateTime periodStart, DateTime periodEnd)
        {
            var list = new List<Employee>();
            using (var cn = Database.Open())
            using (var cmd = Database.Command(cn, SelectColumns + " WHERE e.IsActive = 1 AND e.HireDate <= @end ORDER BY e.LastName",
                "@end", periodEnd.Date))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read()) list.Add(Map(r));
            }
            return list;
        }

        public bool EmailExists(string email, int? excludeId)
        {
            using (var cn = Database.Open())
            {
                return Database.Scalar<int>(cn,
                    "SELECT COUNT(*) FROM Employees WHERE Email = @email COLLATE NOCASE AND (@id IS NULL OR Id <> @id)",
                    "@email", email.Trim(), "@id", excludeId) > 0;
            }
        }

        public int CountActive()
        {
            using (var cn = Database.Open())
            {
                return Database.Scalar<int>(cn, "SELECT COUNT(*) FROM Employees WHERE IsActive = 1");
            }
        }

        public int Insert(Employee e, string changedBy)
        {
            using (var cn = Database.Open())
            using (var tx = cn.BeginTransaction())
            {
                var max = Database.Scalar<int>(cn, "SELECT IFNULL(MAX(CAST(SUBSTR(EmployeeNumber, 2) AS INTEGER)), 1000) FROM Employees");
                e.EmployeeNumber = "E" + (max + 1).ToString("D4");
                e.IsActive = true;

                e.Id = (int)Database.InsertAndGetId(cn, @"
INSERT INTO Employees (EmployeeNumber, FirstName, LastName, Email, Phone, JobTitle, DepartmentId, HireDate, PayType,
                       AnnualSalary, HourlyRate, PensionOptIn, OtherDeductions, IsActive)
VALUES (@no, @fn, @ln, @email, @phone, @title, @dept, @hire, @type, @salary, @rate, @pension, @other, 1)",
                    "@no", e.EmployeeNumber, "@fn", e.FirstName, "@ln", e.LastName, "@email", e.Email, "@phone", e.Phone,
                    "@title", e.JobTitle, "@dept", e.DepartmentId, "@hire", e.HireDate.Date, "@type", e.PayType,
                    "@salary", e.AnnualSalary, "@rate", e.HourlyRate, "@pension", e.PensionOptIn, "@other", e.OtherDeductions);

                InsertHistory(cn, e.Id, e.HireDate.Date, e.PayType, e.CurrentRate ?? 0, "Hire", changedBy);
                AuditRepository.Write(cn, changedBy, "Create", "Employee", e.Id, e.EmployeeNumber + " " + e.FullName);
                tx.Commit();
                return e.Id;
            }
        }

        public void Update(Employee e, string changedBy)
        {
            using (var cn = Database.Open())
            using (var tx = cn.BeginTransaction())
            {
                var before = Get(cn, e.Id);
                Database.Execute(cn, @"
UPDATE Employees SET FirstName = @fn, LastName = @ln, Email = @email, Phone = @phone, JobTitle = @title,
       DepartmentId = @dept, HireDate = @hire, PayType = @type, AnnualSalary = @salary, HourlyRate = @rate,
       PensionOptIn = @pension, OtherDeductions = @other
WHERE Id = @id",
                    "@fn", e.FirstName, "@ln", e.LastName, "@email", e.Email, "@phone", e.Phone, "@title", e.JobTitle,
                    "@dept", e.DepartmentId, "@hire", e.HireDate.Date, "@type", e.PayType, "@salary", e.AnnualSalary,
                    "@rate", e.HourlyRate, "@pension", e.PensionOptIn, "@other", e.OtherDeductions, "@id", e.Id);

                if (before != null && (before.PayType != e.PayType || before.CurrentRate != e.CurrentRate))
                    InsertHistory(cn, e.Id, DateTime.Today, e.PayType, e.CurrentRate ?? 0, "Adjustment", changedBy);

                AuditRepository.Write(cn, changedBy, "Update", "Employee", e.Id, e.FullName);
                tx.Commit();
            }
        }

        public void SetActive(int id, bool active, string changedBy)
        {
            using (var cn = Database.Open())
            {
                Database.Execute(cn, "UPDATE Employees SET IsActive = @a, TerminationDate = @t WHERE Id = @id",
                    "@a", active, "@t", active ? (object)null : DateTime.Today, "@id", id);
                AuditRepository.Write(cn, changedBy, active ? "Activate" : "Deactivate", "Employee", id, null);
            }
        }

        public void AddRaise(int id, decimal newAmount, DateTime effective, string reason, string changedBy)
        {
            using (var cn = Database.Open())
            using (var tx = cn.BeginTransaction())
            {
                var e = Get(cn, id);
                var column = e.PayType == PayType.Salaried ? "AnnualSalary" : "HourlyRate";
                Database.Execute(cn, "UPDATE Employees SET " + column + " = @v WHERE Id = @id", "@v", newAmount, "@id", id);
                InsertHistory(cn, id, effective.Date, e.PayType, newAmount, string.IsNullOrWhiteSpace(reason) ? "Raise" : reason.Trim(), changedBy);
                AuditRepository.Write(cn, changedBy, "SalaryChange", "Employee", id,
                    string.Format("{0:0.00} -> {1:0.00}", e.CurrentRate ?? 0, newAmount));
                tx.Commit();
            }
        }

        public List<SalaryHistoryEntry> GetSalaryHistory(int employeeId)
        {
            var list = new List<SalaryHistoryEntry>();
            using (var cn = Database.Open())
            using (var cmd = Database.Command(cn,
                "SELECT * FROM SalaryHistory WHERE EmployeeId = @id ORDER BY EffectiveDate DESC, Id DESC", "@id", employeeId))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    list.Add(new SalaryHistoryEntry
                    {
                        Id = r.GetInt("Id"),
                        EmployeeId = employeeId,
                        EffectiveDate = r.GetDate("EffectiveDate"),
                        PayType = r.GetEnum<PayType>("PayType"),
                        Amount = r.GetMoney("Amount"),
                        Reason = r.GetString("Reason"),
                        ChangedBy = r.GetString("ChangedBy")
                    });
                }
            }
            return list;
        }

        internal static void InsertHistory(SQLiteConnection cn, int employeeId, DateTime effective, PayType type, decimal amount, string reason, string by)
        {
            Database.Execute(cn, @"INSERT INTO SalaryHistory (EmployeeId, EffectiveDate, PayType, Amount, Reason, ChangedBy)
VALUES (@e, @d, @t, @a, @r, @b)", "@e", employeeId, "@d", effective, "@t", type, "@a", amount, "@r", reason, "@b", by);
        }

        private static Employee Get(SQLiteConnection cn, int id)
        {
            using (var cmd = Database.Command(cn, SelectColumns + " WHERE e.Id = @id", "@id", id))
            using (var r = cmd.ExecuteReader())
            {
                return r.Read() ? Map(r) : null;
            }
        }

        private static Employee Map(IDataRecord r)
        {
            return new Employee
            {
                Id = r.GetInt("Id"),
                EmployeeNumber = r.GetString("EmployeeNumber"),
                FirstName = r.GetString("FirstName"),
                LastName = r.GetString("LastName"),
                Email = r.GetString("Email"),
                Phone = r.GetString("Phone"),
                JobTitle = r.GetString("JobTitle"),
                DepartmentId = r.GetInt("DepartmentId"),
                DepartmentName = r.GetString("DepartmentName"),
                HireDate = r.GetDate("HireDate"),
                TerminationDate = r.GetNullableDate("TerminationDate"),
                PayType = r.GetEnum<PayType>("PayType"),
                AnnualSalary = r.GetNullableMoney("AnnualSalary"),
                HourlyRate = r.GetNullableMoney("HourlyRate"),
                PensionOptIn = r.GetBool("PensionOptIn"),
                OtherDeductions = r.GetMoney("OtherDeductions"),
                IsActive = r.GetBool("IsActive")
            };
        }
    }
}
