IF DB_ID(N'StudentCrudTest') IS NULL
BEGIN
	CREATE DATABASE StudentCrudTest;
END;
GO

USE StudentCrudTest;
GO

IF OBJECT_ID(N'dbo.Students', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.Students
	(
		StudentId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Students PRIMARY KEY,
		FullName NVARCHAR(100) NOT NULL,
		Course NVARCHAR(20) NOT NULL,
		YearLevel INT NOT NULL,
		CONSTRAINT CK_Students_YearLevel CHECK (YearLevel BETWEEN 1 AND 4)
	);
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Students)
BEGIN
	INSERT INTO dbo.Students (FullName, Course, YearLevel)
	VALUES (N'Synthetic Test Student', N'IT', 1);
END;
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.Users
	(
		Username NVARCHAR(100) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
		Salt VARBINARY(16) NOT NULL,
		Hash VARBINARY(32) NOT NULL
	);
END;
GO
