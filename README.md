# IT-ELECT2_WEEK-3_MACADAUB

## Student CRUD Manager

A .NET Framework 4.7.2 WinForms app demonstrating parameterized student CRUD operations against a synthetic SQL Server LocalDB database.

## Run it

1. In SQL Server Management Studio, connect to `(LocalDB)\MSSQLLocalDB` and run [SetupStudents.sql](Week3_IT-Elective/Database/SetupStudents.sql).
2. Restore NuGet packages and run the WinForms project. It uses the `StudentsDb` connection string in `App.config`; change only the server/database values if your approved test instance differs.
3. Use only synthetic test data. Before a destructive manual test, run [ResetTestData.sql](Week3_IT-Elective/Database/ResetTestData.sql); it creates a dated backup table before clearing rows.
4. [AuditAndTests.sql](Week3_IT-Elective/Database/AuditAndTests.sql) runs transactional SQL smoke checks and rolls them back. Test scenarios, executed results, and the peer-review checklist are in [TestEvidence.md](Week3_IT-Elective/Database/TestEvidence.md). Results distinguish automated repository checks from unobserved UI and peer-review steps.
