using System;
using System.Collections.Generic;
using System.Linq;

namespace PayrollDesktop.Models
{
    public enum PayType
    {
        Salaried = 0,
        Hourly = 1
    }

    public enum TimesheetStatus
    {
        Draft = 0,
        Submitted = 1,
        Approved = 2,
        Rejected = 3
    }

    public enum PayRunStatus
    {
        Draft = 0,
        Calculated = 1,
        Approved = 2,
        Paid = 3
    }

    public enum UserRole
    {
        Employee = 0,
        Manager = 1,
        Admin = 2
    }

    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }

    public class Employee
    {
        public int Id { get; set; }
        public string EmployeeNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string JobTitle { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public DateTime HireDate { get; set; }
        public DateTime? TerminationDate { get; set; }
        public PayType PayType { get; set; }
        public decimal? AnnualSalary { get; set; }
        public decimal? HourlyRate { get; set; }
        public bool PensionOptIn { get; set; }
        public decimal OtherDeductions { get; set; }
        public bool IsActive { get; set; }

        public string FullName
        {
            get { return FirstName + " " + LastName; }
        }

        public decimal? CurrentRate
        {
            get { return PayType == PayType.Salaried ? AnnualSalary : HourlyRate; }
        }
    }

    public class SalaryHistoryEntry
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public DateTime EffectiveDate { get; set; }
        public PayType PayType { get; set; }
        public decimal Amount { get; set; }
        public string Reason { get; set; }
        public string ChangedBy { get; set; }
    }

    public class Timesheet
    {
        public Timesheet()
        {
            Hours = new decimal[7];
        }

        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public int DepartmentId { get; set; }
        public DateTime WeekStart { get; set; }
        public TimesheetStatus Status { get; set; }
        public string Notes { get; set; }
        public string RejectionReason { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public string ReviewedBy { get; set; }
        public DateTime? ReviewedAt { get; set; }

        /// <summary>Hours per day, Monday (0) to Sunday (6).</summary>
        public decimal[] Hours { get; set; }

        public decimal TotalHours
        {
            get { return Hours.Sum(); }
        }

        public bool IsEditable
        {
            get { return Status == TimesheetStatus.Draft || Status == TimesheetStatus.Rejected; }
        }
    }

    public class PayRun
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public DateTime PayDate { get; set; }
        public PayRunStatus Status { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CalculatedAt { get; set; }
        public string ApprovedBy { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime? PaidAt { get; set; }

        public bool IsLocked
        {
            get { return Status == PayRunStatus.Paid; }
        }
    }

    public class Payslip
    {
        public int Id { get; set; }
        public int PayRunId { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeNumber { get; set; }
        public string EmployeeName { get; set; }
        public string DepartmentName { get; set; }
        public string JobTitle { get; set; }
        public PayType PayType { get; set; }
        public decimal? Rate { get; set; }
        public decimal RegularHours { get; set; }
        public decimal OvertimeHours { get; set; }
        public decimal Gross { get; set; }
        public decimal IncomeTax { get; set; }
        public decimal SocialContribution { get; set; }
        public decimal Pension { get; set; }
        public decimal OtherDeductions { get; set; }
        public decimal Net { get; set; }

        public string PayRunName { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public DateTime PayDate { get; set; }
        public PayRunStatus PayRunStatus { get; set; }

        public decimal TotalDeductions
        {
            get { return IncomeTax + SocialContribution + Pension + OtherDeductions; }
        }
    }

    public class AppUser
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string DisplayName { get; set; }
        public string PasswordHash { get; set; }
        public UserRole Role { get; set; }
        public int? EmployeeId { get; set; }
        public int? DepartmentId { get; set; }
        public bool IsActive { get; set; }
        public DateTime? LastLoginAt { get; set; }
    }

    public class TaxBracket
    {
        public decimal LowerBound { get; set; }
        public decimal? UpperBound { get; set; }
        public decimal Rate { get; set; }
    }

    public class PayrollSettings
    {
        public PayrollSettings()
        {
            SocialContributionRate = 0.05m;
            PensionRate = 0.03m;
            OvertimeMultiplier = 1.5m;
            WeeklyOvertimeThreshold = 40m;
            PayDayOfMonth = 28;
            Brackets = new List<TaxBracket>();
        }

        public decimal SocialContributionRate { get; set; }
        public decimal PensionRate { get; set; }
        public decimal OvertimeMultiplier { get; set; }
        public decimal WeeklyOvertimeThreshold { get; set; }
        public int PayDayOfMonth { get; set; }
        public List<TaxBracket> Brackets { get; set; }
    }
}
