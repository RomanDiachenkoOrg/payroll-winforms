using System;
using System.Data;
using System.Data.SQLite;
using System.Globalization;
using System.IO;

namespace PayrollDesktop.Data
{
    /// <summary>
    /// Location of the SQLite database and helpers shared by the repositories.
    /// The file lives in %LOCALAPPDATA%\AcmePayroll\payroll.db and is created on first run.
    /// </summary>
    public static class Database
    {
        private const string DateFormat = "yyyy-MM-dd";
        private const string DateTimeFormat = "yyyy-MM-dd HH:mm:ss";

        private static string _path;

        public static string FilePath
        {
            get
            {
                if (_path == null)
                {
                    var overridePath = Environment.GetEnvironmentVariable("ACME_PAYROLL_DB");
                    _path = !string.IsNullOrEmpty(overridePath)
                        ? overridePath
                        : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AcmePayroll", "payroll.db");
                }
                return _path;
            }
            set { _path = value; }
        }

        public static SQLiteConnection Open()
        {
            var cs = new SQLiteConnectionStringBuilder
            {
                DataSource = FilePath,
                ForeignKeys = true,
                Version = 3
            }.ToString();

            var connection = new SQLiteConnection(cs);
            connection.Open();
            return connection;
        }

        /// <summary>Creates the schema and sample data the first time the application starts.</summary>
        public static bool EnsureCreated()
        {
            var dir = Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

            var isNew = !File.Exists(FilePath);
            if (isNew) SQLiteConnection.CreateFile(FilePath);

            using (var cn = Open())
            {
                SchemaBuilder.Create(cn);
                if (isNew || Scalar<long>(cn, "SELECT COUNT(*) FROM Departments") == 0)
                {
                    new DataSeeder(cn).Seed();
                    return true;
                }
            }
            return false;
        }

        public static SQLiteCommand Command(SQLiteConnection cn, string sql, params object[] args)
        {
            var cmd = new SQLiteCommand(sql, cn);
            for (var i = 0; i + 1 < args.Length; i += 2)
            {
                cmd.Parameters.AddWithValue((string)args[i], ToDb(args[i + 1]));
            }
            return cmd;
        }

        public static int Execute(SQLiteConnection cn, string sql, params object[] args)
        {
            using (var cmd = Command(cn, sql, args))
            {
                return cmd.ExecuteNonQuery();
            }
        }

        public static T Scalar<T>(SQLiteConnection cn, string sql, params object[] args)
        {
            using (var cmd = Command(cn, sql, args))
            {
                var value = cmd.ExecuteScalar();
                if (value == null || value == DBNull.Value) return default(T);
                return (T)Convert.ChangeType(value, typeof(T), CultureInfo.InvariantCulture);
            }
        }

        public static long InsertAndGetId(SQLiteConnection cn, string sql, params object[] args)
        {
            Execute(cn, sql, args);
            return cn.LastInsertRowId;
        }

        public static DataTable Query(SQLiteConnection cn, string sql, params object[] args)
        {
            using (var cmd = Command(cn, sql, args))
            using (var adapter = new SQLiteDataAdapter(cmd))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public static object ToDb(object value)
        {
            if (value == null) return DBNull.Value;
            if (value is DateTime) return ((DateTime)value).TimeOfDay == TimeSpan.Zero
                ? ((DateTime)value).ToString(DateFormat, CultureInfo.InvariantCulture)
                : ((DateTime)value).ToString(DateTimeFormat, CultureInfo.InvariantCulture);
            if (value is decimal) return (double)(decimal)value;
            if (value is bool) return (bool)value ? 1 : 0;
            if (value.GetType().IsEnum) return value.ToString();
            return value;
        }

        public static string Stamp(DateTime value)
        {
            return value.ToString(DateTimeFormat, CultureInfo.InvariantCulture);
        }

        // ---- reader helpers -------------------------------------------------

        public static string GetString(this IDataRecord r, string name)
        {
            var o = r[name];
            return o == DBNull.Value ? null : Convert.ToString(o, CultureInfo.InvariantCulture);
        }

        public static int GetInt(this IDataRecord r, string name)
        {
            return Convert.ToInt32(r[name], CultureInfo.InvariantCulture);
        }

        public static int? GetNullableInt(this IDataRecord r, string name)
        {
            var o = r[name];
            return o == DBNull.Value ? (int?)null : Convert.ToInt32(o, CultureInfo.InvariantCulture);
        }

        public static decimal GetMoney(this IDataRecord r, string name)
        {
            var o = r[name];
            return o == DBNull.Value ? 0m : Math.Round(Convert.ToDecimal(o, CultureInfo.InvariantCulture), 2);
        }

        public static decimal? GetNullableMoney(this IDataRecord r, string name)
        {
            var o = r[name];
            return o == DBNull.Value ? (decimal?)null : Math.Round(Convert.ToDecimal(o, CultureInfo.InvariantCulture), 2);
        }

        public static bool GetBool(this IDataRecord r, string name)
        {
            return Convert.ToInt32(r[name], CultureInfo.InvariantCulture) != 0;
        }

        public static DateTime GetDate(this IDataRecord r, string name)
        {
            return ParseDate(r[name]).Value;
        }

        public static DateTime? GetNullableDate(this IDataRecord r, string name)
        {
            return ParseDate(r[name]);
        }

        public static T GetEnum<T>(this IDataRecord r, string name) where T : struct
        {
            return (T)Enum.Parse(typeof(T), Convert.ToString(r[name], CultureInfo.InvariantCulture));
        }

        private static DateTime? ParseDate(object o)
        {
            if (o == null || o == DBNull.Value) return null;
            if (o is DateTime) return (DateTime)o;
            return DateTime.Parse(Convert.ToString(o, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
        }
    }
}
