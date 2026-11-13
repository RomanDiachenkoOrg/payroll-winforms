using System;
using System.Windows.Forms;
using PayrollDesktop.Services;

namespace PayrollDesktop.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _auth = new AuthService();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            lblError.Visible = false;

            var valid = true;
            var emailError = ValidationRules.Email(txtEmail.Text);
            if (emailError != null)
            {
                errorProvider.SetError(txtEmail, emailError);
                valid = false;
            }
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                errorProvider.SetError(txtPassword, "Password is required.");
                valid = false;
            }
            if (!valid) return;

            Cursor = Cursors.WaitCursor;
            try
            {
                var error = _auth.SignIn(txtEmail.Text, txtPassword.Text);
                if (error != null)
                {
                    lblError.Text = error;
                    lblError.Visible = true;
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
