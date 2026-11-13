using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace PayrollDesktop.Services
{
    public static class DateHelper
    {
        public static DateTime StartOfWeek(DateTime date)
        {
            var diff = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
            return date.Date.AddDays(-diff);
        }

        public static DateTime StartOfMonth(DateTime date)
        {
            return new DateTime(date.Year, date.Month, 1);
        }

        public static DateTime EndOfMonth(DateTime date)
        {
            return StartOfMonth(date).AddMonths(1).AddDays(-1);
        }

        public static DateTime PayDateFor(DateTime monthStart, int payDay)
        {
            var day = Math.Min(payDay, DateTime.DaysInMonth(monthStart.Year, monthStart.Month));
            return new DateTime(monthStart.Year, monthStart.Month, day);
        }
    }

    /// <summary>Field validation shared by the edit dialogs.</summary>
    public static class ValidationRules
    {
        private static readonly Regex EmailPattern = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        public static string Required(string value, string field)
        {
            return string.IsNullOrWhiteSpace(value) ? field + " is required." : null;
        }

        public static string Email(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "Email is required.";
            return EmailPattern.IsMatch(value.Trim()) ? null : "Enter a valid email address.";
        }

        public static string PositiveAmount(string text, string field, out decimal value)
        {
            if (!decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out value))
                return field + " must be a number.";
            return value > 0 ? null : field + " must be greater than zero.";
        }

        public static string HireDate(DateTime value, DateTime today)
        {
            if (value.Date > today.Date) return "Hire date cannot be in the future.";
            if (value.Year < 1950) return "Hire date is not valid.";
            return null;
        }

        public static string DailyHours(decimal hours)
        {
            return hours < 0 || hours > 24 ? "Hours must be between 0 and 24." : null;
        }
    }

    public static class CsvExporter
    {
        public static string ToCsv(IEnumerable<string> header, IEnumerable<IEnumerable<object>> rows)
        {
            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",", header.Select(Escape)));
            foreach (var row in rows)
                sb.AppendLine(string.Join(",", row.Select(v => Escape(Format(v)))));
            return sb.ToString();
        }

        public static string ToCsv(DataTable table, params string[] skipColumns)
        {
            var columns = table.Columns.Cast<DataColumn>().Where(c => !skipColumns.Contains(c.ColumnName)).ToList();
            return ToCsv(columns.Select(c => c.ColumnName),
                table.Rows.Cast<DataRow>().Select(r => columns.Select(c => r[c] == DBNull.Value ? null : r[c])));
        }

        public static void Save(string path, string csv)
        {
            File.WriteAllText(path, csv, new UTF8Encoding(true));
        }

        private static string Format(object value)
        {
            if (value == null) return string.Empty;
            if (value is decimal) return ((decimal)value).ToString("0.00", CultureInfo.InvariantCulture);
            if (value is double) return ((double)value).ToString("0.00", CultureInfo.InvariantCulture);
            if (value is DateTime) return ((DateTime)value).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            return Convert.ToString(value, CultureInfo.InvariantCulture);
        }

        private static string Escape(string value)
        {
            if (value == null) return string.Empty;
            if (value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) < 0) return value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}
