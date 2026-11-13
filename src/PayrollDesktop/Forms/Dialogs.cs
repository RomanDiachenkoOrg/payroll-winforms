using System;
using System.Windows.Forms;
using PayrollDesktop.Data;
using PayrollDesktop.Models;
using PayrollDesktop.Services;

namespace PayrollDesktop.Forms
{
    /// <summary>Records a salary / hourly rate change for an employee.</summary>
    public partial class RaiseDialog : Form
    {
        private readonly Employee _employee;

        public RaiseDialog(Employee employee)
        {
            InitializeComponent();
            _employee = employee;
            Text = "Pay change - " + employee.FullName;
            lblCurrentValue.Text = (employee.CurrentRate ?? 0).ToString("N2") + (employee.PayType == PayType.Salaried ? " per year" : " per hour");
            lblNewAmount.Text = employee.PayType == PayType.Salaried ? "New annual salary:" : "New hourly rate:";
            dtpEffective.Value = DateTime.Today;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            decimal amount;
            var error = ValidationRules.PositiveAmount(txtNewAmount.Text, "New amount", out amount);
            if (error != null)
            {
                errorProvider.SetError(txtNewAmount, error);
                DialogResult = DialogResult.None;
                return;
            }
            if (dtpEffective.Value.Date < _employee.HireDate.Date)
            {
                errorProvider.SetError(dtpEffective, "The effective date cannot be before the hire date.");
                DialogResult = DialogResult.None;
                return;
            }

            new EmployeeRepository().AddRaise(_employee.Id, amount, dtpEffective.Value, txtReason.Text, Session.Email);
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    /// <summary>Create / edit a department.</summary>
    public partial class DepartmentEditDialog : Form
    {
        private readonly Department _department;
        private readonly DepartmentRepository _repository = new DepartmentRepository();

        public DepartmentEditDialog(Department department)
        {
            InitializeComponent();
            _department = department ?? new Department();
            Text = department == null ? "New department" : "Edit department";
            txtName.Text = _department.Name;
            txtCode.Text = _department.Code;
            txtDescription.Text = _department.Description;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            var ok = true;
            var nameError = ValidationRules.Required(txtName.Text, "Name");
            if (nameError == null && _repository.NameExists(txtName.Text, _department.Id == 0 ? (int?)null : _department.Id))
                nameError = "A department with this name already exists.";
            if (nameError != null) { errorProvider.SetError(txtName, nameError); ok = false; }

            var codeError = ValidationRules.Required(txtCode.Text, "Code");
            if (codeError == null && txtCode.Text.Trim().Length > 10) codeError = "Code must be at most 10 characters.";
            if (codeError != null) { errorProvider.SetError(txtCode, codeError); ok = false; }

            if (!ok)
            {
                DialogResult = DialogResult.None;
                return;
            }

            _department.Name = txtName.Text.Trim();
            _department.Code = txtCode.Text.Trim().ToUpperInvariant();
            _department.Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim();
            _repository.Save(_department, Session.Email);
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    /// <summary>Asks for the reason when a timesheet is rejected.</summary>
    public partial class RejectReasonDialog : Form
    {
        public RejectReasonDialog(string employeeName)
        {
            InitializeComponent();
            lblPrompt.Text = "Reason for rejecting the timesheet of " + employeeName + ":";
        }

        public string Reason
        {
            get { return txtReason.Text.Trim(); }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            if (txtReason.Text.Trim().Length < 5)
            {
                errorProvider.SetError(txtReason, "Please enter a reason (at least 5 characters).");
                DialogResult = DialogResult.None;
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    /// <summary>Creates a pay run for a period.</summary>
    public partial class NewPayRunDialog : Form
    {
        public NewPayRunDialog()
        {
            InitializeComponent();
            var settings = new SettingsRepository().Load();
            var last = new PayRunRepository().GetLastPeriodEnd();
            var start = DateHelper.StartOfMonth(last.HasValue ? last.Value.AddDays(1) : DateTime.Today);
            dtpStart.Value = start;
            dtpEnd.Value = DateHelper.EndOfMonth(start);
            dtpPayDate.Value = DateHelper.PayDateFor(start, settings.PayDayOfMonth);
        }

        public PayRun CreatedPayRun { get; private set; }

        private void btnOk_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            PayRun created;
            var error = new PayRunService().Create(txtName.Text, dtpStart.Value, dtpEnd.Value, dtpPayDate.Value, out created);
            if (error != null)
            {
                errorProvider.SetError(error.Contains("pay date") ? (Control)dtpPayDate : dtpEnd, error);
                DialogResult = DialogResult.None;
                return;
            }
            CreatedPayRun = created;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
