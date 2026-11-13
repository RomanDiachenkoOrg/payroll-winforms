using System.Drawing;
using System.Windows.Forms;

namespace PayrollDesktop.Forms
{
    partial class PayRunListForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.gridPayRuns = new DataGridView();
            this.pnlButtons = new FlowLayoutPanel();
            this.btnNew = new Button();
            this.btnOpen = new Button();
            this.btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridPayRuns)).BeginInit();
            this.SuspendLayout();

            this.gridPayRuns.Dock = DockStyle.Fill;
            this.gridPayRuns.Name = "gridPayRuns";
            this.gridPayRuns.AccessibleName = "Pay runs";
            this.gridPayRuns.CellDoubleClick += new DataGridViewCellEventHandler(this.gridPayRuns_CellDoubleClick);

            this.pnlButtons.Dock = DockStyle.Bottom;
            this.pnlButtons.Height = 40;
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Padding = new Padding(6);
            this.pnlButtons.Controls.AddRange(new Control[] { this.btnNew, this.btnOpen, this.btnRefresh });
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new Size(110, 27);
            this.btnNew.Text = "&New pay run...";
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new Size(90, 27);
            this.btnOpen.Text = "&Open";
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new Size(90, 27);
            this.btnRefresh.Text = "&Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(820, 420);
            this.Controls.Add(this.gridPayRuns);
            this.Controls.Add(this.pnlButtons);
            this.Font = new Font("Segoe UI", 9F);
            this.Name = "PayRunListForm";
            this.Text = "Pay runs";
            this.Load += new System.EventHandler(this.PayRunListForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridPayRuns)).EndInit();
            this.ResumeLayout(false);
        }

        private DataGridView gridPayRuns;
        private FlowLayoutPanel pnlButtons;
        private Button btnNew;
        private Button btnOpen;
        private Button btnRefresh;
    }

    partial class PayRunDetailForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private Label HeaderField(string caption, string name, int x, int y)
        {
            var label = new Label { AutoSize = true, Location = new Point(x, y), Name = name.Replace("Value", "Caption"), Text = caption };
            var value = new Label { AutoSize = true, Location = new Point(x + 80, y), Name = name, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            value.AccessibleName = caption.TrimEnd(':');
            this.pnlHeader.Controls.Add(label);
            this.pnlHeader.Controls.Add(value);
            return value;
        }

        private Button ActionButton(string name, string text, System.EventHandler click)
        {
            var b = new Button { Name = name, Text = text, Size = new Size(100, 27) };
            b.Click += click;
            this.pnlButtons.Controls.Add(b);
            return b;
        }

        private DataGridViewTextBoxColumn Col(string property, string header, bool money = false)
        {
            var c = new DataGridViewTextBoxColumn { DataPropertyName = property, HeaderText = header, Name = "col" + property };
            if (money)
            {
                c.DefaultCellStyle.Format = "N2";
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            return c;
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new Panel();
            this.lblTitle = new Label();
            this.gridLines = new DataGridView();
            this.pnlButtons = new FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.gridLines)).BeginInit();
            this.SuspendLayout();

            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Height = 104;
            this.pnlHeader.Name = "pnlHeader";
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitle.Location = new Point(10, 8);
            this.lblTitle.Name = "lblTitle";
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.lblPeriodValue = HeaderField("Period:", "lblPeriodValue", 12, 46);
            this.lblPayDateValue = HeaderField("Pay date:", "lblPayDateValue", 300, 46);
            this.lblStatusValue = HeaderField("Status:", "lblStatusValue", 520, 46);
            this.lblTotalsValue = HeaderField("Totals:", "lblTotalsValue", 12, 74);

            this.gridLines.Columns.AddRange(new DataGridViewColumn[] {
                Col("EmployeeNumber", "No."), Col("EmployeeName", "Employee"), Col("DepartmentName", "Department"),
                Col("PayType", "Type"), Col("RegularHours", "Hours", true), Col("OvertimeHours", "OT hours", true),
                Col("Gross", "Gross", true), Col("IncomeTax", "Tax", true), Col("SocialContribution", "Social", true),
                Col("Pension", "Pension", true), Col("OtherDeductions", "Other", true), Col("Net", "Net", true)});
            this.gridLines.Dock = DockStyle.Fill;
            this.gridLines.Name = "gridLines";
            this.gridLines.AccessibleName = "Pay run lines";
            this.gridLines.CellDoubleClick += new DataGridViewCellEventHandler(this.gridLines_CellDoubleClick);

            this.pnlButtons.Dock = DockStyle.Bottom;
            this.pnlButtons.Height = 40;
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Padding = new Padding(6);
            this.btnCalculate = ActionButton("btnCalculate", "&Calculate", this.btnCalculate_Click);
            this.btnApprove = ActionButton("btnApprove", "&Approve", this.btnApprove_Click);
            this.btnMarkPaid = ActionButton("btnMarkPaid", "Mark as &paid", this.btnMarkPaid_Click);
            this.btnExport = ActionButton("btnExport", "E&xport CSV", this.btnExport_Click);
            this.btnOpenPayslip = ActionButton("btnOpenPayslip", "&Open payslip", this.btnOpenPayslip_Click);
            this.btnDelete = ActionButton("btnDelete", "&Delete", this.btnDelete_Click);

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1000, 520);
            this.Controls.Add(this.gridLines);
            this.Controls.Add(this.pnlButtons);
            this.Controls.Add(this.pnlHeader);
            this.Font = new Font("Segoe UI", 9F);
            this.Name = "PayRunDetailForm";
            this.Text = "Pay run";
            this.Load += new System.EventHandler(this.PayRunDetailForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridLines)).EndInit();
            this.ResumeLayout(false);
        }

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblPeriodValue;
        private Label lblPayDateValue;
        private Label lblStatusValue;
        private Label lblTotalsValue;
        private DataGridView gridLines;
        private FlowLayoutPanel pnlButtons;
        private Button btnCalculate;
        private Button btnApprove;
        private Button btnMarkPaid;
        private Button btnExport;
        private Button btnOpenPayslip;
        private Button btnDelete;
    }
}
