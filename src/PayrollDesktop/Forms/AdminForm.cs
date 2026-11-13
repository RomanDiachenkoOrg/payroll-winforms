using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using PayrollDesktop.Data;
using PayrollDesktop.Models;
using PayrollDesktop.Services;

namespace PayrollDesktop.Forms
{
    /// <summary>Administration: tax brackets and rates, users, audit log.</summary>
    public partial class AdminForm : Form
    {
        private readonly SettingsRepository _settings = new SettingsRepository();
        private readonly AuditRepository _audit = new AuditRepository();

        public AdminForm()
        {
            InitializeComponent();
            UiHelpers.SetupGrid(gridUsers);
            UiHelpers.SetupGrid(gridAudit);
        }

        public void ShowTab(int index)
        {
            tabs.SelectedIndex = index;
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            LoadSettings();
            gridUsers.DataSource = new UserRepository().GetList();

            cboAction.Items.Add("(Any)");
            foreach (var a in _audit.GetActions()) cboAction.Items.Add(a);
            cboAction.SelectedIndex = 0;
            dtpAuditFrom.Value = DateTime.Today.AddDays(-90);
            dtpAuditFrom.Checked = false;
            dtpAuditTo.Checked = false;
            LoadAudit();
        }

        private void LoadSettings()
        {
            var s = _settings.Load();
            nudSocial.Value = s.SocialContributionRate * 100;
            nudPension.Value = s.PensionRate * 100;
            nudOvertimeMultiplier.Value = s.OvertimeMultiplier;
            nudOvertimeThreshold.Value = s.WeeklyOvertimeThreshold;
            nudPayDay.Value = s.PayDayOfMonth;

            gridBrackets.Rows.Clear();
            foreach (var b in s.Brackets)
            {
                gridBrackets.Rows.Add(b.LowerBound.ToString("0.00"), b.UpperBound.HasValue ? b.UpperBound.Value.ToString("0.00") : "",
                    (b.Rate * 100).ToString("0.##"));
            }
        }

        private void btnSaveSettings_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            var brackets = new List<TaxBracket>();
            foreach (DataGridViewRow row in gridBrackets.Rows)
            {
                if (row.IsNewRow) continue;
                decimal lower, rate, upperValue;
                var upperText = Convert.ToString(row.Cells[colUpper.Index].Value);
                if (!decimal.TryParse(Convert.ToString(row.Cells[colLower.Index].Value), NumberStyles.Number, CultureInfo.CurrentCulture, out lower)
                    || !decimal.TryParse(Convert.ToString(row.Cells[colRate.Index].Value), NumberStyles.Number, CultureInfo.CurrentCulture, out rate)
                    || (!string.IsNullOrWhiteSpace(upperText) && !decimal.TryParse(upperText, NumberStyles.Number, CultureInfo.CurrentCulture, out upperValue)))
                {
                    errorProvider.SetError(gridBrackets, "Row " + (row.Index + 1) + ": enter valid numbers.");
                    return;
                }
                decimal? upper = null;
                if (!string.IsNullOrWhiteSpace(upperText)) upper = decimal.Parse(upperText, NumberStyles.Number, CultureInfo.CurrentCulture);
                brackets.Add(new TaxBracket { LowerBound = lower, UpperBound = upper, Rate = rate / 100m });
            }

            var error = ValidateBrackets(brackets);
            if (error != null)
            {
                errorProvider.SetError(gridBrackets, error);
                return;
            }

            if (!UiHelpers.Confirm(this, "Save the new payroll settings? They apply to all future calculations.")) return;

            var settings = new PayrollSettings
            {
                SocialContributionRate = nudSocial.Value / 100m,
                PensionRate = nudPension.Value / 100m,
                OvertimeMultiplier = nudOvertimeMultiplier.Value,
                WeeklyOvertimeThreshold = nudOvertimeThreshold.Value,
                PayDayOfMonth = (int)nudPayDay.Value,
                Brackets = brackets.OrderBy(b => b.LowerBound).ToList()
            };
            _settings.Save(settings, Session.Email);
            MainForm.Instance.SetStatus("Payroll settings saved.");
            LoadSettings();
        }

        internal static string ValidateBrackets(IList<TaxBracket> brackets)
        {
            if (brackets.Count == 0) return "At least one tax bracket is required.";
            var ordered = brackets.OrderBy(b => b.LowerBound).ToList();
            if (ordered[0].LowerBound != 0) return "The first bracket must start at 0.";
            for (var i = 0; i < ordered.Count; i++)
            {
                var b = ordered[i];
                if (b.Rate < 0 || b.Rate > 1) return "Bracket " + (i + 1) + ": rate must be between 0 and 100%.";
                var last = i == ordered.Count - 1;
                if (last && b.UpperBound.HasValue) return "The last bracket must not have an upper limit.";
                if (!last && (!b.UpperBound.HasValue || b.UpperBound.Value != ordered[i + 1].LowerBound))
                    return "Bracket " + (i + 1) + ": upper limit must equal the next bracket's lower limit.";
            }
            return null;
        }

        private void btnReloadSettings_Click(object sender, EventArgs e) { LoadSettings(); }

        private void LoadAudit()
        {
            var action = cboAction.SelectedIndex > 0 ? (string)cboAction.SelectedItem : null;
            gridAudit.DataSource = _audit.Search(txtAuditUser.Text,
                action,
                dtpAuditFrom.Checked ? dtpAuditFrom.Value : (DateTime?)null,
                dtpAuditTo.Checked ? dtpAuditTo.Value : (DateTime?)null);
        }

        private void btnAuditFilter_Click(object sender, EventArgs e) { LoadAudit(); }
    }
}
