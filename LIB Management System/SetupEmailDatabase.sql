-- SQL Script to create EmailHistory table
-- Run this in SQL Server Management Studio on your CollegeDB database

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[EmailHistory]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[EmailHistory](
        [EmailID] [int] IDENTITY(1,1) PRIMARY KEY,
        [Recipient] [nvarchar](255) NOT NULL,
        [Subject] [nvarchar](255) NOT NULL,
        [DateSent] [datetime] NOT NULL,
        [Status] [nvarchar](50) NOT NULL,
        [ErrorMessage] [nvarchar](max) NULL,
        [CreatedDate] [datetime] DEFAULT GETDATE()
    )

    PRINT 'EmailHistory table created successfully!'
END
ELSE
BEGIN
    PRINT 'EmailHistory table already exists!'
END

-- Also check if Student table has Email column, if not add it
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='Student' AND COLUMN_NAME='Email')
BEGIN
    ALTER TABLE Student ADD Email [nvarchar](255)
    PRINT 'Email column added to Student table!'
END
ELSE
BEGIN
    PRINT 'Student table already has Email column!'
END

-- Check if Lecturer table has Email column, if not add it
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='Lecturer' AND COLUMN_NAME='Email')
BEGIN
    ALTER TABLE Lecturer ADD Email [nvarchar](255)
    PRINT 'Email column added to Lecturer table!'
END
ELSE
BEGIN
    PRINT 'Lecturer table already has Email column!'
END
