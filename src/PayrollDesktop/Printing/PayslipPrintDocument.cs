using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using PayrollDesktop.Models;

namespace PayrollDesktop.Printing
{
    /// <summary>Report-style printable payslip (header band, earnings, deductions, net pay box).</summary>
    public class PayslipPrintDocument : PrintDocument
    {
        private static readonly CultureInfo Usd = CultureInfo.GetCultureInfo("en-US");
        private readonly Payslip _payslip;

        public PayslipPrintDocument(Payslip payslip)
        {
            _payslip = payslip;
            DocumentName = string.Format("Payslip {0} {1:yyyy-MM}", payslip.EmployeeNumber, payslip.PeriodStart);
        }

        protected override void OnPrintPage(PrintPageEventArgs e)
        {
            base.OnPrintPage(e);
            var g = e.Graphics;
            var left = e.MarginBounds.Left;
            var right = e.MarginBounds.Right;
            var width = e.MarginBounds.Width;
            float y = e.MarginBounds.Top;

            using (var title = new Font("Segoe UI", 18, FontStyle.Bold))
            using (var heading = new Font("Segoe UI", 11, FontStyle.Bold))
            using (var normal = new Font("Segoe UI", 10))
            using (var small = new Font("Segoe UI", 8))
            using (var band = new SolidBrush(Color.FromArgb(32, 64, 112)))
            using (var shade = new SolidBrush(Color.FromArgb(235, 240, 248)))
            using (var pen = new Pen(Color.FromArgb(180, 190, 205)))
            {
                g.FillRectangle(band, left, y, width, 48);
                g.DrawString("ACME CORP", title, Brushes.White, left + 10, y + 8);
                var label = "PAYSLIP";
                var size = g.MeasureString(label, title);
                g.DrawString(label, title, Brushes.White, right - size.Width - 10, y + 8);
                y += 64;

                g.DrawString(_payslip.EmployeeName + "  (" + _payslip.EmployeeNumber + ")", heading, Brushes.Black, left, y);
                g.DrawString("Period: " + _payslip.PeriodStart.ToString("yyyy-MM-dd") + " - " + _payslip.PeriodEnd.ToString("yyyy-MM-dd"),
                    normal, Brushes.Black, left + width / 2, y);
                y += 20;
                g.DrawString(_payslip.JobTitle + ", " + _payslip.DepartmentName, normal, Brushes.Black, left, y);
                g.DrawString("Pay date: " + _payslip.PayDate.ToString("yyyy-MM-dd"), normal, Brushes.Black, left + width / 2, y);
                y += 32;

                y = Section(g, "Earnings", heading, shade, left, width, y);
                if (_payslip.PayType == PayType.Hourly)
                {
                    var rate = _payslip.Rate ?? 0;
                    y = Line(g, normal, pen, left, right, y, string.Format("Regular hours {0:0.##} x {1}", _payslip.RegularHours, rate.ToString("C2", Usd)), _payslip.RegularHours * rate);
                    y = Line(g, normal, pen, left, right, y, string.Format("Overtime hours {0:0.##} x 1.5", _payslip.OvertimeHours), _payslip.Gross - _payslip.RegularHours * rate);
                }
                else
                {
                    y = Line(g, normal, pen, left, right, y, "Monthly salary", _payslip.Gross);
                }
                y = Line(g, heading, pen, left, right, y, "Gross pay", _payslip.Gross);
                y += 12;

                y = Section(g, "Deductions", heading, shade, left, width, y);
                y = Line(g, normal, pen, left, right, y, "Income tax", -_payslip.IncomeTax);
                y = Line(g, normal, pen, left, right, y, "Social contribution", -_payslip.SocialContribution);
                y = Line(g, normal, pen, left, right, y, "Pension", -_payslip.Pension);
                y = Line(g, normal, pen, left, right, y, "Other deductions", -_payslip.OtherDeductions);
                y = Line(g, heading, pen, left, right, y, "Total deductions", -_payslip.TotalDeductions);
                y += 16;

                g.FillRectangle(band, left, y, width, 36);
                g.DrawString("NET PAY", heading, Brushes.White, left + 10, y + 8);
                var net = _payslip.Net.ToString("C2", Usd);
                var netSize = g.MeasureString(net, heading);
                g.DrawString(net, heading, Brushes.White, right - netSize.Width - 10, y + 8);
                y += 56;

                g.DrawString("This payslip was generated electronically and is valid without a signature. Amounts in USD.",
                    small, Brushes.Gray, left, y);
            }

            e.HasMorePages = false;
        }

        private static float Section(Graphics g, string text, Font font, Brush shade, float left, float width, float y)
        {
            g.FillRectangle(shade, left, y, width, 22);
            g.DrawString(text, font, Brushes.Black, left + 6, y + 2);
            return y + 26;
        }

        private static float Line(Graphics g, Font font, Pen pen, float left, float right, float y, string text, decimal amount)
        {
            g.DrawString(text, font, Brushes.Black, left + 6, y);
            var value = amount.ToString("C2", Usd);
            var size = g.MeasureString(value, font);
            g.DrawString(value, font, Brushes.Black, right - size.Width - 6, y);
            y += font.Height + 4;
            g.DrawLine(pen, left, y - 2, right, y - 2);
            return y;
        }
    }
}
