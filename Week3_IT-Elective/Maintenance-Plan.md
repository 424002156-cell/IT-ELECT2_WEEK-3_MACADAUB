# Maintenance and patching plan

## Current release and deployment

This capstone targets .NET Framework 4.7.2 and uses a parameterized SQL Server LocalDB connection configured with Windows integrated security. The Release configuration is the intended publish configuration. The project is currently configured as a framework-dependent desktop application; install the matching .NET Framework runtime and SQL Server LocalDB on a clean test machine, then run `Database/SetupStudents.sql` against that user's LocalDB instance before signing in. The setup script creates the student table and the salted credential table. No default account or password is included: the first user creates an account from the login screen.

ClickOnce publishing and the clean-machine/update tests have not yet been performed in this workspace. Before release, publish from Visual Studio using **Release** to a controlled folder, select the instructor-approved manifest signing option, choose the install/update location, and record the actual ClickOnce version and update settings here. On a second Windows user or computer, install from a copy of the publish folder, provision LocalDB and run the setup script, create an account, test sign-in, student changes, saved course, CSV export, and the AppData log. Publish a visible-label change and record whether ClickOnce offers/applies the update. Record any problems and fixes in the table below after testing; do not mark these checks complete until observed.

## Data and user files

- Student records and account hashes are stored in the user's LocalDB database. Back up the database before schema or data changes. The account table stores a random 16-byte salt and a 32-byte PBKDF2-SHA256 hash (600,000 iterations), never the typed password.
- The last selected course and application log are under `%APPDATA%\Week3_IT-Elective`. The log contains local timestamps, level, `Application.ProductVersion`, and event text. Failed sign-ins include the entered user name; passwords are never logged. Protect the Windows profile and do not send logs containing user names to public locations.
- CSV reports are user-selected exports. Check the destination and treat exported names as personal data; remove the file when it is no longer needed.

## Patch, test, and recovery

1. Reproduce the issue with synthetic records; avoid production data and credentials. Review the source for hard-coded passwords, test/default accounts, and unparameterized SQL before each release.
2. Make the smallest fix on a branch and run the build plus relevant CRUD, sign-in (valid user, unknown user, wrong password), file-write, CSV comma/quote, and log checks. Verify the app shows a friendly error and that log entries contain no passwords.
3. Publish a new ClickOnce version to the configured update location. Keep a dated copy of the last known-good publish folder and database backup in approved storage. Tell users what changed and whether they must restart.
4. Verify the new version and core workflows on a clean test profile before announcing the patch. Check the installed version, successful update behavior, saved setting, report, and log.
5. If the patch causes problems, stop further rollout. Republish the last known-good application binaries as a **newer ClickOnce version** (ClickOnce clients generally cannot downgrade to a lower publish version), restore the database backup only when the change affected data and after assessing lost updates, then retest and notify users. Preserve the failed release and error logs for diagnosis.

## Issues and release checks

| Date / version | Problem or test | Resolution / result | Status |
|---|---|---|---|
| Pending | ClickOnce publish, clean-profile install, and update test | Record observed results after performing Parts C | Not tested |
| Pending | Clean-profile LocalDB provisioning and schema setup | Confirm LocalDB is available and run `SetupStudents.sql` on the target profile | Not tested |
| Pending | Login close/invalid credentials, AppData write/log, and CSV comma/quote display in Excel | Exercise the visible UI checkpoints and record observed results | Not tested |
