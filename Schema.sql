-- ============================================================
--  CompanyApp  |  Merge Lab  |  Schema.sql
--  Run this in SQL Server Management Studio (F5).
--  Creates the ONE database used by both former applications.
-- ============================================================

IF DB_ID('dbCompanyApp') IS NULL
    CREATE DATABASE dbCompanyApp;
GO

USE dbCompanyApp;
GO

-- ===== from the Login and Register app (was Access tbl_users) =====
IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        UserID    INT IDENTITY(1,1) NOT NULL,
        Username  NVARCHAR(50)  NOT NULL,
        [Password] NVARCHAR(200) NOT NULL,
        CreatedAt DATETIME NOT NULL CONSTRAINT DF_Users_Created DEFAULT (GETDATE()),

        CONSTRAINT PK_Users PRIMARY KEY (UserID),
        CONSTRAINT UQ_Users_Uname UNIQUE (Username)
    );
END
GO

-- ===== from the EmployeeDetails app =====
IF OBJECT_ID('dbo.Emp_details', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Emp_details
    (
        EmpId      NVARCHAR(50)  NOT NULL,
        EmpName    NVARCHAR(100) NOT NULL,
        EmpAge     INT           NOT NULL,
        EmpContact NVARCHAR(20)  NULL,
        EmpGender  NVARCHAR(10)  NULL,
        CreatedBy  INT           NULL,   -- link to the user who created the row

        CONSTRAINT PK_Emp_details PRIMARY KEY (EmpId),
        CONSTRAINT FK_Emp_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(UserID)
    );
END
GO

-- If the table already existed from the earlier lab, add the link column now.
IF COL_LENGTH('dbo.Emp_details', 'CreatedBy') IS NULL
    ALTER TABLE dbo.Emp_details ADD CreatedBy INT NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Emp_CreatedBy')
    ALTER TABLE dbo.Emp_details
        ADD CONSTRAINT FK_Emp_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(UserID);
GO

-- ===== accounts (migrated from db_users.mdb) =====
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = 'admin')
    INSERT INTO dbo.Users (Username, [Password]) VALUES ('admin', 'admin123');
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = 'sayan')
    INSERT INTO dbo.Users (Username, [Password]) VALUES ('sayan', 'pass123');
GO

-- ===== sample employees =====
IF NOT EXISTS (SELECT 1 FROM dbo.Emp_details)
BEGIN
    INSERT INTO dbo.Emp_details (EmpId, EmpName, EmpAge, EmpContact, EmpGender, CreatedBy)
    VALUES ('E001', 'Alice Rahman', 25, '01711000001', 'Female', (SELECT UserID FROM dbo.Users WHERE Username = 'admin')),
           ('E002', 'Bob Hossain',  30, '01912000002', 'Male',   (SELECT UserID FROM dbo.Users WHERE Username = 'admin')),
           ('E003', 'Carol Islam',  28, '01819000003', 'Female', (SELECT UserID FROM dbo.Users WHERE Username = 'sayan'));
END
GO

-- ===== proof that one database can answer what two databases could not =====
SELECT e.EmpId, e.EmpName, e.EmpAge, e.EmpContact, e.EmpGender, u.Username AS CreatedBy
FROM dbo.Emp_details e
LEFT JOIN dbo.Users u ON e.CreatedBy = u.UserID
ORDER BY e.EmpId;
GO
