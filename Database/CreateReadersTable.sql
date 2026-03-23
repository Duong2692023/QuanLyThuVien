USE LibraryDb;
GO

-- Readers table for quản lý độc giả
IF OBJECT_ID('dbo.Readers', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Readers
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ReaderCode NVARCHAR(50) NOT NULL UNIQUE, -- Mã số độc giả
        Name NVARCHAR(200) NOT NULL,
        Address NVARCHAR(200) NULL,
        Birth NVARCHAR(50) NULL, -- kept as string to match existing UI; change to DATE if you switch UI to DateTimePicker
        Email NVARCHAR(200) NULL,
        Gender NVARCHAR(20) NULL
    );
END
GO