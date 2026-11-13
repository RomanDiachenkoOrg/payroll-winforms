using System;
using System.Data;
using System.Windows.Forms;
using PayrollDesktop.Data;
using PayrollDesktop.Models;
using PayrollDesktop.Services;

namespace PayrollDesktop.Forms
{
    public partial class DepartmentListForm : Form
    {
        private readonly DepartmentRepository _repository = new DepartmentRepository();

        public DepartmentListForm()
        {
            InitializeComponent();
            UiHelpers.SetupGrid(gridDepartments);
        }

        private void DepartmentListForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            gridDepartments.DataSource = _repository.GetListWithHeadcount();
        }

        private Department SelectedDepartment()
        {
            if (gridDepartments.CurrentRow == null) return null;
            var row = ((DataRowView)gridDepartments.CurrentRow.DataBoundItem).Row;
            return new Department
            {
                Id = Convert.ToInt32(row["Id"]),
                Name = (string)row["Name"],
                Code = (string)row["Code"],
                Description = row["Description"] as string
            };
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            using (var dlg = new DepartmentEditDialog(null))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK) LoadData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var d = SelectedDepartment();
            if (d == null) return;
            using (var dlg = new DepartmentEditDialog(d))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK) LoadData();
            }
        }

        private void gridDepartments_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnEdit_Click(sender, e);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var d = SelectedDepartment();
            if (d == null) return;
            if (!UiHelpers.Confirm(this, "Delete department \"" + d.Name + "\"? This cannot be undone.")) return;

            var error = _repository.Delete(d.Id, Session.Email);
            if (error != null)
            {
                UiHelpers.Error(this, error);
                return;
            }
            LoadData();
            MainForm.Instance.SetStatus("Department " + d.Name + " deleted.");
        }
    }
}
