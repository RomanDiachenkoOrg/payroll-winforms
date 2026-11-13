# Acme Payroll (desktop)

Windows desktop application used by Acme Corp's HR and finance staff to run monthly payroll:
employees and departments, weekly timesheets with manager approval, pay runs with tax / social /
pension calculation, printable payslips, cost reports and an audit trail.

Classic WinForms MDI application on .NET Framework 4.8 with a local SQLite database.

## Tech stack

| Area      | Technology                                                            |
|-----------|-----------------------------------------------------------------------|
| UI        | Windows Forms (MDI), DataGridView, ErrorProvider, PrintDocument       |
| Runtime   | .NET Framework 4.8, C# 7.3                                            |
| Data      | ADO.NET + System.Data.SQLite 1.0.118 (hand-written DAL)               |
| Build     | Old-style `.csproj`, `packages.config`, MSBuild                        |
| Tests     | MSTest 2.2                                                            |
| CI        | GitHub Actions (`windows-latest`)                                      |

## Prerequisites

* Windows 10/11 with .NET Framework 4.8 (pre-installed on current Windows)
* To build: Visual Studio 2019/2022 with the ".NET desktop development" workload,
  or Build Tools for Visual Studio 2022 + `nuget.exe` 6.x

## Running

### From Visual Studio

1. Open `PayrollDesktop.sln`.
2. Build (NuGet packages are restored automatically).
3. Start `PayrollDesktop` (F5).

### From the command line

```bat
nuget restore PayrollDesktop.sln
msbuild PayrollDesktop.sln /p:Configuration=Release
src\PayrollDesktop\bin\Release\AcmePayroll.exe
```

### Prebuilt

Every CI run uploads an `AcmePayroll` artifact (exe + SQLite libraries). Download it from the
Actions tab, unzip and run `AcmePayroll.exe`.

On first start the database is created at `%LOCALAPPDATA%\AcmePayroll\payroll.db` and filled with
sample data (5 departments, 25 employees, timesheets, two paid pay runs and a draft run for the
current month). Delete the file to start over. Set the environment variable `ACME_PAYROLL_DB` to use
a different file.

## Demo accounts

Password for all accounts: **`Passw0rd!`**

| Email                | Role     | Access                                                                   |
|----------------------|----------|--------------------------------------------------------------------------|
| `admin@acme.test`    | Admin    | Everything                                                               |
| `manager@acme.test`  | Manager  | Engineering: approve/reject team timesheets, employee list, reports      |
| `employee@acme.test` | Employee | Own profile, own payslips, enter and submit own timesheets               |

## Screens

| Window (form)                         | Opened from                     | Purpose                                                       |
|---------------------------------------|---------------------------------|---------------------------------------------------------------|
| `LoginForm`                           | start-up / File > Sign out      | Sign in, validation and wrong-password message                |
| `MainForm`                            | -                               | MDI shell: menu, toolbar, status bar (user, database path)    |
| `DashboardForm`                       | View > Dashboard (F2)           | Headcount, last payroll, pending timesheets, next pay date, cost chart, recent activity |
| `EmployeeListForm`                    | View > Employees (F3)           | Search, department/status filter, sortable grid, paging, CSV export |
| `EmployeeEditForm` (dialog)           | Employees > New / Edit          | Employee form with validation (ErrorProvider)                 |
| `EmployeeDetailsForm`                 | Employees > Details, My profile | Profile, salary history, payslips, add raise, deactivate      |
| `RaiseDialog`                         | Employee details > Add raise    | Salary / rate change                                          |
| `TimesheetListForm`                   | View > Timesheets (F4)          | Status filter, submit, approve, reject                        |
| `TimesheetEditForm` (dialog)          | Timesheets > New / Open         | Weekly timesheet Mon-Sun, 0-24 h per day                      |
| `RejectReasonDialog`                  | Timesheets > Reject             | Rejection reason                                              |
| `PayRunListForm`, `NewPayRunDialog`   | View > Pay runs (F5)            | Pay run list, create a run for a period                       |
| `PayRunDetailForm`                    | Pay runs > Open                 | Calculate, review lines, approve, mark paid, CSV export       |
| `PayslipForm`                         | Pay run / profile > Open payslip| Breakdown, print preview, print, CSV export                   |
| `DepartmentListForm`, `DepartmentEditDialog` | View > Departments       | Department CRUD; delete blocked while it has active employees |
| `ReportForm`                          | View > Reports                  | Payroll cost by department for a period, CSV export           |
| `AdminForm`                           | Admin menu                      | Tax brackets & rates, users, audit log with filters           |

## Payroll rules

* Salaried: monthly gross = annual salary / 12.
* Hourly: rate x regular hours + rate x 1.5 x overtime, where overtime = hours above 40 in a week.
  Only approved timesheets whose week starts in the pay period are paid.
* Monthly progressive income tax: 0-1,000 at 0 %, 1,000-4,000 at 15 %, above 4,000 at 25 %.
* Social contribution 5 % of gross, pension 3 % of gross for employees who opted in.
* Other deductions (health insurance, union dues, ...) are a fixed monthly amount per employee.
* Net = gross - tax - social - pension - other, rounded half-up to cents (USD).

Pay run workflow: Draft -> Calculated -> Approved -> Paid. Paid runs are locked.

## Project structure

```
PayrollDesktop.sln
├── src/PayrollDesktop/          WinForms application (AcmePayroll.exe)
│   ├── Forms/                   MDI shell, child windows and dialogs (*.cs + *.Designer.cs)
│   ├── Calculation/             PayrollCalculator, TaxTable, OvertimeCalculator
│   ├── Data/                    SQLite schema, sample data seeder, repositories (ADO.NET)
│   ├── Models/                  Plain entity classes and enums
│   ├── Services/                Pay run / timesheet workflow, authentication, validation, CSV
│   └── Printing/                Payslip PrintDocument
├── tests/PayrollDesktop.Tests/  MSTest unit and database tests
└── .github/workflows/ci.yml
```

## Tests

From Visual Studio: Test > Run All Tests. From the command line after a Release build:

```bat
vstest.console.exe tests\PayrollDesktop.Tests\bin\Release\PayrollDesktop.Tests.dll
```
