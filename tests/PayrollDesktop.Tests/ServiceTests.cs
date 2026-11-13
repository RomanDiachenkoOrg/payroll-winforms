using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PayrollDesktop.Calculation;
using PayrollDesktop.Forms;
using PayrollDesktop.Models;
using PayrollDesktop.Services;

namespace PayrollDesktop.Tests
{
    [TestClass]
    public class OvertimeCalculatorTests
    {
        [DataTestMethod]
        [DataRow(0.0, 0.0, 0.0)]
        [DataRow(32.0, 32.0, 0.0)]
        [DataRow(40.0, 40.0, 0.0)]
        [DataRow(40.5, 40.0, 0.5)]
        [DataRow(52.0, 40.0, 12.0)]
        public void SplitsWeekAtForty(double hours, double regular, double overtime)
        {
            var split = OvertimeCalculator.SplitWeek((decimal)hours, 40m);
            Assert.AreEqual((decimal)regular, split.Regular);
            Assert.AreEqual((decimal)overtime, split.Overtime);
        }

        [TestMethod]
        public void OvertimeIsPerWeek()
        {
            var split = OvertimeCalculator.SplitWeeks(new[] { 30m, 50m }, 40m);
            Assert.AreEqual(70m, split.Regular);
            Assert.AreEqual(10m, split.Overtime);
        }
    }

    [TestClass]
    public class PasswordHasherTests
    {
        [TestMethod]
        public void HashAndVerify_RoundTrip()
        {
            var hasher = new PasswordHasher();
            var hash = hasher.Hash("Passw0rd!");
            Assert.IsTrue(hash.StartsWith("v1."));
            Assert.IsTrue(hasher.Verify("Passw0rd!", hash));
            Assert.IsFalse(hasher.Verify("passw0rd!", hash));
        }

        [TestMethod]
        public void Verify_RejectsGarbage()
        {
            Assert.IsFalse(new PasswordHasher().Verify("x", "not-a-hash"));
        }
    }

    [TestClass]
    public class CsvExporterTests
    {
        [TestMethod]
        public void EscapesCommasAndQuotes()
        {
            var csv = CsvExporter.ToCsv(new[] { "Name", "Amount" },
                new List<object[]> { new object[] { "O'Brien, Liam \"Jr\"", 1234.5m } });
            StringAssert.Contains(csv, "\"O'Brien, Liam \"\"Jr\"\"\",1234.50");
        }

        [TestMethod]
        public void FormatsDates()
        {
            var csv = CsvExporter.ToCsv(new[] { "Date" }, new List<object[]> { new object[] { new DateTime(2024, 3, 5) } });
            StringAssert.Contains(csv, "2024-03-05");
        }
    }

    [TestClass]
    public class ValidationRulesTests
    {
        [TestMethod]
        public void Email_Validation()
        {
            Assert.IsNull(ValidationRules.Email("jane.doe@acme.test"));
            Assert.IsNotNull(ValidationRules.Email("jane.doe"));
            Assert.IsNotNull(ValidationRules.Email(""));
        }

        [TestMethod]
        public void HireDate_CannotBeInFuture()
        {
            var today = new DateTime(2024, 6, 10);
            Assert.IsNull(ValidationRules.HireDate(today, today));
            Assert.IsNotNull(ValidationRules.HireDate(today.AddDays(1), today));
        }

        [TestMethod]
        public void PositiveAmount_RejectsZero()
        {
            decimal value;
            Assert.IsNotNull(ValidationRules.PositiveAmount("0", "Salary", out value));
            Assert.IsNotNull(ValidationRules.PositiveAmount("abc", "Salary", out value));
            Assert.IsNull(ValidationRules.PositiveAmount("100", "Salary", out value));
        }

        [TestMethod]
        public void DailyHours_Range()
        {
            Assert.IsNull(ValidationRules.DailyHours(24m));
            Assert.IsNotNull(ValidationRules.DailyHours(24.25m));
            Assert.IsNotNull(ValidationRules.DailyHours(-1m));
        }

        [TestMethod]
        public void TaxBrackets_MustBeContiguous()
        {
            var ok = new List<TaxBracket>(TaxTable.Default.Brackets);
            Assert.IsNull(AdminForm.ValidateBrackets(ok));

            var gap = new List<TaxBracket>
            {
                new TaxBracket { LowerBound = 0, UpperBound = 1000, Rate = 0 },
                new TaxBracket { LowerBound = 1500, UpperBound = null, Rate = 0.2m }
            };
            Assert.IsNotNull(AdminForm.ValidateBrackets(gap));
        }

        [TestMethod]
        public void StartOfWeek_IsMonday()
        {
            Assert.AreEqual(new DateTime(2024, 6, 3), DateHelper.StartOfWeek(new DateTime(2024, 6, 9)));
        }
    }
}
