using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Globalization;
using System.Text;
using PayrollDesktop.Models;

namespace PayrollDesktop.Data
{
    public class UserRepository
    {
        public AppUser GetByEmail(string email)
        {
            using (var cn = Database.Open())
            using (var cmd = Database.Command(cn, "SELECT * FROM Users WHERE Email = @e COLLATE NOCASE", "@e", (email ?? "").Trim()))
            using (var r = cmd.ExecuteReader())
            {
                if (!r.Read()) return null;
                return new AppUser
                {
                    Id = r.GetInt("Id"),
                    Email = r.GetString("Email"),
                    DisplayName = r.GetString("DisplayName"),
                    PasswordHash = r.GetString("PasswordHash"),
                    Role = r.GetEnum<UserRole>("Role"),
                    EmployeeId = r.GetNullableInt("EmployeeId"),
                    DepartmentId = r.GetNullableInt("DepartmentId"),
                    IsActive = r.GetBool("IsActive"),
                    LastLoginAt = r.GetNullableDate("LastLoginAt")
                };
            }
        }

        public void RecordLogin(int userId)
        {
            using (var cn = Database.Open())
            {
                Database.Execute(cn, "UPDATE Users SET LastLoginAt = @at WHERE Id = @id", "@at", Database.Stamp(DateTime.Now), "@id", userId);
            }
        }

        public DataTable GetList()
        {
            using (var cn = Database.Open())
            {
                return Database.Query(cn, @"
SELECT u.Id, u.Email, u.DisplayName AS Name, u.Role, IFNULL(d.Name, '-') AS Department,
       CASE WHEN u.IsActive = 1 THEN 'Active' ELSE 'Disabled' END AS Status, u.LastLoginAt AS [Last sign-in]
FROM Users u LEFT JOIN Departments d ON d.Id = u.DepartmentId ORDER BY u.Email");
            }
        }
    }

    public class AuditRepository
    {
        public static void Write(SQLiteConnection cn, string user, string action, string entityType, object entityId, string details)
        {
            Database.Execute(cn, @"INSERT INTO AuditLog (Timestamp, UserEmail, Action, EntityType, EntityId, Details)
VALUES (@ts, @u, @a, @t, @id, @d)",
                "@ts", Database.Stamp(DateTime.Now), "@u", user ?? "system", "@a", action, "@t", entityType,
                "@id", entityId == null ? null : Convert.ToString(entityId, CultureInfo.InvariantCulture), "@d", details);
        }

        public void Write(string user, string action, string entityType, object entityId, string details)
        {
            using (var cn = Database.Open())
            {
                Write(cn, user, action, entityType, entityId, details);
            }
        }

        public DataTable Search(string user, string action, DateTime? from, DateTime? to)
        {
            var where = new StringBuilder(" WHERE 1 = 1");
            var args = new List<object>();
            if (!string.IsNullOrWhiteSpace(user)) { where.Append(" AND UserEmail LIKE @u"); args.Add("@u"); args.Add("%" + user.Trim() + "%"); }
            if (!string.IsNullOrWhiteSpace(action)) { where.Append(" AND Action = @a"); args.Add("@a"); args.Add(action); }
            if (from.HasValue) { where.Append(" AND Timestamp >= @f"); args.Add("@f"); args.Add(from.Value.Date); }
            if (to.HasValue) { where.Append(" AND Timestamp < @t"); args.Add("@t"); args.Add(to.Value.Date.AddDays(1)); }

            using (var cn = Database.Open())
            {
                return Database.Query(cn, "SELECT Timestamp, UserEmail AS [User], Action, EntityType AS Entity, EntityId AS [Id], Details FROM AuditLog"
                    + where + " ORDER BY Timestamp DESC, Id DESC LIMIT 500", args.ToArray());
            }
        }

        public List<string> GetActions()
        {
            var list = new List<string>();
            using (var cn = Database.Open())
            using (var cmd = Database.Command(cn, "SELECT DISTINCT Action FROM AuditLog ORDER BY Action"))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read()) list.Add(r.GetString(0));
            }
            return list;
        }

        public DataTable GetRecent(int count)
        {
            using (var cn = Database.Open())
            {
                return Database.Query(cn, "SELECT Timestamp, UserEmail AS [User], Action, EntityType AS Entity, Details FROM AuditLog ORDER BY Timestamp DESC, Id DESC LIMIT @n", "@n", count);
            }
        }
    }

    public class SettingsRepository
    {
        public PayrollSettings Load()
        {
            var s = new PayrollSettings();
            using (var cn = Database.Open())
            {
                using (var cmd = Database.Command(cn, "SELECT Key, Value FROM Settings"))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        var value = r.GetString(1);
                        switch (r.GetString(0))
                        {
                            case "SocialContributionRate": s.SocialContributionRate = Dec(value); break;
                            case "PensionRate": s.PensionRate = Dec(value); break;
                            case "OvertimeMultiplier": s.OvertimeMultiplier = Dec(value); break;
                            case "WeeklyOvertimeThreshold": s.WeeklyOvertimeThreshold = Dec(value); break;
                            case "PayDayOfMonth": s.PayDayOfMonth = int.Parse(value, CultureInfo.InvariantCulture); break;
                        }
                    }
                }

                using (var cmd = Database.Command(cn, "SELECT LowerBound, UpperBound, Rate FROM TaxBrackets ORDER BY LowerBound"))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        s.Brackets.Add(new TaxBracket
                        {
                            LowerBound = r.GetMoney("LowerBound"),
                            UpperBound = r.GetNullableMoney("UpperBound"),
                            Rate = Math.Round(Convert.ToDecimal(r["Rate"], CultureInfo.InvariantCulture), 4)
                        });
                    }
                }
            }
            return s;
        }

        public void Save(PayrollSettings s, string user)
        {
            using (var cn = Database.Open())
            using (var tx = cn.BeginTransaction())
            {
                Save(cn, s);
                AuditRepository.Write(cn, user, "SettingsChange", "Settings", null,
                    string.Format(CultureInfo.InvariantCulture, "social {0:P1}, pension {1:P1}, {2} brackets",
                        s.SocialContributionRate, s.PensionRate, s.Brackets.Count));
                tx.Commit();
            }
        }

        internal static void Save(SQLiteConnection cn, PayrollSettings s)
        {
            Put(cn, "SocialContributionRate", s.SocialContributionRate);
            Put(cn, "PensionRate", s.PensionRate);
            Put(cn, "OvertimeMultiplier", s.OvertimeMultiplier);
            Put(cn, "WeeklyOvertimeThreshold", s.WeeklyOvertimeThreshold);
            Put(cn, "PayDayOfMonth", s.PayDayOfMonth);

            Database.Execute(cn, "DELETE FROM TaxBrackets");
            foreach (var b in s.Brackets)
            {
                Database.Execute(cn, "INSERT INTO TaxBrackets (LowerBound, UpperBound, Rate) VALUES (@l, @u, @r)",
                    "@l", b.LowerBound, "@u", b.UpperBound, "@r", b.Rate);
            }
        }

        private static void Put(SQLiteConnection cn, string key, object value)
        {
            Database.Execute(cn, "INSERT OR REPLACE INTO Settings (Key, Value) VALUES (@k, @v)",
                "@k", key, "@v", Convert.ToString(value, CultureInfo.InvariantCulture));
        }

        private static decimal Dec(string value)
        {
            return decimal.Parse(value, NumberStyles.Number, CultureInfo.InvariantCulture);
        }
    }
}
