# IT-ELECT2_WEEK-3_MACADAUB

## Student CRUD Manager

A .NET Framework 4.7.2 WinForms app demonstrating parameterized student CRUD operations against a synthetic SQL Server LocalDB database. It includes a modal login with per-user salted PBKDF2 password hashes, per-user course settings and logs under AppData, and CSV export.

## Run it

1. In SQL Server Management Studio, connect to `(LocalDB)\MSSQLLocalDB` and run [SetupStudents.sql](Week3_IT-Elective/Database/SetupStudents.sql). It creates the student and user tables.
2. Restore NuGet packages and run the WinForms project. It uses the `StudentsDb` connection string in `App.config`; change only the server/database values if your approved test instance differs.
3. Create an account on the login screen; no default username or password is provided. Sign in, then add, update, and delete synthetic student records. Save the selected course and export the student table as CSV from the main form.
4. Use only synthetic test data. Before a destructive manual test, run [ResetTestData.sql](Week3_IT-Elective/Database/ResetTestData.sql); it creates a dated backup table before clearing rows.
5. [AuditAndTests.sql](Week3_IT-Elective/Database/AuditAndTests.sql) runs transactional SQL smoke checks and rolls them back. Test scenarios and prior execution evidence are in [TestEvidence.md](Week3_IT-Elective/Database/TestEvidence.md). Follow [Maintenance-Plan.md](Week3_IT-Elective/Maintenance-Plan.md) for deployment, clean-machine testing, and patch recovery; ClickOnce tests remain pending until performed.
