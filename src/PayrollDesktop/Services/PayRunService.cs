using System;
using System.Collections.Generic;
using PayrollDesktop.Calculation;
using PayrollDesktop.Data;
using PayrollDesktop.Models;

namespace PayrollDesktop.Services
{
    /// <summary>Pay run workflow: Draft -> Calculated -> Approved -> Paid (locked).</summary>
    public class PayRunService
    {
        private readonly PayRunRepository _payRuns = new PayRunRepository();
        private readonly EmployeeRepository _employees = new EmployeeRepository();
        private readonly TimesheetRepository _timesheets = new TimesheetRepository();
        private readonly SettingsRepository _settings = new SettingsRepository();
        private readonly PayrollCalculator _calculator = new PayrollCalculator();

        public string Create(string name, DateTime start, DateTime end, DateTime payDate, out PayRun created)
        {
            created = null;
            if (end.Date < start.Date) return "The period end must be on or after the period start.";
            if ((end.Date - start.Date).TotalDays > 31) return "A pay run period cannot be longer than one month.";
            if (payDate.Date < start.Date) return "The pay date cannot be before the period start.";
            if (_payRuns.Overlaps(start, end)) return "This period overlaps an existing pay run.";

            created = new PayRun
            {
                Name = string.IsNullOrWhiteSpace(name) ? "Payroll " + start.ToString("MMMM yyyy") : name.Trim(),
                PeriodStart = start.Date,
                PeriodEnd = end.Date,
                PayDate = payDate.Date,
                Status = PayRunStatus.Draft
            };
            _payRuns.Insert(created, Session.Email);
            return null;
        }

        public string Calculate(int payRunId, out int payslipCount)
        {
            payslipCount = 0;
            var run = _payRuns.Get(payRunId);
            if (run == null) return "Pay run not found.";
            if (run.Status != PayRunStatus.Draft && run.Status != PayRunStatus.Calculated)
                return "A pay run in status " + run.Status + " cannot be recalculated.";

            var settings = _settings.Load();
            var taxTable = new TaxTable(settings.Brackets);
            var rates = PayrollRates.FromSettings(settings);
            var hours = _timesheets.GetApprovedWeeklyHours(run.PeriodStart, run.PeriodEnd);

            var payslips = new List<Payslip>();
            foreach (var e in _employees.GetPayable(run.PeriodStart, run.PeriodEnd))
            {
                List<decimal> weeks;
                if (!hours.TryGetValue(e.Id, out weeks)) weeks = new List<decimal>();
                if (e.PayType == PayType.Hourly && weeks.Count == 0) continue;

                var r = _calculator.Calculate(new PayInput
                {
                    PayType = e.PayType,
                    AnnualSalary = e.AnnualSalary,
                    HourlyRate = e.HourlyRate,
                    WeeklyHours = weeks,
                    PensionOptIn = e.PensionOptIn,
                    OtherDeductions = e.OtherDeductions
                }, taxTable, rates);

                payslips.Add(new Payslip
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

            _payRuns.ReplacePayslips(payRunId, payslips, Session.Email);
            payslipCount = payslips.Count;
            return null;
        }

        public string Approve(int payRunId)
        {
            var run = _payRuns.Get(payRunId);
            if (run == null) return "Pay run not found.";
            if (run.Status != PayRunStatus.Calculated) return "Only calculated pay runs can be approved.";
            if (_payRuns.GetPayslips(payRunId).Count == 0) return "The pay run has no payslips.";

            _payRuns.SetStatus(payRunId, PayRunStatus.Approved, Session.Email);
            return null;
        }

        public string MarkPaid(int payRunId)
        {
            var run = _payRuns.Get(payRunId);
            if (run == null) return "Pay run not found.";
            if (run.Status == PayRunStatus.Paid) return "This pay run is already paid.";
            if (run.Status == PayRunStatus.Draft) return "Calculate the pay run first.";

            _payRuns.SetStatus(payRunId, PayRunStatus.Paid, Session.Email);
            return null;
        }

        public string Delete(int payRunId)
        {
            var run = _payRuns.Get(payRunId);
            if (run == null) return "Pay run not found.";
            if (run.Status == PayRunStatus.Approved || run.Status == PayRunStatus.Paid)
                return "Approved or paid pay runs cannot be deleted.";

            _payRuns.Delete(payRunId, Session.Email);
            return null;
        }

        public static bool CanCalculate(PayRun run)
        {
            return run.Status == PayRunStatus.Draft || run.Status == PayRunStatus.Calculated;
        }

        public static bool CanApprove(PayRun run)
        {
            return run.Status == PayRunStatus.Calculated;
        }

        public static bool CanMarkPaid(PayRun run)
        {
            return run.Status == PayRunStatus.Calculated || run.Status == PayRunStatus.Approved;
        }
    }

    public class TimesheetService
    {
        private readonly TimesheetRepository _repository = new TimesheetRepository();

        public static bool CanEdit(Timesheet t)
        {
            var user = Session.CurrentUser;
            return t.IsEditable && (Session.IsAdmin || (user != null && user.EmployeeId == t.EmployeeId));
        }

        public static bool CanReview(Timesheet t)
        {
            var user = Session.CurrentUser;
            if (t.Status != TimesheetStatus.Submitted || user == null) return false;
            if (Session.IsAdmin) return true;
            return Session.IsManager && t.DepartmentId == user.DepartmentId && t.EmployeeId != user.EmployeeId;
        }

        public string Save(Timesheet t)
        {
            if (!Session.IsAdmin && Session.CurrentUser.EmployeeId != t.EmployeeId)
                return "You can only enter your own timesheets.";
            t.WeekStart = DateHelper.StartOfWeek(t.WeekStart);
            if (t.WeekStart > DateHelper.StartOfWeek(DateTime.Today))
                return "Timesheets cannot be entered for future weeks.";
            foreach (var h in t.Hours)
            {
                var error = ValidationRules.DailyHours(h);
                if (error != null) return error;
            }
            if (_repository.ExistsForWeek(t.EmployeeId, t.WeekStart, t.Id))
                return "A timesheet for this employee and week already exists.";

            _repository.Save(t, Session.Email);
            return null;
        }

        public string Submit(Timesheet t)
        {
            if (!CanEdit(t)) return "Only draft or rejected timesheets can be submitted.";
            if (t.TotalHours <= 0) return "Enter at least one hour before submitting.";
            _repository.SetStatus(t.Id, TimesheetStatus.Submitted, null, Session.Email);
            return null;
        }

        public string Approve(Timesheet t)
        {
            if (!CanReview(t)) return "You cannot approve this timesheet.";
            _repository.SetStatus(t.Id, TimesheetStatus.Approved, null, Session.Email);
            return null;
        }

        public string Reject(Timesheet t, string reason)
        {
            if (string.IsNullOrWhiteSpace(reason)) return "A reason is required when rejecting a timesheet.";
            if (!CanReview(t)) return "You cannot reject this timesheet.";
            _repository.SetStatus(t.Id, TimesheetStatus.Rejected, reason.Trim(), Session.Email);
            return null;
        }
    }
}
