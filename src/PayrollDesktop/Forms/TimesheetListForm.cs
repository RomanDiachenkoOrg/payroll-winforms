using System;
using System.Windows.Forms;
using PayrollDesktop.Data;
using PayrollDesktop.Models;
using PayrollDesktop.Services;

namespace PayrollDesktop.Forms
{
    public partial class TimesheetListForm : Form
    {
        private readonly TimesheetRepository _repository = new TimesheetRepository();
        private readonly TimesheetService _service = new TimesheetService();

        public TimesheetListForm()
        {
            InitializeComponent();
            UiHelpers.SetupGrid(gridTimesheets);
        }

        private void TimesheetListForm_Load(object sender, EventArgs e)
        {
            cboStatus.Items.Add("(All)");
            foreach (TimesheetStatus s in Enum.GetValues(typeof(TimesheetStatus))) cboStatus.Items.Add(s);
            cboStatus.SelectedIndex = Session.CanReviewTimesheets ? 2 : 0;

            btnApprove.Visible = btnReject.Visible = Session.CanReviewTimesheets;
            btnNew.Enabled = Session.IsAdmin || Session.CurrentUser.EmployeeId.HasValue;
        }

        public void LoadData()
        {
            TimesheetStatus? status = cboStatus.SelectedItem is TimesheetStatus ? (TimesheetStatus)cboStatus.SelectedItem : (TimesheetStatus?)null;
            var user = Session.CurrentUser;
            int? employeeId = null, departmentId = null;
            if (user.Role == UserRole.Employee) employeeId = user.EmployeeId ?? -1;
            else if (user.Role == UserRole.Manager) departmentId = user.DepartmentId ?? -1;

            gridTimesheets.DataSource = _repository.Search(status, employeeId, departmentId);
            lblCount.Text = gridTimesheets.Rows.Count + " timesheet(s)";
            UpdateButtons();
        }

        private Timesheet Selected()
        {
            var id = UiHelpers.SelectedId(gridTimesheets);
            return id.HasValue ? _repository.Get(id.Value) : null;
        }

        private void UpdateButtons()
        {
            var t = Selected();
            btnOpen.Enabled = t != null;
            btnSubmit.Enabled = t != null && TimesheetService.CanEdit(t);
            btnApprove.Enabled = btnReject.Enabled = t != null && TimesheetService.CanReview(t);
        }

        private void cboStatus_SelectedIndexChanged(object sender, EventArgs e) { LoadData(); }

        private void gridTimesheets_SelectionChanged(object sender, EventArgs e) { UpdateButtons(); }

        private void gridTimesheets_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnOpen_Click(sender, e);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            using (var dlg = new TimesheetEditForm(null))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK) LoadData();
            }
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            var id = UiHelpers.SelectedId(gridTimesheets);
            if (!id.HasValue) return;
            using (var dlg = new TimesheetEditForm(id))
            {
                dlg.ShowDialog(this);
                LoadData();
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            Run(t => _service.Submit(t), "Timesheet submitted for approval.");
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            var t = Selected();
            if (t == null) return;
            if (!UiHelpers.Confirm(this, string.Format("Approve the timesheet of {0} for the week of {1:yyyy-MM-dd} ({2:0.##} hours)?", t.EmployeeName, t.WeekStart, t.TotalHours))) return;
            Run(x => _service.Approve(x), "Timesheet approved.");
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            var t = Selected();
            if (t == null) return;
            using (var dlg = new RejectReasonDialog(t.EmployeeName))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                Run(x => _service.Reject(x, dlg.Reason), "Timesheet rejected.");
            }
        }

        private void Run(Func<Timesheet, string> action, string success)
        {
            var t = Selected();
            if (t == null) return;
            var error = action(t);
            if (error != null)
            {
                UiHelpers.Error(this, error);
                return;
            }
            LoadData();
            MainForm.Instance.SetStatus(success);
        }
    }
}
