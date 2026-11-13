using System.Drawing;
using System.Windows.Forms;

namespace PayrollDesktop.Forms
{
    /// <summary>Shared layout code for the small modal dialogs.</summary>
    internal static class DialogLayout
    {
        public static Label Label(Form form, string name, string text, int y)
        {
            var label = new Label { AutoSize = true, Location = new Point(16, y + 3), Name = name, Text = text };
            form.Controls.Add(label);
            return label;
        }

        public static T Input<T>(Form form, T control, string name, int y, int width, int tabIndex) where T : Control
        {
            control.Location = new Point(160, y);
            control.Name = name;
            control.Size = new Size(width, control is TextBox && ((TextBox)(object)control).Multiline ? 60 : 23);
            control.TabIndex = tabIndex;
            form.Controls.Add(control);
            return control;
        }

        public static void Buttons(Form form, Button ok, Button cancel, int y, int width, string okText)
        {
            ok.Name = "btnOk";
            ok.Text = okText;
            ok.Size = new Size(80, 27);
            ok.Location = new Point(width - 180, y);
            ok.TabIndex = 50;
            cancel.Name = "btnCancel";
            cancel.Text = "Cancel";
            cancel.Size = new Size(80, 27);
            cancel.Location = new Point(width - 94, y);
            cancel.DialogResult = DialogResult.Cancel;
            cancel.TabIndex = 51;
            form.Controls.Add(ok);
            form.Controls.Add(cancel);
            form.AcceptButton = ok;
            form.CancelButton = cancel;
            form.ClientSize = new Size(width, y + 44);
            form.Font = new Font("Segoe UI", 9F);
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.MaximizeBox = false;
            form.MinimizeBox = false;
            form.ShowInTaskbar = false;
            form.StartPosition = FormStartPosition.CenterParent;
        }
    }

    partial class RaiseDialog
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
            this.errorProvider = new ErrorProvider(this.components) { ContainerControl = this, BlinkStyle = ErrorBlinkStyle.NeverBlink };
            this.SuspendLayout();
            this.Name = "RaiseDialog";
            DialogLayout.Label(this, "lblCurrent", "Current pay:", 16);
            this.lblCurrentValue = DialogLayout.Input(this, new Label(), "lblCurrentValue", 19, 200, 0);
            this.lblNewAmount = DialogLayout.Label(this, "lblNewAmount", "New amount:", 48);
            this.txtNewAmount = DialogLayout.Input(this, new TextBox(), "txtNewAmount", 48, 140, 1);
            DialogLayout.Label(this, "lblEffective", "Effective date:", 80);
            this.dtpEffective = DialogLayout.Input(this, new DateTimePicker { Format = DateTimePickerFormat.Short }, "dtpEffective", 80, 140, 2);
            DialogLayout.Label(this, "lblReason", "Reason:", 112);
            this.txtReason = DialogLayout.Input(this, new TextBox(), "txtReason", 112, 220, 3);
            this.btnOk = new Button();
            this.btnCancel = new Button();
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            DialogLayout.Buttons(this, this.btnOk, this.btnCancel, 156, 400, "Save");
            this.ResumeLayout(false);
        }

        private Label lblCurrentValue;
        private Label lblNewAmount;
        private TextBox txtNewAmount;
        private DateTimePicker dtpEffective;
        private TextBox txtReason;
        private Button btnOk;
        private Button btnCancel;
        private ErrorProvider errorProvider;
    }

    partial class DepartmentEditDialog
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
            this.errorProvider = new ErrorProvider(this.components) { ContainerControl = this, BlinkStyle = ErrorBlinkStyle.NeverBlink };
            this.SuspendLayout();
            this.Name = "DepartmentEditDialog";
            DialogLayout.Label(this, "lblName", "&Name:", 16);
            this.txtName = DialogLayout.Input(this, new TextBox(), "txtName", 16, 220, 0);
            DialogLayout.Label(this, "lblCode", "&Code:", 48);
            this.txtCode = DialogLayout.Input(this, new TextBox { CharacterCasing = CharacterCasing.Upper }, "txtCode", 48, 100, 1);
            DialogLayout.Label(this, "lblDescription", "&Description:", 80);
            this.txtDescription = DialogLayout.Input(this, new TextBox { Multiline = true }, "txtDescription", 80, 220, 2);
            this.btnOk = new Button();
            this.btnCancel = new Button();
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            DialogLayout.Buttons(this, this.btnOk, this.btnCancel, 156, 420, "Save");
            this.ResumeLayout(false);
        }

        private TextBox txtName;
        private TextBox txtCode;
        private TextBox txtDescription;
        private Button btnOk;
        private Button btnCancel;
        private ErrorProvider errorProvider;
    }

    partial class RejectReasonDialog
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
            this.errorProvider = new ErrorProvider(this.components) { ContainerControl = this, BlinkStyle = ErrorBlinkStyle.NeverBlink };
            this.SuspendLayout();
            this.Name = "RejectReasonDialog";
            this.Text = "Reject timesheet";
            this.lblPrompt = DialogLayout.Label(this, "lblPrompt", "Reason:", 12);
            this.txtReason = new TextBox { Multiline = true, Name = "txtReason", Location = new Point(16, 40), Size = new Size(380, 70), TabIndex = 0 };
            this.txtReason.AccessibleName = "Rejection reason";
            this.Controls.Add(this.txtReason);
            this.btnOk = new Button();
            this.btnCancel = new Button();
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            DialogLayout.Buttons(this, this.btnOk, this.btnCancel, 124, 420, "Reject");
            this.ResumeLayout(false);
        }

        private Label lblPrompt;
        private TextBox txtReason;
        private Button btnOk;
        private Button btnCancel;
        private ErrorProvider errorProvider;
    }

    partial class NewPayRunDialog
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
            this.errorProvider = new ErrorProvider(this.components) { ContainerControl = this, BlinkStyle = ErrorBlinkStyle.NeverBlink };
            this.SuspendLayout();
            this.Name = "NewPayRunDialog";
            this.Text = "New pay run";
            DialogLayout.Label(this, "lblName", "Name (optional):", 16);
            this.txtName = DialogLayout.Input(this, new TextBox(), "txtName", 16, 220, 0);
            DialogLayout.Label(this, "lblStart", "Period start:", 48);
            this.dtpStart = DialogLayout.Input(this, new DateTimePicker { Format = DateTimePickerFormat.Short }, "dtpStart", 48, 140, 1);
            DialogLayout.Label(this, "lblEnd", "Period end:", 80);
            this.dtpEnd = DialogLayout.Input(this, new DateTimePicker { Format = DateTimePickerFormat.Short }, "dtpEnd", 80, 140, 2);
            DialogLayout.Label(this, "lblPayDate", "Pay date:", 112);
            this.dtpPayDate = DialogLayout.Input(this, new DateTimePicker { Format = DateTimePickerFormat.Short }, "dtpPayDate", 112, 140, 3);
            this.btnOk = new Button();
            this.btnCancel = new Button();
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            DialogLayout.Buttons(this, this.btnOk, this.btnCancel, 156, 420, "Create");
            this.ResumeLayout(false);
        }

        private TextBox txtName;
        private DateTimePicker dtpStart;
        private DateTimePicker dtpEnd;
        private DateTimePicker dtpPayDate;
        private Button btnOk;
        private Button btnCancel;
        private ErrorProvider errorProvider;
    }
}
