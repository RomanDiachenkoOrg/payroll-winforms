namespace PayrollDesktop.Forms
{
    partial class EmployeeEditForm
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

        private System.Windows.Forms.Label AddLabel(string name, string text, int y)
        {
            var label = new System.Windows.Forms.Label();
            label.AutoSize = true;
            label.Location = new System.Drawing.Point(16, y + 3);
            label.Name = name;
            label.Text = text;
            this.Controls.Add(label);
            return label;
        }

        private void Place(System.Windows.Forms.Control control, string name, int y, int width, int tabIndex)
        {
            control.Location = new System.Drawing.Point(150, y);
            control.Name = name;
            control.Size = new System.Drawing.Size(width, 23);
            control.TabIndex = tabIndex;
            this.Controls.Add(control);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtJobTitle = new System.Windows.Forms.TextBox();
            this.cboDepartment = new System.Windows.Forms.ComboBox();
            this.dtpHireDate = new System.Windows.Forms.DateTimePicker();
            this.cboPayType = new System.Windows.Forms.ComboBox();
            this.txtAnnualSalary = new System.Windows.Forms.TextBox();
            this.txtHourlyRate = new System.Windows.Forms.TextBox();
            this.chkPension = new System.Windows.Forms.CheckBox();
            this.txtOtherDeductions = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();

            this.lblFirstName = AddLabel("lblFirstName", "&First name:", 16);
            Place(this.txtFirstName, "txtFirstName", 16, 220, 0);
            this.lblLastName = AddLabel("lblLastName", "&Last name:", 48);
            Place(this.txtLastName, "txtLastName", 48, 220, 1);
            this.lblEmail = AddLabel("lblEmail", "&Email:", 80);
            Place(this.txtEmail, "txtEmail", 80, 220, 2);
            this.lblPhone = AddLabel("lblPhone", "P&hone:", 112);
            Place(this.txtPhone, "txtPhone", 112, 220, 3);
            this.lblJobTitle = AddLabel("lblJobTitle", "&Job title:", 144);
            Place(this.txtJobTitle, "txtJobTitle", 144, 220, 4);
            this.lblDepartment = AddLabel("lblDepartment", "&Department:", 176);
            this.cboDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            Place(this.cboDepartment, "cboDepartment", 176, 220, 5);
            this.lblHireDate = AddLabel("lblHireDate", "Hire &date:", 208);
            this.dtpHireDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            Place(this.dtpHireDate, "dtpHireDate", 208, 130, 6);
            this.lblPayType = AddLabel("lblPayType", "&Pay type:", 240);
            this.cboPayType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPayType.SelectedIndexChanged += new System.EventHandler(this.cboPayType_SelectedIndexChanged);
            Place(this.cboPayType, "cboPayType", 240, 130, 7);
            this.lblAnnualSalary = AddLabel("lblAnnualSalary", "Annual &salary (USD):", 272);
            Place(this.txtAnnualSalary, "txtAnnualSalary", 272, 130, 8);
            this.lblHourlyRate = AddLabel("lblHourlyRate", "Hourly &rate (USD):", 304);
            Place(this.txtHourlyRate, "txtHourlyRate", 304, 130, 9);
            this.lblOtherDeductions = AddLabel("lblOtherDeductions", "&Other deductions/mo:", 336);
            Place(this.txtOtherDeductions, "txtOtherDeductions", 336, 130, 10);
            this.chkPension.Text = "Enrolled in pension plan (3%)";
            Place(this.chkPension, "chkPension", 368, 220, 11);
            //
            // btnSave
            //
            this.btnSave.Location = new System.Drawing.Point(214, 412);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 27);
            this.btnSave.TabIndex = 12;
            this.btnSave.Text = "&Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnCancel
            //
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(295, 412);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 27);
            this.btnCancel.TabIndex = 13;
            this.btnCancel.Text = "Cancel";
            //
            // errorProvider
            //
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            //
            // EmployeeEditForm
            //
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(400, 456);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EmployeeEditForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Employee";
            this.Load += new System.EventHandler(this.EmployeeEditForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblJobTitle;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.Label lblHireDate;
        private System.Windows.Forms.Label lblPayType;
        private System.Windows.Forms.Label lblAnnualSalary;
        private System.Windows.Forms.Label lblHourlyRate;
        private System.Windows.Forms.Label lblOtherDeductions;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtJobTitle;
        private System.Windows.Forms.ComboBox cboDepartment;
        private System.Windows.Forms.DateTimePicker dtpHireDate;
        private System.Windows.Forms.ComboBox cboPayType;
        private System.Windows.Forms.TextBox txtAnnualSalary;
        private System.Windows.Forms.TextBox txtHourlyRate;
        private System.Windows.Forms.CheckBox chkPension;
        private System.Windows.Forms.TextBox txtOtherDeductions;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}
