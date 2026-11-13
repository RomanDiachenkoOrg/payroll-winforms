using System;
using System.Linq;
using System.Windows.Forms;
using PayrollDesktop.Data;
using PayrollDesktop.Models;
using PayrollDesktop.Services;

namespace PayrollDesktop.Forms
{
    public partial class EmployeeListForm : Form
    {
        private readonly EmployeeRepository _repository = new EmployeeRepository();
        private readonly EmployeeSearch _search = new EmployeeSearch();
        private int _totalCount;
        private bool _loading;

        public EmployeeListForm()
        {
            InitializeComponent();
            UiHelpers.SetupGrid(gridEmployees);
        }

        private void EmployeeListForm_Load(object sender, EventArgs e)
        {
            _loading = true;
            cboDepartment.Items.Add("(All departments)");
            foreach (var d in new DepartmentRepository().GetAll()) cboDepartment.Items.Add(d);
            cboDepartment.SelectedIndex = 0;

            cboStatus.Items.AddRange(new object[] { EmployeeStatusFilter.Active, EmployeeStatusFilter.Inactive, EmployeeStatusFilter.All });
            cboStatus.SelectedIndex = 0;
            _loading = false;

            var admin = Session.IsAdmin;
            btnNew.Visible = btnEdit.Visible = btnDeactivate.Visible = admin;

            LoadPage();
        }

        public void LoadPage()
        {
            var table = _repository.Search(_search, out _totalCount);
            gridEmployees.DataSource = table;

            var pages = Math.Max(1, (int)Math.Ceiling(_totalCount / (double)_search.PageSize));
            lblPage.Text = string.Format("Page {0} of {1}  ({2} employees)", _search.Page, pages, _totalCount);
            btnPrev.Enabled = _search.Page > 1;
            btnNext.Enabled = _search.Page < pages;
            UpdateButtons();
        }

        private void ApplyFilter()
        {
            if (_loading) return;
            _search.Text = txtSearch.Text;
            var dept = cboDepartment.SelectedItem as Department;
            _search.DepartmentId = dept == null ? (int?)null : dept.Id;
            _search.Status = (EmployeeStatusFilter)cboStatus.SelectedItem;
            _search.Page = 1;
            LoadPage();
        }

        private void UpdateButtons()
        {
            var id = UiHelpers.SelectedId(gridEmployees);
            btnEdit.Enabled = btnDetails.Enabled = id.HasValue;
            var row = gridEmployees.CurrentRow;
            btnDeactivate.Enabled = id.HasValue && row != null && Convert.ToString(row.Cells["Status"].Value) == "Active";
        }

        private void btnSearch_Click(object sender, EventArgs e) { ApplyFilter(); }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ApplyFilter();
            }
        }

        private void cboFilter_SelectedIndexChanged(object sender, EventArgs e) { ApplyFilter(); }

        private void btnClear_Click(object sender, EventArgs e)
        {
            _loading = true;
            txtSearch.Clear();
            cboDepartment.SelectedIndex = 0;
            cboStatus.SelectedIndex = 0;
            _loading = false;
            ApplyFilter();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            _search.Page--;
            LoadPage();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            _search.Page++;
            LoadPage();
        }

        private void gridEmployees_SelectionChanged(object sender, EventArgs e) { UpdateButtons(); }

        private void gridEmployees_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnDetails_Click(sender, e);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            using (var dlg = new EmployeeEditForm(null))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    LoadPage();
                    MainForm.Instance.SetStatus("Employee " + dlg.Employee.FullName + " created.");
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var id = UiHelpers.SelectedId(gridEmployees);
            if (!id.HasValue) return;
            using (var dlg = new EmployeeEditForm(id))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK) LoadPage();
            }
        }

        private void btnDetails_Click(object sender, EventArgs e)
        {
            var id = UiHelpers.SelectedId(gridEmployees);
            if (!id.HasValue) return;
            MainForm.Instance.OpenChild(() => new EmployeeDetailsForm(id.Value), f => f.EmployeeId == id.Value);
        }

        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            var id = UiHelpers.SelectedId(gridEmployees);
            if (!id.HasValue) return;
            var name = Convert.ToString(gridEmployees.CurrentRow.Cells["Name"].Value);
            if (!UiHelpers.Confirm(this, "Deactivate " + name + "?\r\n\r\nThe employee will be excluded from future pay runs.")) return;

            _repository.SetActive(id.Value, false, Session.Email);
            LoadPage();
            MainForm.Instance.SetStatus(name + " was deactivated.");
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            var table = gridEmployees.DataSource as System.Data.DataTable;
            if (table == null) return;
            UiHelpers.ExportCsv(this, "employees.csv", CsvExporter.ToCsv(table, "Id"));
        }
    }
}
