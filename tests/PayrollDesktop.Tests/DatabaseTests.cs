using System;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PayrollDesktop.Data;
using PayrollDesktop.Models;
using PayrollDesktop.Services;

namespace PayrollDesktop.Tests
{
    /// <summary>Runs the real schema + sample data against a throw-away SQLite file.</summary>
    [TestClass]
    public class DatabaseTests
    {
        private static string _path;

        [ClassInitialize]
        public static void CreateDatabase(TestContext context)
        {
            _path = Path.Combine(Path.GetTempPath(), "acme-payroll-test-" + Guid.NewGuid().ToString("N") + ".db");
            Database.FilePath = _path;
            Assert.IsTrue(Database.EnsureCreated());
        }

        [ClassCleanup]
        public static void DeleteDatabase()
        {
            System.Data.SQLite.SQLiteConnection.ClearAllPools();
            try { File.Delete(_path); } catch (IOException) { }
        }

        [TestMethod]
        public void Seed_CreatesCompany()
        {
            Assert.AreEqual(5, new DepartmentRepository().GetAll().Count);
            Assert.AreEqual(22, new EmployeeRepository().CountActive());
            Assert.AreEqual(3, new PayRunRepository().GetList().Rows.Count);
            Assert.AreEqual(3, new SettingsRepository().Load().Brackets.Count);
        }

        [TestMethod]
        public void Seed_IsNotRepeated()
        {
            Assert.IsFalse(Database.EnsureCreated());
        }

        [TestMethod]
        public void DemoUsers_CanSignIn()
        {
            var auth = new AuthService();
            Assert.AreEqual(AuthService.InvalidCredentials, auth.SignIn("admin@acme.test", "wrong"));
            Assert.IsNull(auth.SignIn("manager@acme.test", "Passw0rd!"));
            Assert.AreEqual(UserRole.Manager, Session.CurrentUser.Role);
            Assert.IsNull(auth.SignIn("admin@acme.test", "Passw0rd!"));
            Assert.IsTrue(Session.IsAdmin);
        }

        [TestMethod]
        public void PaidRuns_HavePayslips()
        {
            var repo = new PayRunRepository();
            var paid = repo.GetLatest(PayRunStatus.Paid);
            Assert.IsNotNull(paid);
            var slips = repo.GetPayslips(paid.Id);
            Assert.IsTrue(slips.Count >= 20);
            Assert.IsTrue(slips.All(p => p.Net == p.Gross - p.TotalDeductions));
        }

        [TestMethod]
        public void DraftRun_CanBeCalculated()
        {
            var draft = new PayRunRepository().GetLatest(PayRunStatus.Draft);
            int count;
            Assert.IsNull(new PayRunService().Calculate(draft.Id, out count));
            Assert.IsTrue(count > 0);
            Assert.AreEqual(PayRunStatus.Calculated, new PayRunRepository().Get(draft.Id).Status);
        }

        [TestMethod]
        public void Department_WithActiveEmployees_CannotBeDeleted()
        {
            var engineering = new DepartmentRepository().GetAll().First(d => d.Code == "ENG");
            Assert.IsNotNull(new DepartmentRepository().Delete(engineering.Id, "test"));
        }

        [TestMethod]
        public void Timesheets_SeededInEveryStatus()
        {
            var repo = new TimesheetRepository();
            foreach (TimesheetStatus status in Enum.GetValues(typeof(TimesheetStatus)))
                Assert.IsTrue(repo.Search(status, null, null).Rows.Count > 0, status.ToString());
        }
    }
}
