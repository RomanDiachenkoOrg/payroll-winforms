using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using PayrollDesktop.Data;
using PayrollDesktop.Models;
using PayrollDesktop.Services;

namespace PayrollDesktop.Forms
{
    public partial class DashboardForm : Form
    {
        private static readonly CultureInfo Usd = CultureInfo.GetCultureInfo("en-US");
        private List<KeyValuePair<string, decimal>> _chartData = new List<KeyValuePair<string, decimal>>();

        public DashboardForm()
        {
            InitializeComponent();
            UiHelpers.SetupGrid(gridActivity);
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            RefreshData();
        }

        public void RefreshData()
        {
            var payRuns = new PayRunRepository();
            var user = Session.CurrentUser;

            lblHeadcountValue.Text = new EmployeeRepository().CountActive().ToString();

            var lastPaid = payRuns.GetLatest(PayRunStatus.Paid);
            if (lastPaid != null)
            {
                var slips = payRuns.GetPayslips(lastPaid.Id);
                lblLastPayrollValue.Text = slips.Sum(p => p.Gross).ToString("C2", Usd);
                lblLastPayrollCaption.Text = "Last payroll (gross) - " + lastPaid.Name;

                var table = payRuns.GetCostByDepartment(lastPaid.PeriodStart, lastPaid.PeriodEnd);
                _chartData = table.Rows.Cast<DataRow>()
                    .Select(r => new KeyValuePair<string, decimal>((string)r["Department"], Convert.ToDecimal(r["Gross"])))
                    .ToList();
            }
            else
            {
                lblLastPayrollValue.Text = "-";
                _chartData.Clear();
            }

            int? dept = Session.IsManager ? user.DepartmentId : null;
            if (Session.CurrentUser.Role == UserRole.Employee) lblPendingCaption.Text = "Timesheets awaiting approval (all)";
            lblPendingValue.Text = new TimesheetRepository().CountPending(dept).ToString();

            var next = payRuns.GetNextUnpaid();
            if (next != null)
            {
                lblNextPayValue.Text = next.PayDate.ToString("MMM d, yyyy");
                lblNextPayCaption.Text = "Next pay date - " + next.Name + " (" + next.Status + ")";
            }
            else
            {
                var settings = new SettingsRepository().Load();
                var date = DateHelper.PayDateFor(DateHelper.StartOfMonth(DateTime.Today), settings.PayDayOfMonth);
                if (date < DateTime.Today) date = DateHelper.PayDateFor(DateHelper.StartOfMonth(DateTime.Today).AddMonths(1), settings.PayDayOfMonth);
                lblNextPayValue.Text = date.ToString("MMM d, yyyy");
            }

            grpActivity.Visible = Session.IsAdmin;
            if (Session.IsAdmin) gridActivity.DataSource = new AuditRepository().GetRecent(15);

            pnlChart.Invalidate();
        }

        private void pnlChart_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(pnlChart.BackColor);
            if (_chartData.Count == 0)
            {
                g.DrawString("No paid payroll yet.", Font, Brushes.Gray, 10, 10);
                return;
            }

            var max = _chartData.Max(d => d.Value);
            const int labelWidth = 110, valueWidth = 110, barHeight = 22, gap = 12;
            var barArea = pnlChart.ClientSize.Width - labelWidth - valueWidth - 30;
            var y = 12;

            using (var brush = new SolidBrush(Color.FromArgb(13, 110, 253)))
            using (var track = new SolidBrush(Color.FromArgb(235, 239, 244)))
            {
                foreach (var item in _chartData)
                {
                    var width = max == 0 ? 0 : (int)(barArea * (item.Value / max));
                    g.DrawString(item.Key, Font, Brushes.Black, 10, y + 3);
                    g.FillRectangle(track, labelWidth, y, barArea, barHeight);
                    g.FillRectangle(brush, labelWidth, y, Math.Max(1, width), barHeight);
                    g.DrawString(item.Value.ToString("C0", Usd), Font, Brushes.Black, labelWidth + barArea + 10, y + 3);
                    y += barHeight + gap;
                }
            }
        }

        private void pnlChart_Resize(object sender, EventArgs e)
        {
            pnlChart.Invalidate();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshData();
        }
    }
}
