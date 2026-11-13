namespace PayrollDesktop.Forms
{
    partial class TimesheetListForm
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

        private System.Windows.Forms.Button MakeButton(string name, string text, System.EventHandler click)
        {
            var b = new System.Windows.Forms.Button();
            b.Name = name;
            b.Size = new System.Drawing.Size(95, 27);
            b.Text = text;
            b.Click += click;
            this.pnlButtons.Controls.Add(b);
            return b;
        }

        private void InitializeComponent()
        {
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.lblCount = new System.Windows.Forms.Label();
            this.gridTimesheets = new System.Windows.Forms.DataGridView();
            this.pnlButtons = new System.Windows.Forms.FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.gridTimesheets)).BeginInit();
            this.SuspendLayout();
            //
            // pnlFilter
            //
            this.pnlFilter.Controls.Add(this.lblStatus);
            this.pnlFilter.Controls.Add(this.cboStatus);
            this.pnlFilter.Controls.Add(this.lblCount);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Height = 44;
            this.pnlFilter.Name = "pnlFilter";
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(10, 14);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "&Status:";
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Location = new System.Drawing.Point(60, 11);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(140, 23);
            this.cboStatus.SelectedIndexChanged += new System.EventHandler(this.cboStatus_SelectedIndexChanged);
            this.lblCount.AutoSize = true;
            this.lblCount.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblCount.Location = new System.Drawing.Point(220, 14);
            this.lblCount.Name = "lblCount";
            //
            // gridTimesheets
            //
            this.gridTimesheets.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridTimesheets.Name = "gridTimesheets";
            this.gridTimesheets.AccessibleName = "Timesheets";
            this.gridTimesheets.SelectionChanged += new System.EventHandler(this.gridTimesheets_SelectionChanged);
            this.gridTimesheets.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridTimesheets_CellDoubleClick);
            //
            // pnlButtons
            //
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButtons.Height = 40;
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Padding = new System.Windows.Forms.Padding(6);
            this.btnNew = MakeButton("btnNew", "&New...", new System.EventHandler(this.btnNew_Click));
            this.btnOpen = MakeButton("btnOpen", "&Open...", new System.EventHandler(this.btnOpen_Click));
            this.btnSubmit = MakeButton("btnSubmit", "S&ubmit", new System.EventHandler(this.btnSubmit_Click));
            this.btnApprove = MakeButton("btnApprove", "&Approve", new System.EventHandler(this.btnApprove_Click));
            this.btnReject = MakeButton("btnReject", "&Reject...", new System.EventHandler(this.btnReject_Click));
            //
            // TimesheetListForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(860, 480);
            this.Controls.Add(this.gridTimesheets);
            this.Controls.Add(this.pnlButtons);
            this.Controls.Add(this.pnlFilter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "TimesheetListForm";
            this.Text = "Timesheets";
            this.Load += new System.EventHandler(this.TimesheetListForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridTimesheets)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.DataGridView gridTimesheets;
        private System.Windows.Forms.FlowLayoutPanel pnlButtons;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btnApprove;
        private System.Windows.Forms.Button btnReject;
    }
}
