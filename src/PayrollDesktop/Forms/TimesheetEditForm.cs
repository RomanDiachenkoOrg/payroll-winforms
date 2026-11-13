using System;
using System.Linq;
using System.Windows.Forms;
using PayrollDesktop.Data;
using PayrollDesktop.Models;
using PayrollDesktop.Services;

namespace PayrollDesktop.Forms
{
    /// <summary>Weekly timesheet (Monday to Sunday) entry dialog.</summary>
    public partial class TimesheetEditForm : Form
    {
        private readonly TimesheetRepository _repository = new TimesheetRepository();
        private readonly TimesheetService _service = new TimesheetService();
        private readonly int? _timesheetId;
        private Timesheet _timesheet;
        private NumericUpDown[] _days;

        public TimesheetEditForm(int? timesheetId)
        {
            InitializeComponent();
            _timesheetId = timesheetId;
            _days = new[] { nudMon, nudTue, nudWed, nudThu, nudFri, nudSat, nudSun };
            foreach (var d in _days) d.ValueChanged += (s, e) => UpdateTotal();
        }

        private void TimesheetEditForm_Load(object sender, EventArgs e)
        {
            var employees = Session.IsAdmin
                ? new EmployeeRepository().GetActive()
                : new EmployeeRepository().GetActive().Where(x => x.Id == Session.CurrentUser.EmployeeId).ToList();
            cboEmployee.DataSource = employees;
            cboEmployee.DisplayMember = "FullName";
            cboEmployee.ValueMember = "Id";

            if (_timesheetId.HasValue)
            {
                _timesheet = _repository.Get(_timesheetId.Value);
                if (!employees.Any(x => x.Id == _timesheet.EmployeeId))
                {
                    // Reviewers can open timesheets of people they cannot enter time for.
                    cboEmployee.DataSource = null;
                    cboEmployee.Items.Add(_timesheet.EmployeeName);
                    cboEmployee.SelectedIndex = 0;
                }
                else
                {
                    cboEmployee.SelectedValue = _timesheet.EmployeeId;
                }
                dtpWeek.Value = _timesheet.WeekStart;
                for (var i = 0; i < 7; i++) _days[i].Value = _timesheet.Hours[i];
                txtNotes.Text = _timesheet.Notes;
                Text = "Timesheet - " + _timesheet.EmployeeName;
            }
            else
            {
                _timesheet = new Timesheet { Status = TimesheetStatus.Draft, WeekStart = DateHelper.StartOfWeek(DateTime.Today) };
                if (Session.CurrentUser.EmployeeId.HasValue && employees.Any(x => x.Id == Session.CurrentUser.EmployeeId))
                    cboEmployee.SelectedValue = Session.CurrentUser.EmployeeId.Value;
                dtpWeek.Value = _timesheet.WeekStart;
                for (var i = 0; i < 5; i++) _days[i].Value = 8;
                Text = "New timesheet";
            }

            lblStatusValue.Text = _timesheet.Status.ToString();
            lblRejection.Visible = _timesheet.Status == TimesheetStatus.Rejected;
            lblRejection.Text = "Rejected: " + _timesheet.RejectionReason;

            var editable = _timesheet.Id == 0 || TimesheetService.CanEdit(_timesheet);
            cboEmployee.Enabled = editable && Session.IsAdmin && _timesheet.Id == 0;
            dtpWeek.Enabled = txtNotes.Enabled = btnSave.Enabled = btnSubmit.Enabled = editable;
            foreach (var d in _days) d.Enabled = editable;
            UpdateDayLabels();
            UpdateTotal();
        }

        private void dtpWeek_ValueChanged(object sender, EventArgs e)
        {
            UpdateDayLabels();
        }

        private void UpdateDayLabels()
        {
            var monday = DateHelper.StartOfWeek(dtpWeek.Value);
            lblWeekRange.Text = monday.ToString("MMM d") + " - " + monday.AddDays(6).ToString("MMM d, yyyy");
        }

        private void UpdateTotal()
        {
            lblTotalValue.Text = _days.Sum(d => d.Value).ToString("0.##");
        }

        private bool SaveTimesheet()
        {
            errorProvider.Clear();
            if (!(cboEmployee.SelectedItem is Employee) && _timesheet.Id == 0)
            {
                errorProvider.SetError(cboEmployee, "Select an employee.");
                return false;
            }

            if (cboEmployee.SelectedItem is Employee) _timesheet.EmployeeId = ((Employee)cboEmployee.SelectedItem).Id;
            _timesheet.WeekStart = dtpWeek.Value.Date;
            for (var i = 0; i < 7; i++) _timesheet.Hours[i] = _days[i].Value;
            _timesheet.Notes = string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim();

            var error = _service.Save(_timesheet);
            if (error != null)
            {
                errorProvider.SetError(error.Contains("week") ? (Control)dtpWeek : lblTotalValue, error);
                return false;
            }
            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!SaveTimesheet()) return;
            MainForm.Instance.SetStatus("Timesheet saved as draft.");
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!SaveTimesheet()) return;
            var reloaded = _repository.Get(_timesheet.Id);
            var error = _service.Submit(reloaded);
            if (error != null)
            {
                UiHelpers.Error(this, error);
                return;
            }
            MainForm.Instance.SetStatus("Timesheet submitted for approval.");
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
