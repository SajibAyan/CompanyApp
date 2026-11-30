# Demo video script (~4–5 minutes)

The rubric is graded from the **running demo**, so hit every line below in one take.

## Before recording

1. `Schema.sql` already run in SSMS (Users + Emp_details exist, 2 users, 3 employees).
2. Visual Studio: `CompanyApp.sln` open, **Ctrl+Shift+B** → Build succeeded, 0 errors.
3. Close other windows; notifications off; VS zoom 125%.
4. Record with **Win + Alt + R** (Xbox Game Bar) or OBS.
5. Say your name and ID first.

## Shots

**1. Intro (15 s)** — Solution Explorer expanded: 4 forms, each with `.cs`, `.Designer.cs`, `.resx`; one project only.
> "I am *name*, ID *xxxx*. This is the merge lab: Login and Register plus Employee CRUD merged into one Windows Forms application with one SQL Server database."

**2. SSMS — one database (45 s)**
- `Databases > dbCompanyApp > Tables` → show `dbo.Users` and `dbo.Emp_details`.
- Right-click `Emp_details` → **Design** → point at `CreatedBy`, then `Keys` → `FK_Emp_CreatedBy`.
- New query:
```sql
SELECT e.EmpId, e.EmpName, u.Username AS CreatedBy
FROM dbo.Emp_details e LEFT JOIN dbo.Users u ON e.CreatedBy = u.UserID;
```
- Run it. "The two former apps are now linked by a foreign key."

**3. One connection string (20 s)** — open `App.config`; then Ctrl+Shift+F search `Data Source` → only App.config hits.
> "One connection string, read through ConfigurationManager. Nothing is hard-coded."

**4. F5 — Login screen (20 s)**
- Show the login form appears first, not the CRUD form.
- Press Login with wrong password → error message.
- Say: "Program.cs starts at frmLogin, so the employees cannot be reached without logging in."

**5. Register (40 s)**
- Click **Register** → type `student01` / `pass123` / `pass123` → Register → success message → back on login.
- Show the row in SSMS: `SELECT * FROM dbo.Users;` → `student01` with UserID.
- Say: "Register inserts into dbo.Users with a parameterized INSERT; duplicate usernames are rejected by the UNIQUE constraint and checked in code."

**6. Login as admin → Dashboard (30 s)**
- `admin` / `admin123` → dashboard opens, welcome shows "Logged in as: admin".
- Grid shows the 3 employees with a **Created By** column.
- Type `ali` in search → Search → only Alice. Clear → Show All.
- Say: "Search filters on EmpId and EmpName with LIKE @kw in the same parameterized query."

**7. Manage Employees → Create (40 s)**
- Click **Manage Employees** → CRUD form opens.
- Add `E004` / your name / `22` / `01700000000` / Male → **Add** → success message, grid reloads.
- Point at the new row's Created By = `admin`.
- Say: "CreatedBy is stamped from Session.UserID, so the FK points at the user who is logged in."

**8. Search inside CRUD form (15 s)** — type `E00` in the CRUD search box → Search → filtered.

**9. Update (30 s)**
- Click the E004 row → fields fill (click on the row, or the arrow at the left edge).
- Change age to `25` → **Update** → success, grid shows 25, created-by unchanged.
- Say: "Update binds the row by column name, so adding a column does not shift the fields."

**10. Delete (20 s)** — click E004 → **Delete** → confirm → row gone.

**11. Back + Logout (25 s)**
- **Back** → dashboard reloads and shows the current data.
- **Logout** → confirm → login window appears cleared.
- Say: "Logout clears Session, opens a new login form and closes the dashboard — it does not exit the process."

**12. Close proof (10 s)** — close the login window, then open Task Manager → no `CompanyApp.exe` left.

**13. Code (40 s)** — open `Employee.cs` (show the LEFT JOIN SELECT + INSERT with @CreatedBy), `User.cs` (parameters), `frmDashboard.btnManageEmployee_Click`.

**14. Close (10 s)** — name, ID, "Login → Dashboard → CRUD → Logout all working on one database. Thank you."

## After

- Watch it once, check the grid text is readable.
- Upload to Drive (Anyone with the link) or YouTube Unlisted; put the link in the submission with the GitHub link.
