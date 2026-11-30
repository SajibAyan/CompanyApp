# Merge Lab Report — CompanyApp

**Name:** MD Sajibul Islam
**ID:** *your ID*
**Course / Section:** *your section*
**Date:** 30 November 2026

> Export to PDF (Word: paste this text, File > Save As PDF). Replace the `[SCREENSHOT]` lines with your own pictures.

## 1. Before / after

**Before — two applications, two databases, two different data providers**

```
Login and Register (OleDb)            EmployeeDetails (SqlClient)
  frmLogin / frmRegister                Form1 (CRUD)
  db_users.mdb  (MS Access)             dbEmployeeDetails (SQL Server)
        │                                      │
        └── two .exe files, two Program.cs, two connection strings ──┘
```

**After — one application, one database, one provider**

```
CompanyApp.exe  (.NET Framework 4.8, SqlClient only)

  frmLogin ──► frmDashboard ──► frmEmployee
      │             │
      └── frmRegister
                    │
              dbCompanyApp (SQL Server)
              ├── dbo.Users        (UserID, Username, Password, CreatedAt)
              └── dbo.Emp_details  (EmpId, ..., CreatedBy) ──FK──► Users.UserID
```

## 2. The six conflicts and what I did with each

| # | Conflict | What I did |
|---|---|---|
| 1 | Different namespaces (`Login_and_Register` vs `EmployeeDetails`) | Every form uses `namespace EmployeeDetails`, in **both** the `.cs` and the `.Designer.cs` |
| 2 | Different providers (OleDb vs SqlClient) | Login/Register rewritten with `SqlConnection` + `SqlCommand`; no `System.Data.OleDb` left |
| 3 | Two databases (`.mdb` + SQL Server) | Both tables now live in `dbCompanyApp` |
| 4 | Different framework versions (4.7.2 vs 4.8) | Merged project targets v4.8 |
| 5 | Two `Program.cs` / two `Main()` | One `Program.cs`, `Application.Run(new frmLogin())` |
| 6 | `db_users.mdb` only existed in `bin\Debug` | All data moved into SQL Server; the `.mdb` dependency is gone |

## 3. A build error I hit during the merge

[SCREENSHOT of your own Error List]

The first errors after importing the forms were namespace errors:

- `CS0246: The type or namespace name 'frmLogin' could not be found` — `Program.cs` could not see the
  imported form because it was still in `namespace Login_and_Register`.
- `CS0103: The name 'txtUsername' does not exist in the current context` — the `.Designer.cs` file had not
  been imported, so the control fields did not exist.

**Fix:** copy all three files of a form (`.cs`, `.Designer.cs`, `.resx`), then replace
`namespace Login_and_Register` with `namespace EmployeeDetails` in **both** code files, and rebuild.
After the fix: `Build succeeded — 0 Warning(s), 0 Error(s)`.

## 4. Why one database is better than two

With users in Access and employees in SQL Server, "who created this employee record?" cannot be answered by
a query — the two tables are in different engines, so the data would have to be pulled into memory and matched
in C# by hand. In the merged database the answer is one statement:

```sql
SELECT e.EmpId, e.EmpName, u.Username AS CreatedBy
FROM dbo.Emp_details e
LEFT JOIN dbo.Users u ON e.CreatedBy = u.UserID;
```

The `FK_Emp_CreatedBy` foreign key also makes it impossible to store an employee for a user who does not exist,
and a single database can be backed up, restored and kept consistent as one unit. `LEFT JOIN` is used instead of
`JOIN` so that employee rows migrated from the old app (where `CreatedBy` is `NULL`) are still shown.

## 5. What is in the submission

- `CompanyApp.sln` — one project, one startup form (`frmLogin`)
- `Schema.sql` — database, both tables, FK, migrated accounts, sample rows
- `App.config` — a single connection string read via `ConfigurationManager`
- All four forms with `.cs` + `.Designer.cs` + `.resx`
- Demo video and GitHub link in the submission text
