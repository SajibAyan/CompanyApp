# CompanyApp — Merge Lab (Login/Register + Employee CRUD)

Two separate lab applications merged into **one Visual Studio solution**, **one SQL Server
database** and **one process**. The old Access (`db_users.mdb`) login/register side and the
EmployeeDetails CRUD side now share the same database, the same connection string and the
same session.

**Author:** MD Sajibul Islam (AIUB, CSE)
**Course task:** Merge two applications into one solution with one database

---

## Features

**Login and Register (from the first app, now on SQL Server)**

- Login with a username and password checked against `dbo.Users`
- Register a new account, with a duplicate-username check
- Clear button, and a friendly error label instead of message boxes
- Closing the login window exits the whole application (no leftover process)

**Employee Details CRUD (from the second app)**

- DataGridView listing every employee, loaded with a `LEFT JOIN` so it also shows who created each row
- Search by employee ID **or** name (partial match)
- Add, Update, Delete, Clear with input validation
- Delete asks for confirmation
- `CreatedBy` is filled from the logged-in user, not typed by hand

**The merge itself**

- One database `dbCompanyApp` with two tables and a real foreign key
- One connection string, in `App.config` only
- `CreatedBy` is `INT` and points at `dbo.Users(UserID)` through `FK_Emp_CreatedBy`
- Grid cells are read and written by **column name** (`row.Cells["EmpId"]`), never by index
- Logout returns to a fresh login form and keeps the application alive
- No OleDb anywhere, no second `Main`, a single `CompanyApp.exe`

---

## Screenshots

**1. Login form**

![Login form](screenshots/1-login.png)

**2. Login failed with a wrong password**

![Wrong password](screenshots/2-login-error.png)

**3. Dashboard after login — note the Created By column**

![Dashboard](screenshots/3-dashboard.png)

**4. Employee CRUD form**

![Employee CRUD](screenshots/4-employee-crud.png)

**5. One database, two tables, one foreign key (SSMS)**

![Tables in SSMS](screenshots/5-ssms-tables.png)

**6. One query joining both tables**

![Join query](screenshots/6-join-query.png)

---

## Database

Database: `dbCompanyApp`

```
dbo.Users
  UserID    INT IDENTITY(1,1)  PK
  Username  NVARCHAR(50)       UNIQUE, NOT NULL
  Password  NVARCHAR(200)      NOT NULL
  CreatedAt DATETIME           DEFAULT GETDATE()

dbo.Emp_details
  EmpId      NVARCHAR(50)   PK
  EmpName    NVARCHAR(100)  NOT NULL
  EmpAge     INT            NOT NULL
  EmpContact NVARCHAR(20)
  EmpGender  NVARCHAR(10)
  CreatedBy  INT            NULL  -> FK_Emp_CreatedBy -> dbo.Users(UserID)
```

The join that ties the two original applications together:

```sql
SELECT e.EmpId, e.EmpName, e.EmpAge, e.EmpContact, e.EmpGender,
       ISNULL(u.Username, '-') AS CreatedBy
FROM dbo.Emp_details e
LEFT JOIN dbo.Users u ON e.CreatedBy = u.UserID;
```

`Schema.sql` creates the database, both tables, the foreign key and the sample data.
Running it once in SQL Server Management Studio is enough.

---

## Tech stack

- C# / Windows Forms on .NET Framework 4.8
- Visual Studio 2019 or 2022
- SQL Server (Express or LocalDB) + SQL Server Management Studio
- `System.Data.SqlClient`, no NuGet packages, no OleDb

---

## How to run

1. Open SSMS, connect to your SQL Server instance, open `Schema.sql` and press **F5**.
2. Open `CompanyApp.sln` in Visual Studio.
3. In `CompanyApp\App.config`, check that `Data Source` matches your server name
   (this solution was built against `.\SQLEXPRESS`).

   ```
   Data Source=.\SQLEXPRESS;Initial Catalog=dbCompanyApp;Integrated Security=True
   ```

4. Press **F5**.
5. Login with **admin / admin123**, or register a new account.
6. Dashboard > **Manage Employees** to add, search, update or delete.
7. **Logout** returns to the login form.

---

## Project structure

```
CompanyApp.sln
CompanyApp/
  App.config              the only connection string
  Program.cs              starts frmLogin
  Db.cs                   connection helper + creates the database if missing
  Session.cs              keeps the logged-in UserID and Username
  User.cs                 ValidateLogin, UsernameExists, RegisterUser
  Employee.cs             Select (with LEFT JOIN), Insert, Update, Delete
  frmLogin.cs             login screen, opens the dashboard
  frmRegister.cs          register screen, opened as a dialog
  frmDashboard.cs         employee list, search, entry point to CRUD
  frmEmployee.cs          add / update / delete form
Schema.sql                database + tables + foreign key + sample data
REPORT.md                 written report
DEMO_SCRIPT.md            what to show in the demo video
```

---

## Accounts and sample data

| Username | Password | Note |
| -------- | -------- | ---- |
| admin    | admin123 | created by `Schema.sql` |
| sayan    | pass123  | created by `Schema.sql` |

Three sample employees (E001–E003) are inserted, two created by `admin` and one by `sayan`,
which is what the Created By column shows.
