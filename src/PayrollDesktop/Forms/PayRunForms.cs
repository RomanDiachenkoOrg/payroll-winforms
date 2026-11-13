using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using PayrollDesktop.Data;
using PayrollDesktop.Models;
using PayrollDesktop.Services;

namespace PayrollDesktop.Forms
{
    public partial class PayRunListForm : Form
    {
        private readonly PayRunRepository _repository = new PayRunRepository();

        public PayRunListForm()
        {
            InitializeComponent();
            UiHelpers.SetupGrid(gridPayRuns);
        }

        private void PayRunListForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        public void LoadData()
        {
            gridPayRuns.DataSource = _repository.GetList();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            using (var dlg = new NewPayRunDialog())
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                LoadData();
                var id = dlg.CreatedPayRun.Id;
                MainForm.Instance.OpenChild(() => new PayRunDetailForm(id), f => f.PayRunId == id);
            }
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            var id = UiHelpers.SelectedId(gridPayRuns);
            if (!id.HasValue) return;
            MainForm.Instance.OpenChild(() => new PayRunDetailForm(id.Value), f => f.PayRunId == id.Value);
        }

        private void gridPayRuns_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnOpen_Click(sender, e);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }

    /// <summary>Pay run review: calculate, check lines, approve, mark paid, export.</summary>
    public partial class PayRunDetailForm : Form
    {
        private static readonly CultureInfo Usd = CultureInfo.GetCultureInfo("en-US");
        private readonly PayRunRepository _repository = new PayRunRepository();
        private readonly PayRunService _service = new PayRunService();
        private PayRun _run;

        public PayRunDetailForm(int payRunId)
        {
            InitializeComponent();
            PayRunId = payRunId;
            UiHelpers.SetupGrid(gridLines);
            gridLines.AutoGenerateColumns = false;
        }

        public int PayRunId { get; private set; }

        private void PayRunDetailForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            _run = _repository.Get(PayRunId);
            if (_run == null)
            {
                Close();
                return;
            }

            var lines = _repository.GetPayslips(PayRunId);
            gridLines.DataSource = lines;

            Text = _run.Name;
            lblTitle.Text = _run.Name;
            lblPeriodValue.Text = _run.PeriodStart.ToString("yyyy-MM-dd") + " - " + _run.PeriodEnd.ToString("yyyy-MM-dd");
            lblPayDateValue.Text = _run.PayDate.ToString("yyyy-MM-dd");
            lblStatusValue.Text = _run.Status.ToString() + (_run.IsLocked ? " (locked)" : "");
            lblTotalsValue.Text = string.Format("{0} payslips    Gross {1}    Deductions {2}    Net {3}",
                lines.Count,
                lines.Sum(p => p.Gross).ToString("C2", Usd),
                lines.Sum(p => p.TotalDeductions).ToString("C2", Usd),
                lines.Sum(p => p.Net).ToString("C2", Usd));

            btnCalculate.Enabled = PayRunService.CanCalculate(_run);
            btnCalculate.Text = _run.Status == PayRunStatus.Draft ? "&Calculate" : "Re&calculate";
            btnApprove.Enabled = PayRunService.CanApprove(_run);
            btnMarkPaid.Enabled = PayRunService.CanMarkPaid(_run);
            btnDelete.Enabled = _run.Status == PayRunStatus.Draft || _run.Status == PayRunStatus.Calculated;
            btnExport.Enabled = lines.Count > 0;
        }

        private void RefreshList()
        {
            var list = MainForm.Instance.MdiChildren.OfType<PayRunListForm>().FirstOrDefault();
            if (list != null) list.LoadData();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            int count;
            var error = _service.Calculate(PayRunId, out count);
            Cursor = Cursors.Default;
            if (error != null) { UiHelpers.Error(this, error); return; }
            LoadData();
            RefreshList();
            MainForm.Instance.SetStatus(count + " payslips calculated. Review the lines before approving.");
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            if (!UiHelpers.Confirm(this, "Approve " + _run.Name + "?")) return;
            var error = _service.Approve(PayRunId);
            if (error != null) { UiHelpers.Error(this, error); return; }
            LoadData();
            RefreshList();
        }

        private void btnMarkPaid_Click(object sender, EventArgs e)
        {
            if (!UiHelpers.Confirm(this, "Mark " + _run.Name + " as paid?\r\n\r\nThe pay run will be locked and cannot be changed.")) return;
            var error = _service.MarkPaid(PayRunId);
            if (error != null) { UiHelpers.Error(this, error); return; }
            LoadData();
            RefreshList();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!UiHelpers.Confirm(this, "Delete " + _run.Name + " and its payslips?")) return;
            var error = _service.Delete(PayRunId);
            if (error != null) { UiHelpers.Error(this, error); return; }
            RefreshList();
            Close();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            var lines = _repository.GetPayslips(PayRunId);
            var csv = CsvExporter.ToCsv(
                new[] { "EmployeeNumber", "Employee", "Department", "PayType", "RegularHours", "OvertimeHours", "Gross", "IncomeTax", "SocialContribution", "OtherDeductions", "Net" },
                lines.Select(p => new object[]
                {
                    p.EmployeeNumber, p.EmployeeName, p.DepartmentName, p.PayType.ToString(), p.RegularHours, p.OvertimeHours,
                    p.Gross, p.IncomeTax, p.SocialContribution, p.OtherDeductions, p.Net
                }));
            UiHelpers.ExportCsv(this, "payrun-" + _run.PeriodStart.ToString("yyyy-MM") + ".csv", csv);
        }

        private void btnOpenPayslip_Click(object sender, EventArgs e)
        {
            var p = gridLines.CurrentRow == null ? null : gridLines.CurrentRow.DataBoundItem as Payslip;
            if (p == null) return;
            MainForm.Instance.OpenChild(() => new PayslipForm(p.Id), f => f.PayslipId == p.Id);
        }

        private void gridLines_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnOpenPayslip_Click(sender, e);
        }
    }
}
