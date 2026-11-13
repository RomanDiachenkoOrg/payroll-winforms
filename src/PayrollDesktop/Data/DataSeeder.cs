using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using PayrollDesktop.Calculation;
using PayrollDesktop.Models;
using PayrollDesktop.Services;

namespace PayrollDesktop.Data
{
    /// <summary>
    /// Fills a new database with a demo company. Dates are relative to today:
    /// two paid months, a draft pay run for the current month and recent timesheets.
    /// </summary>
    internal class DataSeeder
    {
        public const string DemoPassword = "Passw0rd!";

        private readonly SQLiteConnection _cn;
        private readonly Random _random = new Random(4242);
        private readonly DateTime _today = DateTime.Today;

        private static readonly object[][] People =
        {
            // first, last, dept, title, type, amount, monthsAgo, pension, active, monthly deductions
            new object[] { "Morgan", "Reyes", "ENG", "Engineering Manager", PayType.Salaried, 118000m, 74, true, true, 145m },
            new object[] { "Jordan", "Patel", "ENG", "Software Developer (Contract)", PayType.Hourly, 52.50m, 20, false, true, 0m },
            new object[] { "Priya", "Shah", "ENG", "Senior Software Engineer", PayType.Salaried, 104000m, 51, true, true, 145m },
            new object[] { "Lucas", "Becker", "ENG", "Software Engineer", PayType.Salaried, 86500m, 26, true, true, 120m },
            new object[] { "Hannah", "Kim", "ENG", "Product Designer", PayType.Salaried, 72000m, 18, false, true, 120m },
            new object[] { "Diego", "Alvarez", "ENG", "DevOps Engineer", PayType.Salaried, 95000m, 33, true, true, 120m },
            new object[] { "Sofia", "Romano", "ENG", "Junior Developer", PayType.Hourly, 31.00m, 7, false, true, 0m },
            new object[] { "Ethan", "Walsh", "ENG", "Software Engineer", PayType.Salaried, 84000m, 40, true, false, 120m },
            new object[] { "Grace", "Okafor", "FIN", "Finance Director", PayType.Salaried, 126000m, 90, true, true, 145m },
            new object[] { "Samuel", "Novak", "FIN", "Senior Accountant", PayType.Salaried, 78000m, 44, true, true, 120m },
            new object[] { "Mia", "Fischer", "FIN", "Payroll Specialist", PayType.Salaried, 61000m, 15, true, true, 120m },
            new object[] { "Oliver", "Grant", "FIN", "Accounts Clerk", PayType.Hourly, 24.75m, 9, false, true, 0m },
            new object[] { "Isabella", "Moreau", "SAL", "Head of Sales", PayType.Salaried, 112000m, 62, true, true, 145m },
            new object[] { "Noah", "Jensen", "SAL", "Account Executive", PayType.Salaried, 68000m, 28, false, true, 120m },
            new object[] { "Ava", "Costa", "SAL", "Account Executive", PayType.Salaried, 66500m, 12, true, true, 120m },
            new object[] { "Liam", "O'Brien", "SAL", "Sales Development Rep", PayType.Hourly, 22.00m, 5, false, true, 0m },
            new object[] { "Chloe", "Dubois", "SAL", "Sales Coordinator", PayType.Salaried, 49000m, 30, false, false, 120m },
            new object[] { "Henry", "Lindqvist", "OPS", "Operations Manager", PayType.Salaried, 92000m, 58, true, true, 120m },
            new object[] { "Zoe", "Martins", "OPS", "Warehouse Lead", PayType.Hourly, 27.40m, 36, true, true, 135m },
            new object[] { "Jack", "Murphy", "OPS", "Warehouse Associate", PayType.Hourly, 19.80m, 14, false, true, 15m },
            new object[] { "Emma", "Novak", "OPS", "Logistics Coordinator", PayType.Salaried, 54000m, 22, true, true, 120m },
            new object[] { "Ryan", "Cho", "OPS", "Driver", PayType.Hourly, 21.25m, 25, false, false, 135m },
            new object[] { "Olivia", "Brennan", "HR", "HR Director", PayType.Salaried, 99000m, 80, true, true, 120m },
            new object[] { "Ella", "Nakamura", "HR", "HR Generalist", PayType.Salaried, 58000m, 19, true, true, 120m },
            new object[] { "Mason", "Ward", "HR", "Recruiter", PayType.Salaried, 56000m, 11, false, true, 120m }
        };

        public DataSeeder(SQLiteConnection cn)
        {
            _cn = cn;
        }

        public void Seed()
        {
            using (var tx = _cn.BeginTransaction())
            {
                var settings = new PayrollSettings();
                settings.Brackets.AddRange(TaxTable.Default.Brackets);
                SettingsRepository.Save(_cn, settings);

                Database.Execute(_cn, "INSERT INTO DeductionTypes (Code, Name, DefaultAmount) VALUES ('HEALTH', 'Health insurance', 120), ('DENTAL', 'Dental plan', 25), ('UNION', 'Union dues', 15)");

                var departments = new Dictionary<string, int>
                {
                    { "ENG", AddDepartment("Engineering", "ENG", "Product development and infrastructure") },
                    { "FIN", AddDepartment("Finance", "FIN", "Accounting, payroll and treasury") },
                    { "SAL", AddDepartment("Sales", "SAL", "New business and account management") },
                    { "OPS", AddDepartment("Operations", "OPS", "Warehouse, logistics and facilities") },
                    { "HR", AddDepartment("HR", "HR", "People operations and recruiting") }
                };

                var employees = new List<Employee>();
                var number = 1001;
                foreach (var p in People)
                {
                    var e = new Employee
                    {
                        EmployeeNumber = "E" + number++,
                        FirstName = (string)p[0],
                        LastName = (string)p[1],
                        JobTitle = (string)p[3],
                        DepartmentId = departments[(string)p[2]],
                        PayType = (PayType)p[4],
                        HireDate = _today.AddMonths(-(int)p[6]).AddDays(-_random.Next(0, 20)),
                        PensionOptIn = (bool)p[7],
                        IsActive = (bool)p[8],
                        OtherDeductions = (decimal)p[9],
                        Phone = string.Format("+1 555 01{0} {1}", _random.Next(10, 99), _random.Next(1000, 9999))
                    };
                    e.Email = (e.FirstName + "." + e.LastName.Replace("'", "")).ToLowerInvariant() + "@acme.test";
                    if (e.PayType == PayType.Salaried) e.AnnualSalary = (decimal)p[5]; else e.HourlyRate = (decimal)p[5];
                    if (!e.IsActive) e.TerminationDate = _today.AddMonths(-3).AddDays(-_random.Next(0, 25));

                    e.Id = (int)Database.InsertAndGetId(_cn, @"
INSERT INTO Employees (EmployeeNumber, FirstName, LastName, Email, Phone, JobTitle, DepartmentId, HireDate, TerminationDate,
                       PayType, AnnualSalary, HourlyRate, PensionOptIn, OtherDeductions, IsActive)
VALUES (@no, @fn, @ln, @em, @ph, @ti, @d, @h, @t, @pt, @s, @r, @p, @o, @a)",
                        "@no", e.EmployeeNumber, "@fn", e.FirstName, "@ln", e.LastName, "@em", e.Email, "@ph", e.Phone,
                        "@ti", e.JobTitle, "@d", e.DepartmentId, "@h", e.HireDate, "@t", e.TerminationDate, "@pt", e.PayType,
                        "@s", e.AnnualSalary, "@r", e.HourlyRate, "@p", e.PensionOptIn, "@o", e.OtherDeductions, "@a", e.IsActive);

                    AddSalaryHistory(e, (int)p[6]);
                    employees.Add(e);
                }

                var manager = employees.First(x => x.FirstName == "Morgan");
                var staff = employees.First(x => x.FirstName == "Jordan");
                var hasher = new PasswordHasher();
                AddUser("admin@acme.test", "Alex Admin", UserRole.Admin, null, null, hasher.Hash(DemoPassword), true);
                AddUser("manager@acme.test", manager.FullName, UserRole.Manager, manager.Id, manager.DepartmentId, hasher.Hash(DemoPassword), true);
                AddUser("employee@acme.test", staff.FullName, UserRole.Employee, staff.Id, staff.DepartmentId, hasher.Hash(DemoPassword), true);
                AddUser("grace.okafor@acme.test", "Grace Okafor", UserRole.Manager, employees[8].Id, departments["FIN"], hasher.Hash(Guid.NewGuid().ToString()), false);

                var approvedHours = SeedTimesheets(employees);
                SeedPayRuns(employees, settings, approvedHours);

                AuditRepository.Write(_cn, "admin@acme.test", "Login", "User", 1, null);
                AuditRepository.Write(_cn, "manager@acme.test", "Login", "User", 2, null);
                AuditRepository.Write(_cn, "unknown@acme.test", "LoginFailed", "User", null, null);
                tx.Commit();
            }
        }

        private int AddDepartment(string name, string code, string description)
        {
            return (int)Database.InsertAndGetId(_cn, "INSERT INTO Departments (Name, Code, Description) VALUES (@n, @c, @d)",
                "@n", name, "@c", code, "@d", description);
        }

        private void AddUser(string email, string name, UserRole role, int? employeeId, int? departmentId, string hash, bool active)
        {
            Database.Execute(_cn, @"INSERT INTO Users (Email, DisplayName, PasswordHash, Role, EmployeeId, DepartmentId, IsActive)
VALUES (@e, @n, @h, @r, @emp, @d, @a)", "@e", email, "@n", name, "@h", hash, "@r", role, "@emp", employeeId, "@d", departmentId, "@a", active);
        }

        private void AddSalaryHistory(Employee e, int monthsAgo)
        {
            var years = Math.Min(3, monthsAgo / 12);
            var amounts = new List<decimal> { e.CurrentRate.Value };
            for (var i = 0; i < years; i++)
            {
                var prev = amounts[amounts.Count - 1] / 1.04m;
                amounts.Add(e.PayType == PayType.Salaried ? Math.Round(prev / 500m) * 500m : Math.Round(prev, 2));
            }
            amounts.Reverse();
            for (var i = 0; i < amounts.Count; i++)
            {
                EmployeeRepository.InsertHistory(_cn, e.Id, e.HireDate.AddYears(i), e.PayType, amounts[i],
                    i == 0 ? "Hire" : "Annual review", "admin@acme.test");
            }
        }

        private Dictionary<int, List<KeyValuePair<DateTime, decimal>>> SeedTimesheets(List<Employee> employees)
        {
            var approved = new Dictionary<int, List<KeyValuePair<DateTime, decimal>>>();
            var currentWeek = DateHelper.StartOfWeek(_today);
            var monthStart = DateHelper.StartOfMonth(_today);
            var firstWeek = DateHelper.StartOfWeek(monthStart.AddMonths(-2));

            foreach (var e in employees.Where(x => x.PayType == PayType.Hourly))
            {
                for (var week = firstWeek; week <= currentWeek; week = week.AddDays(7))
                {
                    if (week < e.HireDate) continue;
                    if (!e.IsActive && week > e.TerminationDate) continue;

                    var status = TimesheetStatus.Approved;
                    var weeksAgo = (int)((currentWeek - week).TotalDays / 7);
                    if (weeksAgo == 0)
                    {
                        if (e.FirstName != "Jordan" && e.FirstName != "Jack") continue;
                        status = TimesheetStatus.Draft;
                    }
                    else if (weeksAgo == 1)
                    {
                        status = e.FirstName == "Zoe" ? TimesheetStatus.Rejected : TimesheetStatus.Submitted;
                    }

                    var h = new decimal[7];
                    for (var d = 0; d < 5; d++) h[d] = 8m;
                    if (_random.NextDouble() < 0.35) h[4] += _random.Next(1, 5);
                    if (_random.NextDouble() < 0.25) h[5] = _random.Next(2, 7);
                    if (status == TimesheetStatus.Draft)
                        for (var d = 0; d < 7; d++) if (week.AddDays(d) > _today) h[d] = 0;

                    var reviewed = status == TimesheetStatus.Approved || status == TimesheetStatus.Rejected;
                    var reviewer = e.DepartmentId == employees[0].DepartmentId ? "manager@acme.test" : "admin@acme.test";
                    Database.Execute(_cn, @"
INSERT INTO Timesheets (EmployeeId, WeekStart, Status, Mon, Tue, Wed, Thu, Fri, Sat, Sun, RejectionReason, SubmittedAt, ReviewedBy, ReviewedAt)
VALUES (@e, @w, @s, @h0, @h1, @h2, @h3, @h4, @h5, @h6, @rr, @sa, @rb, @ra)",
                        "@e", e.Id, "@w", week, "@s", status, "@h0", h[0], "@h1", h[1], "@h2", h[2], "@h3", h[3], "@h4", h[4],
                        "@h5", h[5], "@h6", h[6],
                        "@rr", status == TimesheetStatus.Rejected ? "Saturday hours were not pre-approved. Please correct and resubmit." : null,
                        "@sa", status == TimesheetStatus.Draft ? null : Database.Stamp(week.AddDays(4).AddHours(17)),
                        "@rb", reviewed ? reviewer : null,
                        "@ra", reviewed ? Database.Stamp(week.AddDays(7).AddHours(10)) : null);

                    if (status == TimesheetStatus.Approved)
                    {
                        List<KeyValuePair<DateTime, decimal>> list;
                        if (!approved.TryGetValue(e.Id, out list)) approved[e.Id] = list = new List<KeyValuePair<DateTime, decimal>>();
                        list.Add(new KeyValuePair<DateTime, decimal>(week, h.Sum()));
                    }
                }
            }
            return approved;
        }

        private void SeedPayRuns(List<Employee> employees, PayrollSettings settings, Dictionary<int, List<KeyValuePair<DateTime, decimal>>> approved)
        {
            var calculator = new PayrollCalculator();
            var taxTable = new TaxTable(settings.Brackets);
            var rates = PayrollRates.FromSettings(settings);
            var currentMonth = DateHelper.StartOfMonth(_today);

            for (var offset = -2; offset <= 0; offset++)
            {
                var start = currentMonth.AddMonths(offset);
                var end = DateHelper.EndOfMonth(start);
                var payDate = DateHelper.PayDateFor(start, settings.PayDayOfMonth);
                var paid = offset < 0;

                var runId = (int)Database.InsertAndGetId(_cn, @"
INSERT INTO PayRuns (Name, PeriodStart, PeriodEnd, PayDate, Status, CreatedBy, CalculatedAt, ApprovedBy, ApprovedAt, PaidAt)
VALUES (@n, @s, @e, @p, @st, 'admin@acme.test', @ca, @ab, @aa, @pa)",
                    "@n", "Payroll " + start.ToString("MMMM yyyy"), "@s", start, "@e", end, "@p", payDate,
                    "@st", paid ? PayRunStatus.Paid : PayRunStatus.Draft,
                    "@ca", paid ? Database.Stamp(payDate.AddDays(-4).AddHours(9)) : null,
                    "@ab", paid ? "admin@acme.test" : null,
                    "@aa", paid ? Database.Stamp(payDate.AddDays(-3).AddHours(11)) : null,
                    "@pa", paid ? Database.Stamp(payDate.AddHours(15)) : null);

                AuditRepository.Write(_cn, "admin@acme.test", "Create", "PayRun", runId, "Payroll " + start.ToString("MMMM yyyy"));
                if (!paid) continue;

                foreach (var e in employees.Where(x => x.HireDate <= end && (!x.TerminationDate.HasValue || x.TerminationDate >= start)))
                {
                    List<KeyValuePair<DateTime, decimal>> weeks;
                    var hours = approved.TryGetValue(e.Id, out weeks)
                        ? weeks.Where(w => w.Key >= start && w.Key <= end).Select(w => w.Value).ToList()
                        : new List<decimal>();
                    if (e.PayType == PayType.Hourly && hours.Count == 0) continue;

                    var r = calculator.Calculate(new PayInput
                    {
                        PayType = e.PayType,
                        AnnualSalary = e.AnnualSalary,
                        HourlyRate = e.HourlyRate,
                        WeeklyHours = hours,
                        PensionOptIn = e.PensionOptIn,
                        OtherDeductions = e.OtherDeductions
                    }, taxTable, rates);

                    PayRunRepository.InsertPayslip(_cn, runId, new Payslip
                    {
                        EmployeeId = e.Id,
                        PayType = e.PayType,
                        Rate = e.CurrentRate,
                        RegularHours = r.RegularHours,
                        OvertimeHours = r.OvertimeHours,
                        Gross = r.Gross,
                        IncomeTax = r.IncomeTax,
                        SocialContribution = r.SocialContribution,
                        Pension = r.Pension,
                        OtherDeductions = r.OtherDeductions,
                        Net = r.Net
                    });
                }

                AuditRepository.Write(_cn, "admin@acme.test", "Calculate", "PayRun", runId, null);
                AuditRepository.Write(_cn, "admin@acme.test", "Approve", "PayRun", runId, null);
                AuditRepository.Write(_cn, "admin@acme.test", "MarkPaid", "PayRun", runId, null);
            }
        }
    }
}
