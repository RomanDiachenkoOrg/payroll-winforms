using System;
using System.Threading;
using System.Windows.Forms;
using PayrollDesktop.Data;
using PayrollDesktop.Forms;
using PayrollDesktop.Services;

namespace PayrollDesktop
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.ThreadException += OnThreadException;
            Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-US");

            try
            {
                Database.EnsureCreated();
            }
            catch (Exception ex)
            {
                MessageBox.Show("The payroll database could not be opened:\r\n\r\n" + ex.Message + "\r\n\r\n" + Database.FilePath,
                    "Acme Payroll", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Sign out returns to the login screen; closing the login dialog exits.
            while (true)
            {
                using (var login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK) return;
                }

                var main = new MainForm();
                Application.Run(main);
                if (!main.SignedOut) return;
            }
        }

        private static void OnThreadException(object sender, ThreadExceptionEventArgs e)
        {
            MessageBox.Show("An unexpected error occurred:\r\n\r\n" + e.Exception.Message, "Acme Payroll",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
