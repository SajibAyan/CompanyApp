# CompanyApp — Merge Lab (Login/Register + Employee CRUD)

One Visual Studio solution, one `.exe`, one SQL Server database.
Login → Register → Login → Dashboard (search) → Employee CRUD → Logout.

```
Launch → frmLogin → "Register" → frmRegister → back to frmLogin
                ↓ login OK
            frmDashboard  (search employees)
                ↓ "Manage Employees"
            frmEmployee   (Add / Update / Delete / Search)  → Back
                ↓ "Logout"
            frmLogin (cleared)
```

## 1. Database (SSMS)

1. Open SSMS, connect (Windows Authentication).
2. Open `Schema.sql` → **F5**.
3. It creates `dbCompanyApp` with `dbo.Users`, `dbo.Emp_details`, the FK `FK_Emp_CreatedBy`,
   2 accounts (`admin/admin123`, `sayan/pass123`) and 3 sample employees.

The app also creates the database and tables on first run if you forget this step,
but screenshots for the report should come from SSMS.

## 2. Connection string

Only one, in `CompanyApp\App.config`:

```
Data Source=.\SQLEXPRESS;Initial Catalog=dbCompanyApp;Integrated Security=True
```

If your server name is different, change `Data Source` to yours. Search the solution for
`Data Source` — you should find it **only** in App.config.

## 3. Run

Open `CompanyApp.sln` in Visual Studio 2019/2022 → F5 → login `admin` / `admin123`.

## Files

| File | Purpose |
|---|---|
| `CompanyApp.sln` | the single solution (one project, one startup form) |
| `Schema.sql` | CREATE DATABASE + both tables + FK + seed data |
| `CompanyApp\App.config` | the only connection string |
| `Program.cs` | `Application.Run(new frmLogin())` — never starts at the CRUD form |
| `User.cs` | login / register, SqlClient, parameterized |
| `Employee.cs` | employee CRUD + LEFT JOIN Users for "Created By" |
| `Session.cs` | stores `UserID` + `Username` after login |
| `Db.cs` | creates DB/tables on first run (lab manual §5.3) |
| `frmLogin`, `frmRegister`, `frmDashboard`, `frmEmployee` | `.cs` + `.Designer.cs` + `.resx` |

## How the graded tasks are covered

| Task | Where |
|---|---|
| T1 one database, both tables | `Schema.sql` |
| T2 App.config, builds clean | `App.config`, builds with 0 errors |
| T3 frmLogin/frmRegister imported, SqlClient | `frmLogin.cs`, `frmRegister.cs`, `User.cs` |
| T4 dashboard search on EmpId + EmpName (LIKE) | `frmDashboard.cs` → `Employee.GetEmployees(keyword)` |
| T5 search inside the CRUD form | `frmEmployee.cs` + `txtSearchEmp` |
| T6 startup = frmLogin, full navigation + logout | `Program.cs`, `btnLogout_Click`, `btnManageEmployee_Click` |
| T7 parameterized SQL, `using` everywhere | `User.cs`, `Employee.cs` |
| Task 8 (merge guide) CreatedBy FK, set from Session, shown via LEFT JOIN | `Employee.cs`, `frmEmployee.btnAdd_Click` |
| Task 9 grid bound by column **name** | `ShowRow()` uses `row.Cells["EmpId"]`, not index |

## Notes for viva

- `this.Hide()` keeps the form alive; `Close()` disposes it; `Application.Exit()` ends the process.
  Logout creates a fresh `frmLogin` and closes the dashboard, so no window is left hidden.
- Closing the login form fires `FormClosed` → `Application.Exit()`, so no orphan `.exe` stays in Task Manager.
- `CreatedBy` is nullable because employee rows from the old app have no known creator — that is why the
  grid query uses `LEFT JOIN`, not `JOIN`.
- Passwords are plain text to match the original `db_users.mdb`. Hashing (SHA-256) is the bonus task.

## GitHub

```bash
cd CompanyApp
git init
git add .
git commit -m "Merged login/register and employee CRUD into one app"
git branch -M main
git remote add origin https://github.com/YOUR-USERNAME/YOUR-REPO.git
git push -u origin main
```

Create the empty repo on github.com first (no README, no .gitignore).

## Submission

- Rename the folder `CompanyApp` → `<YourID>_CompanyApp` if your teacher asked for that.
- Build > Clean Solution, delete `bin`, `obj`, `.vs`, then zip as `<YourID>_<Name>_Merge_Lab.zip`.
- Include: solution, all `.cs`, `.Designer.cs`, `.resx`, `App.config`, `Schema.sql`, `Report.pdf`.
- Also attach the demo video link and the GitHub link.
