using System.Drawing;
using System.Windows.Forms;

namespace PayrollDesktop.Forms
{
    partial class PayslipForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private Label Field(string caption, string name, int y)
        {
            this.Controls.Add(new Label { AutoSize = true, Location = new Point(16, y), Name = name.Replace("Value", "Caption"), Text = caption });
            var value = new Label { AutoSize = true, Location = new Point(110, y), Name = name, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            value.AccessibleName = caption.TrimEnd(':');
            this.Controls.Add(value);
            return value;
        }

        private void InitializeComponent()
        {
            this.lvBreakdown = new ListView();
            this.btnPrint = new Button();
            this.btnPrintPreview = new Button();
            this.btnExport = new Button();
            this.SuspendLayout();

            this.lblEmployeeValue = Field("Employee:", "lblEmployeeValue", 16);
            this.lblDepartmentValue = Field("Position:", "lblDepartmentValue", 40);
            this.lblPeriodValue = Field("Period:", "lblPeriodValue", 64);

            this.lvBreakdown.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.lvBreakdown.Columns.Add("Description", 260);
            this.lvBreakdown.Columns.Add("Hours", 80, HorizontalAlignment.Right);
            this.lvBreakdown.Columns.Add("Amount", 140, HorizontalAlignment.Right);
            this.lvBreakdown.FullRowSelect = true;
            this.lvBreakdown.GridLines = true;
            this.lvBreakdown.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            this.lvBreakdown.Location = new Point(16, 96);
            this.lvBreakdown.Name = "lvBreakdown";
            this.lvBreakdown.AccessibleName = "Payslip breakdown";
            this.lvBreakdown.Size = new Size(500, 270);
            this.lvBreakdown.View = View.Details;

            this.btnPrintPreview.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnPrintPreview.Location = new Point(16, 380);
            this.btnPrintPreview.Name = "btnPrintPreview";
            this.btnPrintPreview.Size = new Size(100, 27);
            this.btnPrintPreview.Text = "Print pre&view";
            this.btnPrintPreview.Click += new System.EventHandler(this.btnPrintPreview_Click);
            this.btnPrint.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnPrint.Location = new Point(122, 380);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new Size(90, 27);
            this.btnPrint.Text = "&Print...";
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            this.btnExport.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnExport.Location = new Point(218, 380);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new Size(100, 27);
            this.btnExport.Text = "E&xport CSV";
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(540, 420);
            this.Controls.Add(this.lvBreakdown);
            this.Controls.Add(this.btnPrintPreview);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnExport);
            this.Font = new Font("Segoe UI", 9F);
            this.Name = "PayslipForm";
            this.Text = "Payslip";
            this.Load += new System.EventHandler(this.PayslipForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblEmployeeValue;
        private Label lblDepartmentValue;
        private Label lblPeriodValue;
        private ListView lvBreakdown;
        private Button btnPrint;
        private Button btnPrintPreview;
        private Button btnExport;
    }

    partial class ReportForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlFilter = new Panel();
            this.lblFrom = new Label();
            this.dtpFrom = new DateTimePicker();
            this.lblTo = new Label();
            this.dtpTo = new DateTimePicker();
            this.btnRun = new Button();
            this.btnExport = new Button();
            this.lblInfo = new Label();
            this.gridReport = new DataGridView();
            this.errorProvider = new ErrorProvider(this.components) { ContainerControl = this, BlinkStyle = ErrorBlinkStyle.NeverBlink };
            ((System.ComponentModel.ISupportInitialize)(this.gridReport)).BeginInit();
            this.SuspendLayout();

            this.pnlFilter.Dock = DockStyle.Top;
            this.pnlFilter.Height = 66;
            this.pnlFilter.Name = "pnlFilter";
            this.lblFrom.AutoSize = true;
            this.lblFrom.Location = new Point(10, 14);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Text = "&From:";
            this.dtpFrom.Format = DateTimePickerFormat.Short;
            this.dtpFrom.Location = new Point(56, 11);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new Size(120, 23);
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new Point(196, 14);
            this.lblTo.Name = "lblTo";
            this.lblTo.Text = "&To:";
            this.dtpTo.Format = DateTimePickerFormat.Short;
            this.dtpTo.Location = new Point(226, 11);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new Size(120, 23);
            this.btnRun.Location = new Point(370, 10);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new Size(100, 25);
            this.btnRun.Text = "&Run report";
            this.btnRun.Click += new System.EventHandler(this.btnRun_Click);
            this.btnExport.Location = new Point(476, 10);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new Size(100, 25);
            this.btnExport.Text = "E&xport CSV";
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            this.lblInfo.AutoSize = true;
            this.lblInfo.ForeColor = SystemColors.GrayText;
            this.lblInfo.Location = new Point(10, 42);
            this.lblInfo.Name = "lblInfo";
            this.pnlFilter.Controls.AddRange(new Control[] { this.lblFrom, this.dtpFrom, this.lblTo, this.dtpTo, this.btnRun, this.btnExport, this.lblInfo });

            this.gridReport.Dock = DockStyle.Fill;
            this.gridReport.Name = "gridReport";
            this.gridReport.AccessibleName = "Payroll cost by department";

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(900, 420);
            this.Controls.Add(this.gridReport);
            this.Controls.Add(this.pnlFilter);
            this.Font = new Font("Segoe UI", 9F);
            this.Name = "ReportForm";
            this.Text = "Payroll cost by department";
            this.Load += new System.EventHandler(this.ReportForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridReport)).EndInit();
            this.ResumeLayout(false);
        }

        private Panel pnlFilter;
        private Label lblFrom;
        private DateTimePicker dtpFrom;
        private Label lblTo;
        private DateTimePicker dtpTo;
        private Button btnRun;
        private Button btnExport;
        private Label lblInfo;
        private DataGridView gridReport;
        private ErrorProvider errorProvider;
    }
}
