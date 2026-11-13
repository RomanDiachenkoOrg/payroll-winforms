namespace PayrollDesktop.Forms
{
    partial class TimesheetEditForm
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

        private System.Windows.Forms.NumericUpDown Day(string name, string caption, int index)
        {
            var x = 16 + index * 70;
            var label = new System.Windows.Forms.Label();
            label.AutoSize = true;
            label.Location = new System.Drawing.Point(x, 110);
            label.Name = "lbl" + name;
            label.Text = caption;
            this.Controls.Add(label);

            var nud = new System.Windows.Forms.NumericUpDown();
            nud.DecimalPlaces = 2;
            nud.Increment = 0.25M;
            nud.Maximum = 24M;
            nud.Minimum = 0M;
            nud.Location = new System.Drawing.Point(x, 130);
            nud.Name = "nud" + name;
            nud.Size = new System.Drawing.Size(62, 23);
            nud.TabIndex = 2 + index;
            nud.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            nud.AccessibleName = caption + " hours";
            this.Controls.Add(nud);
            return nud;
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblEmployee = new System.Windows.Forms.Label();
            this.cboEmployee = new System.Windows.Forms.ComboBox();
            this.lblWeek = new System.Windows.Forms.Label();
            this.dtpWeek = new System.Windows.Forms.DateTimePicker();
            this.lblWeekRange = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblTotalValue = new System.Windows.Forms.Label();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblStatusValue = new System.Windows.Forms.Label();
            this.lblRejection = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            //
            // header fields
            //
            this.lblEmployee.AutoSize = true;
            this.lblEmployee.Location = new System.Drawing.Point(16, 19);
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.Text = "&Employee:";
            this.cboEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEmployee.Location = new System.Drawing.Point(110, 16);
            this.cboEmployee.Name = "cboEmployee";
            this.cboEmployee.Size = new System.Drawing.Size(250, 23);
            this.cboEmployee.TabIndex = 0;
            this.lblWeek.AutoSize = true;
            this.lblWeek.Location = new System.Drawing.Point(16, 53);
            this.lblWeek.Name = "lblWeek";
            this.lblWeek.Text = "&Week of:";
            this.dtpWeek.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpWeek.Location = new System.Drawing.Point(110, 50);
            this.dtpWeek.Name = "dtpWeek";
            this.dtpWeek.Size = new System.Drawing.Size(120, 23);
            this.dtpWeek.TabIndex = 1;
            this.dtpWeek.ValueChanged += new System.EventHandler(this.dtpWeek_ValueChanged);
            this.lblWeekRange.AutoSize = true;
            this.lblWeekRange.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblWeekRange.Location = new System.Drawing.Point(240, 53);
            this.lblWeekRange.Name = "lblWeekRange";
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(16, 82);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "Status:";
            this.lblStatusValue.AutoSize = true;
            this.lblStatusValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatusValue.Location = new System.Drawing.Point(110, 82);
            this.lblStatusValue.Name = "lblStatusValue";
            //
            // days
            //
            this.nudMon = Day("Mon", "Mon", 0);
            this.nudTue = Day("Tue", "Tue", 1);
            this.nudWed = Day("Wed", "Wed", 2);
            this.nudThu = Day("Thu", "Thu", 3);
            this.nudFri = Day("Fri", "Fri", 4);
            this.nudSat = Day("Sat", "Sat", 5);
            this.nudSun = Day("Sun", "Sun", 6);
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(16, 166);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Text = "Total hours:";
            this.lblTotalValue.AutoSize = true;
            this.lblTotalValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalValue.Location = new System.Drawing.Point(110, 166);
            this.lblTotalValue.Name = "lblTotalValue";
            //
            // notes
            //
            this.lblNotes.AutoSize = true;
            this.lblNotes.Location = new System.Drawing.Point(16, 196);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Text = "&Notes:";
            this.txtNotes.Location = new System.Drawing.Point(110, 193);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(390, 50);
            this.txtNotes.TabIndex = 9;
            this.lblRejection.ForeColor = System.Drawing.Color.Firebrick;
            this.lblRejection.Location = new System.Drawing.Point(16, 252);
            this.lblRejection.Name = "lblRejection";
            this.lblRejection.Size = new System.Drawing.Size(484, 32);
            //
            // buttons
            //
            this.btnSave.Location = new System.Drawing.Point(230, 292);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(85, 27);
            this.btnSave.TabIndex = 10;
            this.btnSave.Text = "Save &draft";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnSubmit.Location = new System.Drawing.Point(321, 292);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(95, 27);
            this.btnSubmit.TabIndex = 11;
            this.btnSubmit.Text = "Save && &submit";
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(422, 292);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(78, 27);
            this.btnClose.TabIndex = 12;
            this.btnClose.Text = "Close";
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            //
            // TimesheetEditForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(520, 334);
            this.Controls.Add(this.lblEmployee);
            this.Controls.Add(this.cboEmployee);
            this.Controls.Add(this.lblWeek);
            this.Controls.Add(this.dtpWeek);
            this.Controls.Add(this.lblWeekRange);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblStatusValue);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblTotalValue);
            this.Controls.Add(this.lblNotes);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.lblRejection);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.btnClose);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TimesheetEditForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Timesheet";
            this.Load += new System.EventHandler(this.TimesheetEditForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblEmployee;
        private System.Windows.Forms.ComboBox cboEmployee;
        private System.Windows.Forms.Label lblWeek;
        private System.Windows.Forms.DateTimePicker dtpWeek;
        private System.Windows.Forms.Label lblWeekRange;
        private System.Windows.Forms.NumericUpDown nudMon;
        private System.Windows.Forms.NumericUpDown nudTue;
        private System.Windows.Forms.NumericUpDown nudWed;
        private System.Windows.Forms.NumericUpDown nudThu;
        private System.Windows.Forms.NumericUpDown nudFri;
        private System.Windows.Forms.NumericUpDown nudSat;
        private System.Windows.Forms.NumericUpDown nudSun;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblTotalValue;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblStatusValue;
        private System.Windows.Forms.Label lblRejection;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}
