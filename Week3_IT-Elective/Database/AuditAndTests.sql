USE StudentCrudTest;
GO

-- Controlled SQL-side schema checks using synthetic values only.
-- The transaction is rolled back, so test data is not retained.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

DECLARE @CreatedId int;
INSERT INTO dbo.Students (FullName, Course, YearLevel)
VALUES (N'O''Brien Synthetic', N'IT', 1);
SET @CreatedId = CONVERT(int, SCOPE_IDENTITY());

IF NOT EXISTS (SELECT 1 FROM dbo.Students WHERE StudentId = @CreatedId AND FullName = N'O''Brien Synthetic')
BEGIN
	;THROW 50002, 'Apostrophe round-trip check failed.', 1;
END;

UPDATE dbo.Students
SET FullName = N'Synthetic Updated', Course = N'CS', YearLevel = 4
WHERE StudentId = @CreatedId;
IF @@ROWCOUNT <> 1
BEGIN
	;THROW 50003, 'Targeted update check failed.', 1;
END;

DELETE FROM dbo.Students WHERE StudentId = @CreatedId;
IF @@ROWCOUNT <> 1
BEGIN
	;THROW 50004, 'Targeted delete check failed.', 1;
END;

ROLLBACK TRANSACTION;
PRINT 'SQL smoke checks passed; transaction rolled back.';
GO

-- The following invalid year should be rejected by the CHECK constraint.
-- Run separately if verifying the constraint; expected SQL error 547.
-- INSERT INTO dbo.Students (FullName, Course, YearLevel) VALUES (N'Synthetic Invalid', N'IT', 5);
GO
