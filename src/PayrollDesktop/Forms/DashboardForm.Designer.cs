namespace PayrollDesktop.Forms
{
    partial class DashboardForm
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

        private void InitializeComponent()
        {
            this.pnlKpi = new System.Windows.Forms.TableLayoutPanel();
            this.grpHeadcount = new System.Windows.Forms.GroupBox();
            this.lblHeadcountValue = new System.Windows.Forms.Label();
            this.grpLastPayroll = new System.Windows.Forms.GroupBox();
            this.lblLastPayrollValue = new System.Windows.Forms.Label();
            this.lblLastPayrollCaption = new System.Windows.Forms.Label();
            this.grpPending = new System.Windows.Forms.GroupBox();
            this.lblPendingValue = new System.Windows.Forms.Label();
            this.lblPendingCaption = new System.Windows.Forms.Label();
            this.grpNextPay = new System.Windows.Forms.GroupBox();
            this.lblNextPayValue = new System.Windows.Forms.Label();
            this.lblNextPayCaption = new System.Windows.Forms.Label();
            this.grpChart = new System.Windows.Forms.GroupBox();
            this.pnlChart = new System.Windows.Forms.Panel();
            this.grpActivity = new System.Windows.Forms.GroupBox();
            this.gridActivity = new System.Windows.Forms.DataGridView();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.pnlKpi.SuspendLayout();
            this.grpHeadcount.SuspendLayout();
            this.grpLastPayroll.SuspendLayout();
            this.grpPending.SuspendLayout();
            this.grpNextPay.SuspendLayout();
            this.grpChart.SuspendLayout();
            this.grpActivity.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridActivity)).BeginInit();
            this.SuspendLayout();
            var valueFont = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            //
            // pnlKpi
            //
            this.pnlKpi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlKpi.ColumnCount = 4;
            this.pnlKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlKpi.Controls.Add(this.grpHeadcount, 0, 0);
            this.pnlKpi.Controls.Add(this.grpLastPayroll, 1, 0);
            this.pnlKpi.Controls.Add(this.grpPending, 2, 0);
            this.pnlKpi.Controls.Add(this.grpNextPay, 3, 0);
            this.pnlKpi.Location = new System.Drawing.Point(12, 12);
            this.pnlKpi.Name = "pnlKpi";
            this.pnlKpi.RowCount = 1;
            this.pnlKpi.Size = new System.Drawing.Size(960, 100);
            //
            // grpHeadcount
            //
            this.grpHeadcount.Controls.Add(this.lblHeadcountValue);
            this.grpHeadcount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpHeadcount.Name = "grpHeadcount";
            this.grpHeadcount.Text = "Headcount (active employees)";
            this.lblHeadcountValue.Font = valueFont;
            this.lblHeadcountValue.Location = new System.Drawing.Point(10, 30);
            this.lblHeadcountValue.Name = "lblHeadcountValue";
            this.lblHeadcountValue.Size = new System.Drawing.Size(200, 40);
            //
            // grpLastPayroll
            //
            this.grpLastPayroll.Controls.Add(this.lblLastPayrollValue);
            this.grpLastPayroll.Controls.Add(this.lblLastPayrollCaption);
            this.grpLastPayroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpLastPayroll.Name = "grpLastPayroll";
            this.grpLastPayroll.Text = "Last payroll";
            this.lblLastPayrollValue.Font = valueFont;
            this.lblLastPayrollValue.Location = new System.Drawing.Point(10, 30);
            this.lblLastPayrollValue.Name = "lblLastPayrollValue";
            this.lblLastPayrollValue.Size = new System.Drawing.Size(220, 40);
            this.lblLastPayrollCaption.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblLastPayrollCaption.Location = new System.Drawing.Point(10, 72);
            this.lblLastPayrollCaption.Name = "lblLastPayrollCaption";
            this.lblLastPayrollCaption.Size = new System.Drawing.Size(220, 18);
            //
            // grpPending
            //
            this.grpPending.Controls.Add(this.lblPendingValue);
            this.grpPending.Controls.Add(this.lblPendingCaption);
            this.grpPending.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpPending.Name = "grpPending";
            this.grpPending.Text = "Pending timesheets";
            this.lblPendingValue.Font = valueFont;
            this.lblPendingValue.Location = new System.Drawing.Point(10, 30);
            this.lblPendingValue.Name = "lblPendingValue";
            this.lblPendingValue.Size = new System.Drawing.Size(200, 40);
            this.lblPendingCaption.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblPendingCaption.Location = new System.Drawing.Point(10, 72);
            this.lblPendingCaption.Name = "lblPendingCaption";
            this.lblPendingCaption.Size = new System.Drawing.Size(220, 18);
            this.lblPendingCaption.Text = "Submitted, awaiting approval";
            //
            // grpNextPay
            //
            this.grpNextPay.Controls.Add(this.lblNextPayValue);
            this.grpNextPay.Controls.Add(this.lblNextPayCaption);
            this.grpNextPay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpNextPay.Name = "grpNextPay";
            this.grpNextPay.Text = "Next pay date";
            this.lblNextPayValue.Font = valueFont;
            this.lblNextPayValue.Location = new System.Drawing.Point(10, 30);
            this.lblNextPayValue.Name = "lblNextPayValue";
            this.lblNextPayValue.Size = new System.Drawing.Size(220, 40);
            this.lblNextPayCaption.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblNextPayCaption.Location = new System.Drawing.Point(10, 72);
            this.lblNextPayCaption.Name = "lblNextPayCaption";
            this.lblNextPayCaption.Size = new System.Drawing.Size(220, 18);
            //
            // grpChart
            //
            this.grpChart.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.grpChart.Controls.Add(this.pnlChart);
            this.grpChart.Location = new System.Drawing.Point(12, 124);
            this.grpChart.Name = "grpChart";
            this.grpChart.Size = new System.Drawing.Size(520, 300);
            this.grpChart.Text = "Payroll cost by department (last paid run)";
            this.pnlChart.BackColor = System.Drawing.Color.White;
            this.pnlChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChart.Name = "pnlChart";
            this.pnlChart.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlChart_Paint);
            this.pnlChart.Resize += new System.EventHandler(this.pnlChart_Resize);
            //
            // grpActivity
            //
            this.grpActivity.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpActivity.Controls.Add(this.gridActivity);
            this.grpActivity.Location = new System.Drawing.Point(544, 124);
            this.grpActivity.Name = "grpActivity";
            this.grpActivity.Size = new System.Drawing.Size(428, 300);
            this.grpActivity.Text = "Recent activity";
            this.gridActivity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridActivity.Name = "gridActivity";
            //
            // btnRefresh
            //
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRefresh.Location = new System.Drawing.Point(12, 434);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(90, 27);
            this.btnRefresh.Text = "&Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // DashboardForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 471);
            this.Controls.Add(this.pnlKpi);
            this.Controls.Add(this.grpChart);
            this.Controls.Add(this.grpActivity);
            this.Controls.Add(this.btnRefresh);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "DashboardForm";
            this.Text = "Dashboard";
            this.Load += new System.EventHandler(this.DashboardForm_Load);
            this.pnlKpi.ResumeLayout(false);
            this.grpHeadcount.ResumeLayout(false);
            this.grpLastPayroll.ResumeLayout(false);
            this.grpPending.ResumeLayout(false);
            this.grpNextPay.ResumeLayout(false);
            this.grpChart.ResumeLayout(false);
            this.grpActivity.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridActivity)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel pnlKpi;
        private System.Windows.Forms.GroupBox grpHeadcount;
        private System.Windows.Forms.Label lblHeadcountValue;
        private System.Windows.Forms.GroupBox grpLastPayroll;
        private System.Windows.Forms.Label lblLastPayrollValue;
        private System.Windows.Forms.Label lblLastPayrollCaption;
        private System.Windows.Forms.GroupBox grpPending;
        private System.Windows.Forms.Label lblPendingValue;
        private System.Windows.Forms.Label lblPendingCaption;
        private System.Windows.Forms.GroupBox grpNextPay;
        private System.Windows.Forms.Label lblNextPayValue;
        private System.Windows.Forms.Label lblNextPayCaption;
        private System.Windows.Forms.GroupBox grpChart;
        private System.Windows.Forms.Panel pnlChart;
        private System.Windows.Forms.GroupBox grpActivity;
        private System.Windows.Forms.DataGridView gridActivity;
        private System.Windows.Forms.Button btnRefresh;
    }
}
