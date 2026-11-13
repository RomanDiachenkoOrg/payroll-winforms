using System;
using System.Linq;
using System.Windows.Forms;
using PayrollDesktop.Data;
using PayrollDesktop.Models;
using PayrollDesktop.Services;

namespace PayrollDesktop.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            Instance = this;
        }

        public static MainForm Instance { get; private set; }

        public bool SignedOut { get; private set; }

        public void SetStatus(string message)
        {
            lblStatusMessage.Text = message;
        }

        /// <summary>Activates an open child of the given type, or creates it.</summary>
        public T OpenChild<T>(Func<T> create, Func<T, bool> match = null) where T : Form
        {
            var existing = MdiChildren.OfType<T>().FirstOrDefault(f => match == null || match(f));
            if (existing != null)
            {
                existing.Activate();
                return existing;
            }

            var child = create();
            child.MdiParent = this;
            child.WindowState = FormWindowState.Maximized;
            child.Show();
            return child;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            var user = Session.CurrentUser;
            lblStatusUser.Text = user.DisplayName + " (" + user.Role + ")";
            lblStatusDb.Text = Database.FilePath;
            Text = "Acme Payroll - " + user.DisplayName;

            var admin = Session.IsAdmin;
            var manager = Session.IsManager;
            var hasEmployee = user.EmployeeId.HasValue;

            mnuEmployees.Visible = tsbEmployees.Visible = admin || manager;
            mnuPayRuns.Visible = tsbPayRuns.Visible = admin;
            mnuDepartments.Visible = admin;
            mnuReports.Visible = tsbReports.Visible = admin || manager;
            mnuAdmin.Visible = admin;
            mnuMyProfile.Visible = mnuMyPayslips.Visible = tsbMyPayslips.Visible = hasEmployee;

            OpenDashboard();
        }

        private void OpenDashboard()
        {
            OpenChild(() => new DashboardForm());
        }

        private void mnuDashboard_Click(object sender, EventArgs e) { OpenDashboard(); }

        private void mnuEmployees_Click(object sender, EventArgs e) { OpenChild(() => new EmployeeListForm()); }

        private void mnuMyProfile_Click(object sender, EventArgs e)
        {
            var id = Session.CurrentUser.EmployeeId.Value;
            OpenChild(() => new EmployeeDetailsForm(id), f => f.EmployeeId == id);
        }

        private void mnuTimesheets_Click(object sender, EventArgs e) { OpenChild(() => new TimesheetListForm()); }

        private void mnuPayRuns_Click(object sender, EventArgs e) { OpenChild(() => new PayRunListForm()); }

        private void mnuDepartments_Click(object sender, EventArgs e) { OpenChild(() => new DepartmentListForm()); }

        private void mnuReports_Click(object sender, EventArgs e) { OpenChild(() => new ReportForm()); }

        private void mnuMyPayslips_Click(object sender, EventArgs e)
        {
            var id = Session.CurrentUser.EmployeeId.Value;
            var form = OpenChild(() => new EmployeeDetailsForm(id), f => f.EmployeeId == id);
            form.ShowPayslipsTab();
        }

        private void mnuSettings_Click(object sender, EventArgs e) { OpenChild(() => new AdminForm()).ShowTab(0); }

        private void mnuUsers_Click(object sender, EventArgs e) { OpenChild(() => new AdminForm()).ShowTab(1); }

        private void mnuAuditLog_Click(object sender, EventArgs e) { OpenChild(() => new AdminForm()).ShowTab(2); }

        private void mnuCascade_Click(object sender, EventArgs e) { LayoutMdi(MdiLayout.Cascade); }

        private void mnuTile_Click(object sender, EventArgs e) { LayoutMdi(MdiLayout.TileVertical); }

        private void mnuCloseAll_Click(object sender, EventArgs e)
        {
            foreach (var child in MdiChildren) child.Close();
        }

        private void mnuAbout_Click(object sender, EventArgs e)
        {
            UiHelpers.Info(this, "Acme Payroll\r\nVersion " + Application.ProductVersion +
                "\r\n\r\nPayroll and HR administration for Acme Corp.\r\nDatabase: " + Database.FilePath);
        }

        private void mnuSignOut_Click(object sender, EventArgs e)
        {
            if (!UiHelpers.Confirm(this, "Sign out of Acme Payroll?")) return;
            Session.End();
            SignedOut = true;
            Close();
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!SignedOut) Session.End();
            Instance = null;
        }
    }
}
