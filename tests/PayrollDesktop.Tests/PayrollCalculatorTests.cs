using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PayrollDesktop.Calculation;
using PayrollDesktop.Models;

namespace PayrollDesktop.Tests
{
    [TestClass]
    public class PayrollCalculatorTests
    {
        private readonly PayrollCalculator _calculator = new PayrollCalculator();

        private PayResult Calc(PayInput input)
        {
            return _calculator.Calculate(input, TaxTable.Default, PayrollRates.Default);
        }

        [TestMethod]
        public void Salaried_GrossIsAnnualSalaryDividedByTwelve()
        {
            var r = Calc(new PayInput { PayType = PayType.Salaried, AnnualSalary = 60000m });
            Assert.AreEqual(5000m, r.Gross);
        }

        [TestMethod]
        public void Salaried_FullBreakdown()
        {
            var r = Calc(new PayInput { PayType = PayType.Salaried, AnnualSalary = 60000m, PensionOptIn = true, OtherDeductions = 120m });

            Assert.AreEqual(700m, r.IncomeTax);
            Assert.AreEqual(250m, r.SocialContribution);
            Assert.AreEqual(150m, r.Pension);
            Assert.AreEqual(120m, r.OtherDeductions);
            Assert.AreEqual(3780m, r.Net);
        }

        [TestMethod]
        public void Salaried_GrossRoundedToCents()
        {
            var r = Calc(new PayInput { PayType = PayType.Salaried, AnnualSalary = 50000m });
            Assert.AreEqual(4166.67m, r.Gross);
        }

        [TestMethod]
        public void Pension_NotDeductedWithoutOptIn()
        {
            var r = Calc(new PayInput { PayType = PayType.Salaried, AnnualSalary = 24000m });
            Assert.AreEqual(0m, r.Pension);
            Assert.AreEqual(1750m, r.Net);
        }

        [TestMethod]
        public void Hourly_OvertimePaidAtTimeAndAHalf()
        {
            var r = Calc(new PayInput
            {
                PayType = PayType.Hourly,
                HourlyRate = 20m,
                WeeklyHours = new[] { 45m, 40m, 38m, 42m }
            });

            Assert.AreEqual(158m, r.RegularHours);
            Assert.AreEqual(7m, r.OvertimeHours);
            Assert.AreEqual(3370m, r.Gross);
            Assert.AreEqual(355.5m, r.IncomeTax);
            Assert.AreEqual(168.5m, r.SocialContribution);
            Assert.AreEqual(2846m, r.Net);
        }

        [TestMethod]
        public void Hourly_NoHoursMeansNoPay()
        {
            var r = Calc(new PayInput { PayType = PayType.Hourly, HourlyRate = 25m });
            Assert.AreEqual(0m, r.Gross);
            Assert.AreEqual(0m, r.Net);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Salaried_WithoutSalaryThrows()
        {
            Calc(new PayInput { PayType = PayType.Salaried });
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Hourly_WithoutRateThrows()
        {
            Calc(new PayInput { PayType = PayType.Hourly, WeeklyHours = new[] { 40m } });
        }
    }

    [TestClass]
    public class TaxTableTests
    {
        [DataTestMethod]
        [DataRow(0.0, 0.0)]
        [DataRow(800.0, 0.0)]
        [DataRow(1000.0, 0.0)]
        [DataRow(1500.0, 75.0)]
        [DataRow(4000.0, 450.0)]
        [DataRow(5000.0, 700.0)]
        [DataRow(10000.0, 1950.0)]
        public void DefaultTable_IsProgressive(double gross, double expected)
        {
            Assert.AreEqual((decimal)expected, TaxTable.Default.ComputeTax((decimal)gross));
        }

        [TestMethod]
        public void Brackets_AreSortedByLowerBound()
        {
            var table = new TaxTable(new[]
            {
                new TaxBracket { LowerBound = 2000m, UpperBound = null, Rate = 0.3m },
                new TaxBracket { LowerBound = 0m, UpperBound = 2000m, Rate = 0.1m }
            });
            Assert.AreEqual(500m, table.ComputeTax(3000m));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void EmptyTable_IsRejected()
        {
            new TaxTable(new TaxBracket[0]);
        }
    }
}
