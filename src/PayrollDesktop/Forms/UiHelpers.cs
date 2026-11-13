using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using PayrollDesktop.Services;

namespace PayrollDesktop.Forms
{
    internal static class UiHelpers
    {
        public const string AppTitle = "Acme Payroll";

        private static readonly string[] MoneyColumns =
            { "Rate", "Gross", "Net", "Income tax", "Tax", "Social", "Pension", "Other", "Amount" };

        /// <summary>Common look for read-only list grids.</summary>
        public static void SetupGrid(DataGridView grid)
        {
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersVisible = false;
            grid.BackgroundColor = SystemColors.Window;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            grid.DataBindingComplete += (s, e) => FormatColumns(grid);
        }

        public static void FormatColumns(DataGridView grid)
        {
            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (col.Name == "Id") col.Visible = false;
                if (Array.IndexOf(MoneyColumns, col.Name) >= 0)
                {
                    col.DefaultCellStyle.Format = "N2";
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
        }

        public static int? SelectedId(DataGridView grid)
        {
            if (grid.CurrentRow == null) return null;
            var view = grid.CurrentRow.DataBoundItem as DataRowView;
            if (view == null || !view.Row.Table.Columns.Contains("Id")) return null;
            return Convert.ToInt32(view["Id"]);
        }

        public static void Info(IWin32Window owner, string message)
        {
            MessageBox.Show(owner, message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Error(IWin32Window owner, string message)
        {
            MessageBox.Show(owner, message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static bool Confirm(IWin32Window owner, string message)
        {
            return MessageBox.Show(owner, message, AppTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        public static void ExportCsv(IWin32Window owner, string defaultName, string csv)
        {
            using (var dlg = new SaveFileDialog { Filter = "CSV files (*.csv)|*.csv", FileName = defaultName, Title = "Export to CSV" })
            {
                if (dlg.ShowDialog(owner) != DialogResult.OK) return;
                CsvExporter.Save(dlg.FileName, csv);
                if (MainForm.Instance != null) MainForm.Instance.SetStatus("Exported " + dlg.FileName);
            }
        }
    }
}
