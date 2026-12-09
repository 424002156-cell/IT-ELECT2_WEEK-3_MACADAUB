USE StudentCrudTest;
GO

-- Preserve test rows in a dated backup table before clearing the test database.
DECLARE @BackupTable sysname = N'Students_Backup_' + CONVERT(char(8), GETDATE(), 112)
	+ N'_' + REPLACE(CONVERT(char(8), GETDATE(), 108), N':', N'');
DECLARE @Sql nvarchar(max);

IF OBJECT_ID(N'dbo.Students', N'U') IS NULL
BEGIN
	;THROW 50001, 'dbo.Students does not exist. Run SetupStudents.sql first.', 1;
END;

SET @Sql = N'SELECT StudentId, FullName, Course, YearLevel INTO dbo.'
	+ QUOTENAME(@BackupTable) + N' FROM dbo.Students;';
EXEC sys.sp_executesql @Sql;

DELETE FROM dbo.Students;
DBCC CHECKIDENT (N'dbo.Students', RESEED, 0);
GO
