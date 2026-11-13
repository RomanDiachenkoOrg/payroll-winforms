namespace PayrollDesktop.Forms
{
    partial class EmployeeDetailsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private System.Windows.Forms.Label Field(string caption, string valueName, int y)
        {
            var label = new System.Windows.Forms.Label();
            label.AutoSize = true;
            label.Location = new System.Drawing.Point(16, y);
            label.Name = valueName.Replace("Value", "Caption");
            label.Text = caption;
            this.tabProfile.Controls.Add(label);

            var value = new System.Windows.Forms.Label();
            value.AutoSize = true;
            value.Location = new System.Drawing.Point(150, y);
            value.Name = valueName;
            value.AccessibleName = caption.TrimEnd(':');
            this.tabProfile.Controls.Add(value);
            return value;
        }

        private System.Windows.Forms.DataGridViewTextBoxColumn Column(string property, string header, string format = null)
        {
            var col = new System.Windows.Forms.DataGridViewTextBoxColumn();
            col.DataPropertyName = property;
            col.HeaderText = header;
            col.Name = "col" + property;
            if (format != null)
            {
                col.DefaultCellStyle.Format = format;
                if (format == "N2") col.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            }
            return col;
        }

        private void InitializeComponent()
        {
            this.lblName = new System.Windows.Forms.Label();
            this.tabs = new System.Windows.Forms.TabControl();
            this.tabProfile = new System.Windows.Forms.TabPage();
            this.tabSalary = new System.Windows.Forms.TabPage();
            this.tabPayslips = new System.Windows.Forms.TabPage();
            this.gridSalaryHistory = new System.Windows.Forms.DataGridView();
            this.gridPayslips = new System.Windows.Forms.DataGridView();
            this.pnlButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnAddRaise = new System.Windows.Forms.Button();
            this.btnToggleActive = new System.Windows.Forms.Button();
            this.btnOpenPayslip = new System.Windows.Forms.Button();
            this.tabs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridSalaryHistory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridPayslips)).BeginInit();
            this.SuspendLayout();
            //
            // lblName
            //
            this.lblName.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblName.Height = 40;
            this.lblName.Name = "lblName";
            this.lblName.Padding = new System.Windows.Forms.Padding(8, 6, 0, 0);
            //
            // tabs
            //
            this.tabs.Controls.Add(this.tabProfile);
            this.tabs.Controls.Add(this.tabSalary);
            this.tabs.Controls.Add(this.tabPayslips);
            this.tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabs.Name = "tabs";
            //
            // tabProfile
            //
            this.tabProfile.Name = "tabProfile";
            this.tabProfile.Text = "Profile";
            this.tabProfile.UseVisualStyleBackColor = true;
            this.lblNumberValue = Field("Employee no.:", "lblNumberValue", 16);
            this.lblTitleValue = Field("Job title:", "lblTitleValue", 42);
            this.lblDepartmentValue = Field("Department:", "lblDepartmentValue", 68);
            this.lblEmailValue = Field("Email:", "lblEmailValue", 94);
            this.lblPhoneValue = Field("Phone:", "lblPhoneValue", 120);
            this.lblHireDateValue = Field("Hire date:", "lblHireDateValue", 146);
            this.lblPayValue = Field("Pay:", "lblPayValue", 172);
            this.lblPensionValue = Field("Pension:", "lblPensionValue", 198);
            this.lblDeductionsValue = Field("Other deductions:", "lblDeductionsValue", 224);
            //
            // tabSalary
            //
            this.tabSalary.Controls.Add(this.gridSalaryHistory);
            this.tabSalary.Name = "tabSalary";
            this.tabSalary.Text = "Salary history";
            this.tabSalary.UseVisualStyleBackColor = true;
            this.gridSalaryHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                Column("EffectiveDate", "Effective", "yyyy-MM-dd"),
                Column("PayType", "Pay type"),
                Column("Amount", "Amount", "N2"),
                Column("Reason", "Reason"),
                Column("ChangedBy", "Changed by")});
            this.gridSalaryHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridSalaryHistory.Name = "gridSalaryHistory";
            this.gridSalaryHistory.AccessibleName = "Salary history";
            //
            // tabPayslips
            //
            this.tabPayslips.Controls.Add(this.gridPayslips);
            this.tabPayslips.Name = "tabPayslips";
            this.tabPayslips.Text = "Payslips";
            this.tabPayslips.UseVisualStyleBackColor = true;
            this.gridPayslips.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                Column("PayRunName", "Pay run"),
                Column("PayDate", "Pay date", "yyyy-MM-dd"),
                Column("PayRunStatus", "Status"),
                Column("Gross", "Gross", "N2"),
                Column("TotalDeductions", "Deductions", "N2"),
                Column("Net", "Net", "N2")});
            this.gridPayslips.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridPayslips.Name = "gridPayslips";
            this.gridPayslips.AccessibleName = "Payslips";
            this.gridPayslips.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridPayslips_CellDoubleClick);
            //
            // pnlButtons
            //
            this.pnlButtons.Controls.Add(this.btnEdit);
            this.pnlButtons.Controls.Add(this.btnAddRaise);
            this.pnlButtons.Controls.Add(this.btnToggleActive);
            this.pnlButtons.Controls.Add(this.btnOpenPayslip);
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButtons.Height = 40;
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Padding = new System.Windows.Forms.Padding(6);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(100, 27);
            this.btnEdit.Text = "&Edit...";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            this.btnAddRaise.Name = "btnAddRaise";
            this.btnAddRaise.Size = new System.Drawing.Size(100, 27);
            this.btnAddRaise.Text = "Add &raise...";
            this.btnAddRaise.Click += new System.EventHandler(this.btnAddRaise_Click);
            this.btnToggleActive.Name = "btnToggleActive";
            this.btnToggleActive.Size = new System.Drawing.Size(100, 27);
            this.btnToggleActive.Text = "Deactivate";
            this.btnToggleActive.Click += new System.EventHandler(this.btnToggleActive_Click);
            this.btnOpenPayslip.Name = "btnOpenPayslip";
            this.btnOpenPayslip.Size = new System.Drawing.Size(110, 27);
            this.btnOpenPayslip.Text = "&Open payslip";
            this.btnOpenPayslip.Click += new System.EventHandler(this.btnOpenPayslip_Click);
            //
            // EmployeeDetailsForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(760, 460);
            this.Controls.Add(this.tabs);
            this.Controls.Add(this.pnlButtons);
            this.Controls.Add(this.lblName);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "EmployeeDetailsForm";
            this.Text = "Employee";
            this.Load += new System.EventHandler(this.EmployeeDetailsForm_Load);
            this.tabs.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridSalaryHistory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridPayslips)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabProfile;
        private System.Windows.Forms.TabPage tabSalary;
        private System.Windows.Forms.TabPage tabPayslips;
        private System.Windows.Forms.Label lblNumberValue;
        private System.Windows.Forms.Label lblTitleValue;
        private System.Windows.Forms.Label lblDepartmentValue;
        private System.Windows.Forms.Label lblEmailValue;
        private System.Windows.Forms.Label lblPhoneValue;
        private System.Windows.Forms.Label lblHireDateValue;
        private System.Windows.Forms.Label lblPayValue;
        private System.Windows.Forms.Label lblPensionValue;
        private System.Windows.Forms.Label lblDeductionsValue;
        private System.Windows.Forms.DataGridView gridSalaryHistory;
        private System.Windows.Forms.DataGridView gridPayslips;
        private System.Windows.Forms.FlowLayoutPanel pnlButtons;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnAddRaise;
        private System.Windows.Forms.Button btnToggleActive;
        private System.Windows.Forms.Button btnOpenPayslip;
    }
}
