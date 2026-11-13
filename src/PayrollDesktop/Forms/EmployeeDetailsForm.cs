using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using PayrollDesktop.Data;
using PayrollDesktop.Models;
using PayrollDesktop.Services;

namespace PayrollDesktop.Forms
{
    /// <summary>Employee profile with salary history and payslips.</summary>
    public partial class EmployeeDetailsForm : Form
    {
        private static readonly CultureInfo Usd = CultureInfo.GetCultureInfo("en-US");
        private readonly EmployeeRepository _employees = new EmployeeRepository();
        private readonly PayRunRepository _payRuns = new PayRunRepository();
        private Employee _employee;

        public EmployeeDetailsForm(int employeeId)
        {
            InitializeComponent();
            EmployeeId = employeeId;
            UiHelpers.SetupGrid(gridSalaryHistory);
            UiHelpers.SetupGrid(gridPayslips);
            gridSalaryHistory.AutoGenerateColumns = false;
            gridPayslips.AutoGenerateColumns = false;
        }

        public int EmployeeId { get; private set; }

        public void ShowPayslipsTab()
        {
            tabs.SelectedTab = tabPayslips;
        }

        private void EmployeeDetailsForm_Load(object sender, EventArgs e)
        {
            LoadEmployee();
        }

        private void LoadEmployee()
        {
            _employee = _employees.Get(EmployeeId);
            if (_employee == null)
            {
                UiHelpers.Error(this, "Employee not found.");
                Close();
                return;
            }

            Text = _employee.FullName;
            lblName.Text = _employee.FullName + (_employee.IsActive ? "" : "  (inactive)");
            lblNumberValue.Text = _employee.EmployeeNumber;
            lblTitleValue.Text = _employee.JobTitle;
            lblDepartmentValue.Text = _employee.DepartmentName;
            lblEmailValue.Text = _employee.Email;
            lblPhoneValue.Text = _employee.Phone ?? "-";
            lblHireDateValue.Text = _employee.HireDate.ToString("yyyy-MM-dd") +
                (_employee.TerminationDate.HasValue ? "  (left " + _employee.TerminationDate.Value.ToString("yyyy-MM-dd") + ")" : "");
            lblPayValue.Text = _employee.PayType == PayType.Salaried
                ? (_employee.AnnualSalary ?? 0).ToString("C2", Usd) + " per year"
                : (_employee.HourlyRate ?? 0).ToString("C2", Usd) + " per hour";
            lblPensionValue.Text = _employee.PensionOptIn ? "Enrolled" : "Not enrolled";
            lblDeductionsValue.Text = _employee.OtherDeductions.ToString("C2", Usd) + " per month";

            gridSalaryHistory.DataSource = _employees.GetSalaryHistory(EmployeeId);

            var isAdmin = Session.IsAdmin;
            var isOwn = Session.CurrentUser.EmployeeId == EmployeeId;
            gridPayslips.DataSource = isAdmin || isOwn ? _payRuns.GetPayslipsForEmployee(EmployeeId, !isAdmin) : null;

            btnAddRaise.Visible = btnEdit.Visible = isAdmin;
            btnAddRaise.Enabled = _employee.IsActive;
            btnToggleActive.Visible = isAdmin;
            btnToggleActive.Text = _employee.IsActive ? "Deactivate" : "Re-activate";
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            using (var dlg = new EmployeeEditForm(EmployeeId))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK) LoadEmployee();
            }
        }

        private void btnAddRaise_Click(object sender, EventArgs e)
        {
            using (var dlg = new RaiseDialog(_employee))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    LoadEmployee();
                    tabs.SelectedTab = tabSalary;
                }
            }
        }

        private void btnToggleActive_Click(object sender, EventArgs e)
        {
            var activate = !_employee.IsActive;
            var question = activate ? "Re-activate " + _employee.FullName + "?" : "Deactivate " + _employee.FullName + "?\r\n\r\nThe employee will be excluded from future pay runs.";
            if (!UiHelpers.Confirm(this, question)) return;
            _employees.SetActive(EmployeeId, activate, Session.Email);
            LoadEmployee();
        }

        private void btnOpenPayslip_Click(object sender, EventArgs e)
        {
            var row = gridPayslips.CurrentRow;
            if (row == null) return;
            var payslip = row.DataBoundItem as Payslip;
            if (payslip == null) return;
            MainForm.Instance.OpenChild(() => new PayslipForm(payslip.Id), f => f.PayslipId == payslip.Id);
        }

        private void gridPayslips_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnOpenPayslip_Click(sender, e);
        }
    }
}
