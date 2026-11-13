namespace PayrollDesktop.Forms
{
    partial class MainForm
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
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSignOut = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuView = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDashboard = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEmployees = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMyProfile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTimesheets = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPayRuns = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMyPayslips = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDepartments = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReports = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAdmin = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSettings = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuUsers = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAuditLog = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuWindow = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCascade = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCloseAll = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip = new System.Windows.Forms.ToolStrip();
            this.tsbDashboard = new System.Windows.Forms.ToolStripButton();
            this.tsbEmployees = new System.Windows.Forms.ToolStripButton();
            this.tsbTimesheets = new System.Windows.Forms.ToolStripButton();
            this.tsbPayRuns = new System.Windows.Forms.ToolStripButton();
            this.tsbReports = new System.Windows.Forms.ToolStripButton();
            this.tsbMyPayslips = new System.Windows.Forms.ToolStripButton();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatusUser = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatusMessage = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatusDb = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip.SuspendLayout();
            this.toolStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            //
            // menuStrip
            //
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFile, this.mnuView, this.mnuAdmin, this.mnuWindow, this.mnuHelp});
            this.menuStrip.MdiWindowListItem = this.mnuWindow;
            this.menuStrip.Name = "menuStrip";
            //
            // mnuFile
            //
            this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuSignOut, this.mnuFileSeparator, this.mnuExit});
            this.mnuFile.Name = "mnuFile";
            this.mnuFile.Text = "&File";
            this.mnuSignOut.Name = "mnuSignOut";
            this.mnuSignOut.Text = "&Sign out";
            this.mnuSignOut.Click += new System.EventHandler(this.mnuSignOut_Click);
            this.mnuFileSeparator.Name = "mnuFileSeparator";
            this.mnuExit.Name = "mnuExit";
            this.mnuExit.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
            this.mnuExit.Text = "E&xit";
            this.mnuExit.Click += new System.EventHandler(this.mnuExit_Click);
            //
            // mnuView
            //
            this.mnuView.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDashboard, this.mnuEmployees, this.mnuMyProfile, this.mnuTimesheets, this.mnuPayRuns,
            this.mnuMyPayslips, this.mnuDepartments, this.mnuReports});
            this.mnuView.Name = "mnuView";
            this.mnuView.Text = "&View";
            this.mnuDashboard.Name = "mnuDashboard";
            this.mnuDashboard.ShortcutKeys = System.Windows.Forms.Keys.F2;
            this.mnuDashboard.Text = "&Dashboard";
            this.mnuDashboard.Click += new System.EventHandler(this.mnuDashboard_Click);
            this.mnuEmployees.Name = "mnuEmployees";
            this.mnuEmployees.ShortcutKeys = System.Windows.Forms.Keys.F3;
            this.mnuEmployees.Text = "&Employees";
            this.mnuEmployees.Click += new System.EventHandler(this.mnuEmployees_Click);
            this.mnuMyProfile.Name = "mnuMyProfile";
            this.mnuMyProfile.Text = "My &profile";
            this.mnuMyProfile.Click += new System.EventHandler(this.mnuMyProfile_Click);
            this.mnuTimesheets.Name = "mnuTimesheets";
            this.mnuTimesheets.ShortcutKeys = System.Windows.Forms.Keys.F4;
            this.mnuTimesheets.Text = "&Timesheets";
            this.mnuTimesheets.Click += new System.EventHandler(this.mnuTimesheets_Click);
            this.mnuPayRuns.Name = "mnuPayRuns";
            this.mnuPayRuns.ShortcutKeys = System.Windows.Forms.Keys.F5;
            this.mnuPayRuns.Text = "Pay &runs";
            this.mnuPayRuns.Click += new System.EventHandler(this.mnuPayRuns_Click);
            this.mnuMyPayslips.Name = "mnuMyPayslips";
            this.mnuMyPayslips.Text = "My pay&slips";
            this.mnuMyPayslips.Click += new System.EventHandler(this.mnuMyPayslips_Click);
            this.mnuDepartments.Name = "mnuDepartments";
            this.mnuDepartments.Text = "De&partments";
            this.mnuDepartments.Click += new System.EventHandler(this.mnuDepartments_Click);
            this.mnuReports.Name = "mnuReports";
            this.mnuReports.Text = "Rep&orts";
            this.mnuReports.Click += new System.EventHandler(this.mnuReports_Click);
            //
            // mnuAdmin
            //
            this.mnuAdmin.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuSettings, this.mnuUsers, this.mnuAuditLog});
            this.mnuAdmin.Name = "mnuAdmin";
            this.mnuAdmin.Text = "&Admin";
            this.mnuSettings.Name = "mnuSettings";
            this.mnuSettings.Text = "&Tax && rates...";
            this.mnuSettings.Click += new System.EventHandler(this.mnuSettings_Click);
            this.mnuUsers.Name = "mnuUsers";
            this.mnuUsers.Text = "&Users";
            this.mnuUsers.Click += new System.EventHandler(this.mnuUsers_Click);
            this.mnuAuditLog.Name = "mnuAuditLog";
            this.mnuAuditLog.Text = "&Audit log";
            this.mnuAuditLog.Click += new System.EventHandler(this.mnuAuditLog_Click);
            //
            // mnuWindow
            //
            this.mnuWindow.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuCascade, this.mnuTile, this.mnuCloseAll});
            this.mnuWindow.Name = "mnuWindow";
            this.mnuWindow.Text = "&Window";
            this.mnuCascade.Name = "mnuCascade";
            this.mnuCascade.Text = "&Cascade";
            this.mnuCascade.Click += new System.EventHandler(this.mnuCascade_Click);
            this.mnuTile.Name = "mnuTile";
            this.mnuTile.Text = "&Tile";
            this.mnuTile.Click += new System.EventHandler(this.mnuTile_Click);
            this.mnuCloseAll.Name = "mnuCloseAll";
            this.mnuCloseAll.Text = "Close &all";
            this.mnuCloseAll.Click += new System.EventHandler(this.mnuCloseAll_Click);
            //
            // mnuHelp
            //
            this.mnuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuAbout });
            this.mnuHelp.Name = "mnuHelp";
            this.mnuHelp.Text = "&Help";
            this.mnuAbout.Name = "mnuAbout";
            this.mnuAbout.Text = "&About Acme Payroll";
            this.mnuAbout.Click += new System.EventHandler(this.mnuAbout_Click);
            //
            // toolStrip
            //
            this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbDashboard, this.tsbEmployees, this.tsbTimesheets, this.tsbPayRuns, this.tsbReports, this.tsbMyPayslips});
            this.toolStrip.Name = "toolStrip";
            this.tsbDashboard.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbDashboard.Name = "tsbDashboard";
            this.tsbDashboard.Text = "Dashboard";
            this.tsbDashboard.Click += new System.EventHandler(this.mnuDashboard_Click);
            this.tsbEmployees.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbEmployees.Name = "tsbEmployees";
            this.tsbEmployees.Text = "Employees";
            this.tsbEmployees.Click += new System.EventHandler(this.mnuEmployees_Click);
            this.tsbTimesheets.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbTimesheets.Name = "tsbTimesheets";
            this.tsbTimesheets.Text = "Timesheets";
            this.tsbTimesheets.Click += new System.EventHandler(this.mnuTimesheets_Click);
            this.tsbPayRuns.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbPayRuns.Name = "tsbPayRuns";
            this.tsbPayRuns.Text = "Pay runs";
            this.tsbPayRuns.Click += new System.EventHandler(this.mnuPayRuns_Click);
            this.tsbReports.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbReports.Name = "tsbReports";
            this.tsbReports.Text = "Reports";
            this.tsbReports.Click += new System.EventHandler(this.mnuReports_Click);
            this.tsbMyPayslips.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbMyPayslips.Name = "tsbMyPayslips";
            this.tsbMyPayslips.Text = "My payslips";
            this.tsbMyPayslips.Click += new System.EventHandler(this.mnuMyPayslips_Click);
            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatusUser, this.lblStatusMessage, this.lblStatusDb});
            this.statusStrip.Name = "statusStrip";
            this.lblStatusUser.Name = "lblStatusUser";
            this.lblStatusUser.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.lblStatusMessage.Name = "lblStatusMessage";
            this.lblStatusMessage.Spring = true;
            this.lblStatusMessage.Text = "Ready";
            this.lblStatusMessage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatusDb.Name = "lblStatusDb";
            this.lblStatusDb.ForeColor = System.Drawing.SystemColors.GrayText;
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 760);
            this.Controls.Add(this.toolStrip);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Acme Payroll";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainForm_FormClosed);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem mnuFile;
        private System.Windows.Forms.ToolStripMenuItem mnuSignOut;
        private System.Windows.Forms.ToolStripSeparator mnuFileSeparator;
        private System.Windows.Forms.ToolStripMenuItem mnuExit;
        private System.Windows.Forms.ToolStripMenuItem mnuView;
        private System.Windows.Forms.ToolStripMenuItem mnuDashboard;
        private System.Windows.Forms.ToolStripMenuItem mnuEmployees;
        private System.Windows.Forms.ToolStripMenuItem mnuMyProfile;
        private System.Windows.Forms.ToolStripMenuItem mnuTimesheets;
        private System.Windows.Forms.ToolStripMenuItem mnuPayRuns;
        private System.Windows.Forms.ToolStripMenuItem mnuMyPayslips;
        private System.Windows.Forms.ToolStripMenuItem mnuDepartments;
        private System.Windows.Forms.ToolStripMenuItem mnuReports;
        private System.Windows.Forms.ToolStripMenuItem mnuAdmin;
        private System.Windows.Forms.ToolStripMenuItem mnuSettings;
        private System.Windows.Forms.ToolStripMenuItem mnuUsers;
        private System.Windows.Forms.ToolStripMenuItem mnuAuditLog;
        private System.Windows.Forms.ToolStripMenuItem mnuWindow;
        private System.Windows.Forms.ToolStripMenuItem mnuCascade;
        private System.Windows.Forms.ToolStripMenuItem mnuTile;
        private System.Windows.Forms.ToolStripMenuItem mnuCloseAll;
        private System.Windows.Forms.ToolStripMenuItem mnuHelp;
        private System.Windows.Forms.ToolStripMenuItem mnuAbout;
        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.ToolStripButton tsbDashboard;
        private System.Windows.Forms.ToolStripButton tsbEmployees;
        private System.Windows.Forms.ToolStripButton tsbTimesheets;
        private System.Windows.Forms.ToolStripButton tsbPayRuns;
        private System.Windows.Forms.ToolStripButton tsbReports;
        private System.Windows.Forms.ToolStripButton tsbMyPayslips;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusUser;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusMessage;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusDb;
    }
}
