# Student CRUD test and review record

All sample data in this exercise is synthetic. The application targets the `StudentCrudTest` database created by `SetupStudents.sql`. Never point this exercise at a production database.

## Baseline audit

The project did not contain an instructor-provided SQL listing or database access code to reproduce. The existing screen held names only in an in-memory ListBox. It therefore had no persistence, update operation, database input path, or unsafe SQL statement to execute. The corrective implementation adds a repository with typed SQL parameters, a primary-key-targeted update/delete, disposal via `using`, and row-count checks. Do not copy or execute unsafe concatenated SQL as a test.

| Scenario | Cause in baseline / relevant risk | Correction | Retest |
|---|---|---|---|
| Apostrophe input | Baseline accepted in-memory text only; no SQL injection path existed to reproduce. Concatenating this value into SQL would break quoting and create injection risk. | Parameterized `@FullName` (`NVarChar(100)`). | Run case 8 below; verify the exact name round-trips. |
| Nonnumeric year | Baseline had no year field. | UI parses year with `int.TryParse`; invalid text is rejected before repository access. | Run case 6 below. |
| Out-of-range year | Baseline had no year field or database constraint. | UI range is 1–4; database `CHECK` is defense in depth. | Run cases 5 and 7 below. |
| Unsafe update | Baseline had no update or SQL. | `UPDATE ... WHERE StudentId = @StudentId`, with explicit typed values and one-row result check. | Run cases 3 and 4 below. |

## Test cases

Executed on 2026-12-09 against LocalDB `MSSQLLocalDB` after a backup/reset. Cases exercised `StudentInputValidator` and the compiled `StudentRepository` against synthetic rows; the WinForms click path was not automated.

| # | Operation / input | Expected result | Actual result |
|---|---|---|---|
| 1 | Get all after setup | Synthetic seed row is displayed. | PASS — one synthetic seed row returned. |
| 2 | Add: name `Synthetic Lower`, course `IT`, year `1` | One row is added and displayed. | PASS — year 1 row inserted and returned by GetAll. |
| 3 | Update the selected row to `Synthetic Upper`, course `CS`, year `4` | Only the selected StudentId changes. | PASS — matching ID had year 4 and course CS after update. |
| 4 | Delete the selected row | Only the selected StudentId is removed. | PASS — delete returned true; row absent from GetAll. |
| 5 | Add year `0` | Rejected by client validation; no row is added. | PASS — validator rejected year 0. |
| 6 | Add year `abc` | Rejected as nonnumeric; no row is added. | PASS — validator rejected nonnumeric input. |
| 7 | Attempt SQL insert with year `5` using the commented statement in `AuditAndTests.sql` | Database rejects it with CHECK constraint error 547. | PASS — repository insert and SQL smoke insert both rejected year 5 with error 547. |
| 8 | Add name `O'Brien Synthetic` | Name is stored/retrieved literally; no SQL syntax error or extra row. | PASS — parameterized repository round-tripped the exact apostrophe name. |
| 9 | Add blank/whitespace name | Required-field validation prevents the database call. | PASS — validator rejected whitespace-only name. |
| 10 | Add a name longer than 100 characters | Client validation rejects it; no row is added. | PASS — 101 characters rejected; 100 characters accepted. |
| 11 | Update/delete after selection is cleared or target row no longer exists | No unintended row changes; not-found status is shown. | PASS — update and delete with a nonexistent ID both reported no affected row. |
| 12 | Start with LocalDB stopped/unavailable | Friendly database-unavailable message; no connection details or secrets shown. | PARTIAL — invalid LocalDB instance produced a SqlException for the UI handler; visible UI message was not manually observed. |
| 13 | Get all, then add, update, and delete a valid row | Each CRUD operation completes and GetAll reflects persisted state. | PASS — complete repository round-trip succeeded. |

Before the integration tests, `ResetTestData.sql` copied the existing synthetic row to `Students_Backup_YYYYMMDD_HHmmss`, cleared the table, and reset the identity; `SetupStudents.sql` then seeded one synthetic row. `AuditAndTests.sql` wraps its smoke test in a transaction and rolls it back.

## Peer review

No peer implementation or review notes were supplied, so a peer review cannot honestly be marked complete. Review checklist for a peer: verify typed parameterization (including apostrophes), required/range/length validation, `using` disposal, and UPDATE/DELETE predicates scoped to exactly one `StudentId`. Record reviewer, date, findings, and fixes here after the review. Validation choice to explain aloud: `int.TryParse` prevents nonnumeric year text from reaching SQL, while the database CHECK constraint independently protects the stored range.
