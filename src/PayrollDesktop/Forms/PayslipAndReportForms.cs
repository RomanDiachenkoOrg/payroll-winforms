using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing.Printing;
using System.Globalization;
using System.Windows.Forms;
using PayrollDesktop.Data;
using PayrollDesktop.Models;
using PayrollDesktop.Printing;
using PayrollDesktop.Services;

namespace PayrollDesktop.Forms
{
    /// <summary>Payslip breakdown with print, print preview and CSV export.</summary>
    public partial class PayslipForm : Form
    {
        private static readonly CultureInfo Usd = CultureInfo.GetCultureInfo("en-US");
        private Payslip _payslip;

        public PayslipForm(int payslipId)
        {
            InitializeComponent();
            PayslipId = payslipId;
        }

        public int PayslipId { get; private set; }

        private void PayslipForm_Load(object sender, EventArgs e)
        {
            _payslip = new PayRunRepository().GetPayslip(PayslipId);
            var user = Session.CurrentUser;
            var allowed = _payslip != null && (Session.IsAdmin ||
                (_payslip.EmployeeId == user.EmployeeId && (_payslip.PayRunStatus == PayRunStatus.Approved || _payslip.PayRunStatus == PayRunStatus.Paid)));
            if (!allowed)
            {
                UiHelpers.Error(this, "This payslip is not available.");
                BeginInvoke(new Action(Close));
                return;
            }

            Text = "Payslip - " + _payslip.EmployeeName + " - " + _payslip.PeriodStart.ToString("MMMM yyyy");
            lblEmployeeValue.Text = _payslip.EmployeeName + " (" + _payslip.EmployeeNumber + ")";
            lblDepartmentValue.Text = _payslip.DepartmentName + ", " + _payslip.JobTitle;
            lblPeriodValue.Text = _payslip.PeriodStart.ToString("yyyy-MM-dd") + " - " + _payslip.PeriodEnd.ToString("yyyy-MM-dd") +
                "   (pay date " + _payslip.PayDate.ToString("yyyy-MM-dd") + ", " + _payslip.PayRunStatus + ")";

            var rows = new List<string[]>();
            if (_payslip.PayType == PayType.Hourly)
            {
                rows.Add(new[] { "Regular hours", _payslip.RegularHours.ToString("0.##"), "" });
                rows.Add(new[] { "Overtime hours", _payslip.OvertimeHours.ToString("0.##"), "" });
                rows.Add(new[] { "Hourly rate", "", (_payslip.Rate ?? 0).ToString("C2", Usd) });
            }
            else
            {
                rows.Add(new[] { "Annual salary", "", (_payslip.Rate ?? 0).ToString("C2", Usd) });
            }
            rows.Add(new[] { "Gross pay", "", _payslip.Gross.ToString("C2", Usd) });
            rows.Add(new[] { "Income tax", "", (-_payslip.IncomeTax).ToString("C2", Usd) });
            rows.Add(new[] { "Social contribution", "", (-_payslip.SocialContribution).ToString("C2", Usd) });
            rows.Add(new[] { "Pension", "", (-_payslip.Pension).ToString("C2", Usd) });
            rows.Add(new[] { "Other deductions", "", (-_payslip.OtherDeductions).ToString("C2", Usd) });
            rows.Add(new[] { "Net pay", "", _payslip.Net.ToString("C2", Usd) });

            lvBreakdown.Items.Clear();
            foreach (var r in rows) lvBreakdown.Items.Add(new ListViewItem(r));
            lvBreakdown.Items[lvBreakdown.Items.Count - 1].Font = new System.Drawing.Font(lvBreakdown.Font, System.Drawing.FontStyle.Bold);
        }

        private void btnPrintPreview_Click(object sender, EventArgs e)
        {
            using (var doc = new PayslipPrintDocument(_payslip))
            using (var preview = new PrintPreviewDialog { Document = doc, Width = 900, Height = 700 })
            {
                preview.ShowDialog(this);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            using (var doc = new PayslipPrintDocument(_payslip))
            using (var dlg = new PrintDialog { Document = doc, UseEXDialog = true })
            {
                if (dlg.ShowDialog(this) == DialogResult.OK) doc.Print();
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            var p = _payslip;
            var csv = CsvExporter.ToCsv(new[] { "Item", "Value" }, new List<object[]>
            {
                new object[] { "Employee", p.EmployeeName + " (" + p.EmployeeNumber + ")" },
                new object[] { "Department", p.DepartmentName },
                new object[] { "Period", p.PeriodStart.ToString("yyyy-MM-dd") + " - " + p.PeriodEnd.ToString("yyyy-MM-dd") },
                new object[] { "Pay date", p.PayDate },
                new object[] { "Pay type", p.PayType.ToString() },
                new object[] { "Regular hours", p.RegularHours },
                new object[] { "Overtime hours", p.OvertimeHours },
                new object[] { "Gross pay", p.Gross },
                new object[] { "Income tax", p.IncomeTax },
                new object[] { "Social contribution", p.SocialContribution },
                new object[] { "Pension", p.Pension },
                new object[] { "Other deductions", p.OtherDeductions },
                new object[] { "Net pay", p.Net }
            });
            UiHelpers.ExportCsv(this, "payslip-" + p.EmployeeNumber + "-" + p.PeriodStart.ToString("yyyy-MM") + ".csv", csv);
        }
    }

    /// <summary>Payroll cost by department for a date range.</summary>
    public partial class ReportForm : Form
    {
        public ReportForm()
        {
            InitializeComponent();
            UiHelpers.SetupGrid(gridReport);
            dtpFrom.Value = DateHelper.StartOfMonth(DateTime.Today).AddMonths(-3);
            dtpTo.Value = DateHelper.EndOfMonth(DateTime.Today);
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
            RunReport();
        }

        private void RunReport()
        {
            errorProvider.Clear();
            if (dtpTo.Value.Date < dtpFrom.Value.Date)
            {
                errorProvider.SetError(dtpTo, "The end date must be after the start date.");
                return;
            }

            var table = new PayRunRepository().GetCostByDepartment(dtpFrom.Value, dtpTo.Value);
            if (table.Rows.Count > 0)
            {
                var total = table.NewRow();
                total["Department"] = "Total";
                foreach (DataColumn c in table.Columns)
                {
                    if (c.ColumnName == "Department") continue;
                    double sum = 0;
                    foreach (DataRow r in table.Rows) sum += Convert.ToDouble(r[c]);
                    total[c] = Convert.ChangeType(Math.Round(sum, 2), c.DataType);
                }
                table.Rows.Add(total);
            }
            gridReport.DataSource = table;
            lblInfo.Text = table.Rows.Count == 0
                ? "No approved or paid payroll in this period."
                : "Approved and paid pay runs whose period lies inside the selected range.";
            btnExport.Enabled = table.Rows.Count > 0;
        }

        private void btnRun_Click(object sender, EventArgs e) { RunReport(); }

        private void btnExport_Click(object sender, EventArgs e)
        {
            var table = gridReport.DataSource as DataTable;
            if (table == null) return;
            new AuditRepository().Write(Session.Email, "Export", "Report", null,
                "Cost by department " + dtpFrom.Value.ToString("yyyy-MM-dd") + ".." + dtpTo.Value.ToString("yyyy-MM-dd"));
            UiHelpers.ExportCsv(this, string.Format("payroll-cost-{0:yyyyMMdd}-{1:yyyyMMdd}.csv", dtpFrom.Value, dtpTo.Value), CsvExporter.ToCsv(table));
        }
    }
}
