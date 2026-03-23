-- Create database (run once if not existing)
IF DB_ID('LibraryDb') IS NULL
BEGIN
    CREATE DATABASE LibraryDb;
END
GO

USE LibraryDb;
GO

-- Users table (simple demo: plaintext password; replace with hashed password in production)
IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        Password NVARCHAR(256) NOT NULL,
        FullName NVARCHAR(200) NULL
    );
END
GO

-- Login logs
IF OBJECT_ID('dbo.LoginLogs', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.LoginLogs
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL,
        LoginTime DATETIME NOT NULL,
        CONSTRAINT FK_LoginLogs_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(Id)
    );
END
GO

-- Insert demo admin (password = 'admin')
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = 'admin')
BEGIN
    INSERT INTO dbo.Users (Username, Password, FullName) VALUES ('admin', 'admin', 'Administrator');
END
GO