using System.Data.SQLite;

namespace PayrollDesktop.Data
{
    internal static class SchemaBuilder
    {
        private const string Ddl = @"
CREATE TABLE IF NOT EXISTS Departments (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    Name        TEXT NOT NULL UNIQUE COLLATE NOCASE,
    Code        TEXT NOT NULL,
    Description TEXT
);

CREATE TABLE IF NOT EXISTS Employees (
    Id              INTEGER PRIMARY KEY AUTOINCREMENT,
    EmployeeNumber  TEXT NOT NULL UNIQUE,
    FirstName       TEXT NOT NULL,
    LastName        TEXT NOT NULL,
    Email           TEXT NOT NULL UNIQUE COLLATE NOCASE,
    Phone           TEXT,
    JobTitle        TEXT NOT NULL,
    DepartmentId    INTEGER NOT NULL REFERENCES Departments(Id),
    HireDate        TEXT NOT NULL,
    TerminationDate TEXT,
    PayType         TEXT NOT NULL,
    AnnualSalary    REAL,
    HourlyRate      REAL,
    PensionOptIn    INTEGER NOT NULL DEFAULT 0,
    OtherDeductions REAL NOT NULL DEFAULT 0,
    IsActive        INTEGER NOT NULL DEFAULT 1
);

CREATE TABLE IF NOT EXISTS SalaryHistory (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    EmployeeId    INTEGER NOT NULL REFERENCES Employees(Id) ON DELETE CASCADE,
    EffectiveDate TEXT NOT NULL,
    PayType       TEXT NOT NULL,
    Amount        REAL NOT NULL,
    Reason        TEXT,
    ChangedBy     TEXT
);

CREATE TABLE IF NOT EXISTS DeductionTypes (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    Code          TEXT NOT NULL UNIQUE,
    Name          TEXT NOT NULL,
    DefaultAmount REAL NOT NULL
);

CREATE TABLE IF NOT EXISTS Timesheets (
    Id              INTEGER PRIMARY KEY AUTOINCREMENT,
    EmployeeId      INTEGER NOT NULL REFERENCES Employees(Id) ON DELETE CASCADE,
    WeekStart       TEXT NOT NULL,
    Status          TEXT NOT NULL,
    Mon REAL NOT NULL DEFAULT 0, Tue REAL NOT NULL DEFAULT 0, Wed REAL NOT NULL DEFAULT 0,
    Thu REAL NOT NULL DEFAULT 0, Fri REAL NOT NULL DEFAULT 0, Sat REAL NOT NULL DEFAULT 0,
    Sun REAL NOT NULL DEFAULT 0,
    Notes           TEXT,
    RejectionReason TEXT,
    SubmittedAt     TEXT,
    ReviewedBy      TEXT,
    ReviewedAt      TEXT,
    UNIQUE (EmployeeId, WeekStart)
);

CREATE TABLE IF NOT EXISTS PayRuns (
    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
    Name         TEXT NOT NULL,
    PeriodStart  TEXT NOT NULL,
    PeriodEnd    TEXT NOT NULL,
    PayDate      TEXT NOT NULL,
    Status       TEXT NOT NULL,
    CreatedBy    TEXT,
    CalculatedAt TEXT,
    ApprovedBy   TEXT,
    ApprovedAt   TEXT,
    PaidAt       TEXT
);

CREATE TABLE IF NOT EXISTS Payslips (
    Id                 INTEGER PRIMARY KEY AUTOINCREMENT,
    PayRunId           INTEGER NOT NULL REFERENCES PayRuns(Id) ON DELETE CASCADE,
    EmployeeId         INTEGER NOT NULL REFERENCES Employees(Id),
    PayType            TEXT NOT NULL,
    Rate               REAL,
    RegularHours       REAL NOT NULL DEFAULT 0,
    OvertimeHours      REAL NOT NULL DEFAULT 0,
    Gross              REAL NOT NULL,
    IncomeTax          REAL NOT NULL,
    SocialContribution REAL NOT NULL,
    Pension            REAL NOT NULL,
    OtherDeductions    REAL NOT NULL,
    Net                REAL NOT NULL,
    UNIQUE (PayRunId, EmployeeId)
);

CREATE TABLE IF NOT EXISTS TaxBrackets (
    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
    LowerBound REAL NOT NULL,
    UpperBound REAL,
    Rate       REAL NOT NULL
);

CREATE TABLE IF NOT EXISTS Settings (
    Key   TEXT PRIMARY KEY,
    Value TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Users (
    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
    Email        TEXT NOT NULL UNIQUE COLLATE NOCASE,
    DisplayName  TEXT NOT NULL,
    PasswordHash TEXT NOT NULL,
    Role         TEXT NOT NULL,
    EmployeeId   INTEGER REFERENCES Employees(Id),
    DepartmentId INTEGER REFERENCES Departments(Id),
    IsActive     INTEGER NOT NULL DEFAULT 1,
    LastLoginAt  TEXT
);

CREATE TABLE IF NOT EXISTS AuditLog (
    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
    Timestamp  TEXT NOT NULL,
    UserEmail  TEXT NOT NULL,
    Action     TEXT NOT NULL,
    EntityType TEXT NOT NULL,
    EntityId   TEXT,
    Details    TEXT
);

CREATE INDEX IF NOT EXISTS IX_Employees_Department ON Employees(DepartmentId, IsActive);
CREATE INDEX IF NOT EXISTS IX_Timesheets_Status ON Timesheets(Status);
CREATE INDEX IF NOT EXISTS IX_AuditLog_Timestamp ON AuditLog(Timestamp);
";

        public static void Create(SQLiteConnection cn)
        {
            using (var cmd = new SQLiteCommand(Ddl, cn))
            {
                cmd.ExecuteNonQuery();
            }
        }
    }
}
