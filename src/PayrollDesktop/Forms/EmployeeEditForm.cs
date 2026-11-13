using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using PayrollDesktop.Data;
using PayrollDesktop.Models;
using PayrollDesktop.Services;

namespace PayrollDesktop.Forms
{
    /// <summary>Modal dialog to create or edit an employee.</summary>
    public partial class EmployeeEditForm : Form
    {
        private readonly EmployeeRepository _repository = new EmployeeRepository();
        private readonly int? _employeeId;

        public EmployeeEditForm(int? employeeId)
        {
            InitializeComponent();
            _employeeId = employeeId;
        }

        public Employee Employee { get; private set; }

        private void EmployeeEditForm_Load(object sender, EventArgs e)
        {
            cboDepartment.DataSource = new DepartmentRepository().GetAll();
            cboDepartment.DisplayMember = "Name";
            cboDepartment.ValueMember = "Id";
            cboPayType.DataSource = Enum.GetValues(typeof(PayType));
            dtpHireDate.MaxDate = DateTime.Today.AddYears(1);

            if (_employeeId.HasValue)
            {
                Employee = _repository.Get(_employeeId.Value);
                Text = "Edit employee - " + Employee.EmployeeNumber;
                txtFirstName.Text = Employee.FirstName;
                txtLastName.Text = Employee.LastName;
                txtEmail.Text = Employee.Email;
                txtPhone.Text = Employee.Phone;
                txtJobTitle.Text = Employee.JobTitle;
                cboDepartment.SelectedValue = Employee.DepartmentId;
                dtpHireDate.Value = Employee.HireDate;
                cboPayType.SelectedItem = Employee.PayType;
                txtAnnualSalary.Text = Employee.AnnualSalary.HasValue ? Employee.AnnualSalary.Value.ToString("0.00") : "";
                txtHourlyRate.Text = Employee.HourlyRate.HasValue ? Employee.HourlyRate.Value.ToString("0.00") : "";
                chkPension.Checked = Employee.PensionOptIn;
                txtOtherDeductions.Text = Employee.OtherDeductions.ToString("0.00");
            }
            else
            {
                Text = "New employee";
                dtpHireDate.Value = DateTime.Today;
                cboPayType.SelectedItem = PayType.Salaried;
                txtOtherDeductions.Text = "120.00";
            }
            UpdatePayFields();
        }

        private void cboPayType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdatePayFields();
        }

        private void UpdatePayFields()
        {
            var salaried = cboPayType.SelectedItem is PayType && (PayType)cboPayType.SelectedItem == PayType.Salaried;
            txtAnnualSalary.Enabled = lblAnnualSalary.Enabled = salaried;
            txtHourlyRate.Enabled = lblHourlyRate.Enabled = !salaried;
            errorProvider.SetError(salaried ? (Control)txtHourlyRate : txtAnnualSalary, "");
        }

        private bool ValidateForm()
        {
            errorProvider.Clear();
            var ok = true;

            ok &= Check(txtFirstName, ValidationRules.Required(txtFirstName.Text, "First name"));
            ok &= Check(txtLastName, ValidationRules.Required(txtLastName.Text, "Last name"));
            ok &= Check(txtJobTitle, ValidationRules.Required(txtJobTitle.Text, "Job title"));

            var emailError = ValidationRules.Email(txtEmail.Text);
            if (emailError == null && _repository.EmailExists(txtEmail.Text, _employeeId))
                emailError = "This email is already used by another employee.";
            ok &= Check(txtEmail, emailError);

            ok &= Check(cboDepartment, cboDepartment.SelectedItem == null ? "Select a department." : null);
            ok &= Check(dtpHireDate, ValidationRules.HireDate(dtpHireDate.Value, DateTime.Today));

            decimal amount;
            if ((PayType)cboPayType.SelectedItem == PayType.Salaried)
                ok &= Check(txtAnnualSalary, ValidationRules.PositiveAmount(txtAnnualSalary.Text, "Annual salary", out amount));
            else
                ok &= Check(txtHourlyRate, ValidationRules.PositiveAmount(txtHourlyRate.Text, "Hourly rate", out amount));

            decimal other;
            if (!decimal.TryParse(txtOtherDeductions.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out other) || other < 0)
                ok &= Check(txtOtherDeductions, "Other deductions must be zero or a positive number.");

            return ok;
        }

        private bool Check(Control control, string error)
        {
            if (error == null) return true;
            errorProvider.SetError(control, error);
            return false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
            {
                DialogResult = DialogResult.None;
                return;
            }

            var payType = (PayType)cboPayType.SelectedItem;
            var employee = Employee ?? new Employee();
            employee.FirstName = txtFirstName.Text.Trim();
            employee.LastName = txtLastName.Text.Trim();
            employee.Email = txtEmail.Text.Trim().ToLowerInvariant();
            employee.Phone = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim();
            employee.JobTitle = txtJobTitle.Text.Trim();
            employee.DepartmentId = (int)cboDepartment.SelectedValue;
            employee.HireDate = dtpHireDate.Value.Date;
            employee.PayType = payType;
            employee.AnnualSalary = payType == PayType.Salaried ? decimal.Parse(txtAnnualSalary.Text) : (decimal?)null;
            employee.HourlyRate = payType == PayType.Hourly ? decimal.Parse(txtHourlyRate.Text) : (decimal?)null;
            employee.PensionOptIn = chkPension.Checked;
            employee.OtherDeductions = decimal.Parse(txtOtherDeductions.Text);

            if (employee.Id == 0) _repository.Insert(employee, Session.Email);
            else _repository.Update(employee, Session.Email);

            Employee = employee;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
