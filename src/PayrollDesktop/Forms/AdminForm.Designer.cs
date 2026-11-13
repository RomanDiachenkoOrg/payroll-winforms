using System.Drawing;
using System.Windows.Forms;

namespace PayrollDesktop.Forms
{
    partial class AdminForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private NumericUpDown Rate(string name, string caption, int y, decimal max, int decimals)
        {
            this.tabSettings.Controls.Add(new Label { AutoSize = true, Location = new Point(16, y + 3), Name = name.Replace("nud", "lbl"), Text = caption });
            var nud = new NumericUpDown { Location = new Point(230, y), Name = name, Size = new Size(90, 23), Maximum = max, DecimalPlaces = decimals, TextAlign = HorizontalAlignment.Right };
            nud.AccessibleName = caption.TrimEnd(':');
            this.tabSettings.Controls.Add(nud);
            return nud;
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tabs = new TabControl();
            this.tabSettings = new TabPage();
            this.tabUsers = new TabPage();
            this.tabAudit = new TabPage();
            this.gridBrackets = new DataGridView();
            this.colLower = new DataGridViewTextBoxColumn();
            this.colUpper = new DataGridViewTextBoxColumn();
            this.colRate = new DataGridViewTextBoxColumn();
            this.btnSaveSettings = new Button();
            this.btnReloadSettings = new Button();
            this.gridUsers = new DataGridView();
            this.pnlAuditFilter = new Panel();
            this.txtAuditUser = new TextBox();
            this.cboAction = new ComboBox();
            this.dtpAuditFrom = new DateTimePicker();
            this.dtpAuditTo = new DateTimePicker();
            this.btnAuditFilter = new Button();
            this.gridAudit = new DataGridView();
            this.errorProvider = new ErrorProvider(this.components) { ContainerControl = this, BlinkStyle = ErrorBlinkStyle.NeverBlink };
            ((System.ComponentModel.ISupportInitialize)(this.gridBrackets)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridUsers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridAudit)).BeginInit();
            this.SuspendLayout();

            this.tabs.Dock = DockStyle.Fill;
            this.tabs.Name = "tabs";
            this.tabs.TabPages.AddRange(new[] { this.tabSettings, this.tabUsers, this.tabAudit });

            // --- Tax & rates
            this.tabSettings.Name = "tabSettings";
            this.tabSettings.Text = "Tax & rates";
            this.tabSettings.UseVisualStyleBackColor = true;
            this.nudSocial = Rate("nudSocial", "Social contribution (%):", 16, 100, 2);
            this.nudPension = Rate("nudPension", "Pension contribution (%):", 46, 100, 2);
            this.nudOvertimeMultiplier = Rate("nudOvertimeMultiplier", "Overtime multiplier:", 76, 3, 2);
            this.nudOvertimeThreshold = Rate("nudOvertimeThreshold", "Weekly overtime threshold (h):", 106, 80, 1);
            this.nudPayDay = Rate("nudPayDay", "Pay day of month:", 136, 31, 0);
            this.nudPayDay.Minimum = 1;
            this.tabSettings.Controls.Add(new Label { AutoSize = true, Location = new Point(16, 176), Name = "lblBrackets", Text = "Monthly income tax brackets (leave 'To' empty for no limit):" });
            this.colLower.HeaderText = "From (USD)";
            this.colLower.Name = "colLower";
            this.colUpper.HeaderText = "To (USD)";
            this.colUpper.Name = "colUpper";
            this.colRate.HeaderText = "Rate (%)";
            this.colRate.Name = "colRate";
            this.gridBrackets.Columns.AddRange(new DataGridViewColumn[] { this.colLower, this.colUpper, this.colRate });
            this.gridBrackets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.gridBrackets.Location = new Point(16, 198);
            this.gridBrackets.Name = "gridBrackets";
            this.gridBrackets.AccessibleName = "Tax brackets";
            this.gridBrackets.Size = new Size(420, 150);
            this.gridBrackets.RowHeadersWidth = 24;
            this.tabSettings.Controls.Add(this.gridBrackets);
            this.btnSaveSettings.Location = new Point(16, 360);
            this.btnSaveSettings.Name = "btnSaveSettings";
            this.btnSaveSettings.Size = new Size(110, 27);
            this.btnSaveSettings.Text = "&Save settings";
            this.btnSaveSettings.Click += new System.EventHandler(this.btnSaveSettings_Click);
            this.btnReloadSettings.Location = new Point(132, 360);
            this.btnReloadSettings.Name = "btnReloadSettings";
            this.btnReloadSettings.Size = new Size(90, 27);
            this.btnReloadSettings.Text = "&Discard";
            this.btnReloadSettings.Click += new System.EventHandler(this.btnReloadSettings_Click);
            this.tabSettings.Controls.Add(this.btnSaveSettings);
            this.tabSettings.Controls.Add(this.btnReloadSettings);

            // --- Users
            this.tabUsers.Name = "tabUsers";
            this.tabUsers.Text = "Users";
            this.tabUsers.UseVisualStyleBackColor = true;
            this.gridUsers.Dock = DockStyle.Fill;
            this.gridUsers.Name = "gridUsers";
            this.gridUsers.AccessibleName = "Users";
            this.tabUsers.Controls.Add(this.gridUsers);

            // --- Audit log
            this.tabAudit.Name = "tabAudit";
            this.tabAudit.Text = "Audit log";
            this.tabAudit.UseVisualStyleBackColor = true;
            this.pnlAuditFilter.Dock = DockStyle.Top;
            this.pnlAuditFilter.Height = 40;
            this.pnlAuditFilter.Name = "pnlAuditFilter";
            this.pnlAuditFilter.Controls.Add(new Label { AutoSize = true, Location = new Point(8, 12), Name = "lblAuditUser", Text = "User:" });
            this.txtAuditUser.Location = new Point(48, 9);
            this.txtAuditUser.Name = "txtAuditUser";
            this.txtAuditUser.Size = new Size(150, 23);
            this.txtAuditUser.AccessibleName = "User";
            this.pnlAuditFilter.Controls.Add(new Label { AutoSize = true, Location = new Point(208, 12), Name = "lblAction", Text = "Action:" });
            this.cboAction.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboAction.Location = new Point(258, 9);
            this.cboAction.Name = "cboAction";
            this.cboAction.Size = new Size(130, 23);
            this.cboAction.AccessibleName = "Action";
            this.pnlAuditFilter.Controls.Add(new Label { AutoSize = true, Location = new Point(398, 12), Name = "lblAuditFrom", Text = "From:" });
            this.dtpAuditFrom.Format = DateTimePickerFormat.Short;
            this.dtpAuditFrom.ShowCheckBox = true;
            this.dtpAuditFrom.Location = new Point(440, 9);
            this.dtpAuditFrom.Name = "dtpAuditFrom";
            this.dtpAuditFrom.Size = new Size(120, 23);
            this.pnlAuditFilter.Controls.Add(new Label { AutoSize = true, Location = new Point(568, 12), Name = "lblAuditTo", Text = "To:" });
            this.dtpAuditTo.Format = DateTimePickerFormat.Short;
            this.dtpAuditTo.ShowCheckBox = true;
            this.dtpAuditTo.Location = new Point(596, 9);
            this.dtpAuditTo.Name = "dtpAuditTo";
            this.dtpAuditTo.Size = new Size(120, 23);
            this.btnAuditFilter.Location = new Point(726, 8);
            this.btnAuditFilter.Name = "btnAuditFilter";
            this.btnAuditFilter.Size = new Size(80, 25);
            this.btnAuditFilter.Text = "&Filter";
            this.btnAuditFilter.Click += new System.EventHandler(this.btnAuditFilter_Click);
            this.pnlAuditFilter.Controls.AddRange(new Control[] { this.txtAuditUser, this.cboAction, this.dtpAuditFrom, this.dtpAuditTo, this.btnAuditFilter });
            this.gridAudit.Dock = DockStyle.Fill;
            this.gridAudit.Name = "gridAudit";
            this.gridAudit.AccessibleName = "Audit log";
            this.tabAudit.Controls.Add(this.gridAudit);
            this.tabAudit.Controls.Add(this.pnlAuditFilter);

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(900, 480);
            this.Controls.Add(this.tabs);
            this.Font = new Font("Segoe UI", 9F);
            this.Name = "AdminForm";
            this.Text = "Administration";
            this.Load += new System.EventHandler(this.AdminForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridBrackets)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridUsers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridAudit)).EndInit();
            this.ResumeLayout(false);
        }

        private TabControl tabs;
        private TabPage tabSettings;
        private TabPage tabUsers;
        private TabPage tabAudit;
        private NumericUpDown nudSocial;
        private NumericUpDown nudPension;
        private NumericUpDown nudOvertimeMultiplier;
        private NumericUpDown nudOvertimeThreshold;
        private NumericUpDown nudPayDay;
        private DataGridView gridBrackets;
        private DataGridViewTextBoxColumn colLower;
        private DataGridViewTextBoxColumn colUpper;
        private DataGridViewTextBoxColumn colRate;
        private Button btnSaveSettings;
        private Button btnReloadSettings;
        private DataGridView gridUsers;
        private Panel pnlAuditFilter;
        private TextBox txtAuditUser;
        private ComboBox cboAction;
        private DateTimePicker dtpAuditFrom;
        private DateTimePicker dtpAuditTo;
        private Button btnAuditFilter;
        private DataGridView gridAudit;
        private ErrorProvider errorProvider;
    }
}
