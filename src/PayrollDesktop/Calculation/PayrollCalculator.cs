using System;
using System.Collections.Generic;
using System.Linq;
using PayrollDesktop.Models;

namespace PayrollDesktop.Calculation
{
    public static class Money
    {
        /// <summary>Round to cents, half-up.</summary>
        public static decimal Round(decimal value)
        {
            return Math.Round(value, 2, MidpointRounding.AwayFromZero);
        }
    }

    public class PayrollRates
    {
        public PayrollRates(decimal socialRate, decimal pensionRate, decimal overtimeMultiplier, decimal weeklyThreshold)
        {
            SocialContributionRate = socialRate;
            PensionRate = pensionRate;
            OvertimeMultiplier = overtimeMultiplier;
            WeeklyOvertimeThreshold = weeklyThreshold;
        }

        public decimal SocialContributionRate { get; private set; }
        public decimal PensionRate { get; private set; }
        public decimal OvertimeMultiplier { get; private set; }
        public decimal WeeklyOvertimeThreshold { get; private set; }

        public static PayrollRates Default
        {
            get { return new PayrollRates(0.05m, 0.03m, 1.5m, 40m); }
        }

        public static PayrollRates FromSettings(PayrollSettings s)
        {
            return new PayrollRates(s.SocialContributionRate, s.PensionRate, s.OvertimeMultiplier, s.WeeklyOvertimeThreshold);
        }
    }

    public class PayInput
    {
        public PayInput()
        {
            WeeklyHours = new List<decimal>();
        }

        public PayType PayType { get; set; }
        public decimal? AnnualSalary { get; set; }
        public decimal? HourlyRate { get; set; }
        public IList<decimal> WeeklyHours { get; set; }
        public bool PensionOptIn { get; set; }
        public decimal OtherDeductions { get; set; }
    }

    public class PayResult
    {
        public decimal RegularHours { get; set; }
        public decimal OvertimeHours { get; set; }
        public decimal Gross { get; set; }
        public decimal IncomeTax { get; set; }
        public decimal SocialContribution { get; set; }
        public decimal Pension { get; set; }
        public decimal OtherDeductions { get; set; }
        public decimal Net { get; set; }
    }

    public struct HoursSplit
    {
        public HoursSplit(decimal regular, decimal overtime)
        {
            Regular = regular;
            Overtime = overtime;
        }

        public decimal Regular;
        public decimal Overtime;
    }

    public static class OvertimeCalculator
    {
        /// <summary>Hours above the weekly threshold are overtime.</summary>
        public static HoursSplit SplitWeek(decimal hours, decimal threshold)
        {
            if (hours < 0) throw new ArgumentOutOfRangeException("hours");
            if (hours > threshold) return new HoursSplit(threshold, hours - threshold);
            return new HoursSplit(hours, 0m);
        }

        public static HoursSplit SplitWeeks(IEnumerable<decimal> weeks, decimal threshold)
        {
            decimal regular = 0, overtime = 0;
            foreach (var h in weeks)
            {
                var split = SplitWeek(h, threshold);
                regular += split.Regular;
                overtime += split.Overtime;
            }
            return new HoursSplit(regular, overtime);
        }
    }

    public class TaxTable
    {
        private readonly List<TaxBracket> _brackets;

        public TaxTable(IEnumerable<TaxBracket> brackets)
        {
            _brackets = brackets.OrderBy(b => b.LowerBound).ToList();
            if (_brackets.Count == 0) throw new ArgumentException("At least one tax bracket is required.", "brackets");
        }

        public static TaxTable Default
        {
            get
            {
                return new TaxTable(new[]
                {
                    new TaxBracket { LowerBound = 0m, UpperBound = 1000m, Rate = 0m },
                    new TaxBracket { LowerBound = 1000m, UpperBound = 4000m, Rate = 0.15m },
                    new TaxBracket { LowerBound = 4000m, UpperBound = null, Rate = 0.25m }
                });
            }
        }

        public IList<TaxBracket> Brackets
        {
            get { return _brackets.AsReadOnly(); }
        }

        public decimal ComputeTax(decimal monthlyGross)
        {
            if (monthlyGross <= 0) return 0m;

            decimal tax = 0;
            foreach (var b in _brackets)
            {
                if (monthlyGross <= b.LowerBound) break;
                var top = b.UpperBound.HasValue ? Math.Min(monthlyGross, b.UpperBound.Value) : monthlyGross;
                tax += (top - b.LowerBound) * b.Rate;
            }
            return Money.Round(tax);
        }
    }

    public class PayrollCalculator
    {
        public PayResult Calculate(PayInput input, TaxTable taxTable, PayrollRates rates)
        {
            if (input == null) throw new ArgumentNullException("input");
            if (taxTable == null) throw new ArgumentNullException("taxTable");
            if (rates == null) throw new ArgumentNullException("rates");

            var result = new PayResult();

            if (input.PayType == PayType.Salaried)
            {
                if (!input.AnnualSalary.HasValue || input.AnnualSalary.Value <= 0)
                    throw new InvalidOperationException("Salaried employees need a positive annual salary.");
                result.Gross = Money.Round(input.AnnualSalary.Value / 12m);
            }
            else
            {
                if (!input.HourlyRate.HasValue || input.HourlyRate.Value <= 0)
                    throw new InvalidOperationException("Hourly employees need a positive hourly rate.");

                var split = OvertimeCalculator.SplitWeeks(input.WeeklyHours, rates.WeeklyOvertimeThreshold);
                var rate = input.HourlyRate.Value;
                result.RegularHours = split.Regular;
                result.OvertimeHours = split.Overtime;
                result.Gross = Money.Round(rate * split.Regular + rate * rates.OvertimeMultiplier * split.Overtime);
            }

            result.IncomeTax = taxTable.ComputeTax(result.Gross);
            result.SocialContribution = Money.Round(result.Gross * rates.SocialContributionRate);
            result.Pension = input.PensionOptIn ? Money.Round(result.Gross * rates.PensionRate) : 0m;
            result.OtherDeductions = Money.Round(Math.Max(0m, input.OtherDeductions));
            result.Net = Money.Round(result.Gross - result.IncomeTax - result.SocialContribution - result.Pension - result.OtherDeductions);
            return result;
        }
    }
}
