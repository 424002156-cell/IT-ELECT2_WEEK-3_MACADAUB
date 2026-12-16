using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Week3_IT_Elective
{
    public sealed class StudentForm : Form
    {
        private readonly StudentRepository repository;
        private readonly string signedInUserName;
        private readonly TextBox txtName;
        private readonly ComboBox cmbCourse;
        private readonly TextBox txtYear;
        private readonly DataGridView gridStudents;
        private readonly Label lblStatus;
        private readonly Button btnUpdate;
        private readonly Button btnDelete;

        public StudentForm(string signedInUserName)
        {
            repository = new StudentRepository();
            this.signedInUserName = signedInUserName;
            Text = "Student CRUD Manager";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(800, 560);
            Size = new Size(900, 640);
            BackColor = Color.FromArgb(248, 250, 252);
            Font = new Font("Segoe UI", 9F);

            var title = new Label
            {
                Text = "Student records",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 48, 69),
                Location = new Point(28, 20),
                AutoSize = true
            };
            var instructions = new Label
            {
                Text = "Signed in as " + signedInUserName + " | Version " + Application.ProductVersion,
                ForeColor = Color.FromArgb(91, 105, 121),
                Location = new Point(31, 61),
                AutoSize = true
            };

            Controls.Add(title);
            Controls.Add(instructions);
            Controls.Add(CreateLabel("Full name (required)", 31, 99));
            Controls.Add(CreateLabel("Course (required)", 455, 99));
            Controls.Add(CreateLabel("Year (1-4)", 670, 99));

            txtName = new TextBox { Location = new Point(34, 121), Size = new Size(400, 25), MaxLength = 100, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            cmbCourse = new ComboBox
            {
                Location = new Point(458, 121),
                Size = new Size(190, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            cmbCourse.Items.AddRange(new object[] { "IT", "CS", "Business", "Engineering" });
            txtYear = new TextBox { Location = new Point(673, 121), Size = new Size(90, 25), MaxLength = 10, Anchor = AnchorStyles.Top | AnchorStyles.Right };

            var btnAdd = CreateButton("Add", 34, 163, 105);
            btnUpdate = CreateButton("Update selected", 150, 163, 135);
            btnDelete = CreateButton("Delete selected", 296, 163, 135);
            var btnRefresh = CreateButton("Refresh", 442, 163, 105);
            var btnClear = CreateButton("Clear", 558, 163, 105);
            var btnSaveCourse = CreateButton("Save course", 674, 163, 125);
            var btnExport = CreateButton("Export CSV", 34, 202, 125);
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            btnAdd.Click += AddStudent;
            btnUpdate.Click += UpdateStudent;
            btnDelete.Click += DeleteStudent;
            btnRefresh.Click += delegate { LoadStudents(); };
            btnClear.Click += delegate { ClearInputs(); };
            btnSaveCourse.Click += SaveCourseSetting;
            btnExport.Click += ExportStudents;

            gridStudents = new DataGridView
            {
                Location = new Point(34, 245),
                Size = new Size(815, 296),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoGenerateColumns = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                BackgroundColor = Color.White
            };
            gridStudents.SelectionChanged += StudentSelectionChanged;

            lblStatus = new Label
            {
                Text = "Connecting to the test database...",
                Location = new Point(31, 560),
                Size = new Size(815, 28),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ForeColor = Color.FromArgb(46, 92, 64),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Controls.Add(txtName);
            Controls.Add(cmbCourse);
            Controls.Add(txtYear);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnRefresh);
            Controls.Add(btnClear);
            Controls.Add(btnSaveCourse);
            Controls.Add(btnExport);
            Controls.Add(gridStudents);
            Controls.Add(lblStatus);
            AcceptButton = btnAdd;
            Load += delegate { LoadStudents(); RestoreCourseSetting(); txtName.Focus(); };
        }

        private static Label CreateLabel(string text, int x, int y)
        {
            return new Label { Text = text, Location = new Point(x, y), AutoSize = true };
        }

        private static Button CreateButton(string text, int x, int y, int width)
        {
            return new Button { Text = text, Location = new Point(x, y), Size = new Size(width, 31), FlatStyle = FlatStyle.System };
        }

        private void AddStudent(object sender, EventArgs e)
        {
            Student student;
            if (!TryReadStudent(out student))
            {
                return;
            }

            RunDatabaseAction(delegate
            {
                int newId = repository.Add(student);
                RefreshStudentGrid();
                ClearInputs();
                lblStatus.Text = "Student added (ID " + newId.ToString(CultureInfo.InvariantCulture) + ").";
            });
        }

        private void UpdateStudent(object sender, EventArgs e)
        {
            Student selected = SelectedStudent();
            if (selected == null)
            {
                lblStatus.Text = "Select a student to update.";
                return;
            }

            Student updated;
            if (!TryReadStudent(out updated))
            {
                return;
            }
            updated.StudentId = selected.StudentId;

            RunDatabaseAction(delegate
            {
                bool changed = repository.Update(updated);
                RefreshStudentGrid();
                lblStatus.Text = changed ? "Selected student updated." : "That student no longer exists; no row was changed.";
            });
        }

        private void DeleteStudent(object sender, EventArgs e)
        {
            Student selected = SelectedStudent();
            if (selected == null)
            {
                lblStatus.Text = "Select a student to delete.";
                return;
            }

            DialogResult result = MessageBox.Show(this,
                "Delete " + selected.FullName + " (ID " + selected.StudentId.ToString(CultureInfo.InvariantCulture) + ")?",
                "Confirm deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (result != DialogResult.Yes)
            {
                lblStatus.Text = "Deletion canceled.";
                return;
            }

            RunDatabaseAction(delegate
            {
                bool deleted = repository.Delete(selected.StudentId);
                RefreshStudentGrid();
                lblStatus.Text = deleted ? "Selected student deleted." : "That student no longer exists; no row was changed.";
            });
        }

        private bool TryReadStudent(out Student student)
        {
            string course = cmbCourse.SelectedItem == null ? null : cmbCourse.SelectedItem.ToString();
            string error;
            if (StudentInputValidator.TryCreate(txtName.Text, course, txtYear.Text, out student, out error))
            {
                return true;
            }

            lblStatus.Text = error;
            if (error.StartsWith("Full name", StringComparison.Ordinal) || error.StartsWith("Enter a full name", StringComparison.Ordinal))
                txtName.Focus();
            else if (error.StartsWith("Select a course", StringComparison.Ordinal))
                cmbCourse.Focus();
            else
                txtYear.Focus();
            return false;
        }

        private void LoadStudents()
        {
            RunDatabaseAction(RefreshStudentGrid);
        }

        private void RefreshStudentGrid()
        {
            List<Student> students = repository.GetAll();
            gridStudents.DataSource = null;
            gridStudents.DataSource = students;
            if (gridStudents.Columns["StudentId"] != null)
                gridStudents.Columns["StudentId"].HeaderText = "Student ID";
            if (gridStudents.Columns["FullName"] != null)
                gridStudents.Columns["FullName"].HeaderText = "Full name";
            if (gridStudents.Columns["YearLevel"] != null)
                gridStudents.Columns["YearLevel"].HeaderText = "Year";
            lblStatus.Text = students.Count.ToString(CultureInfo.InvariantCulture) + " student record(s) loaded.";
            StudentSelectionChanged(null, EventArgs.Empty);
        }

        private void RunDatabaseAction(Action action)
        {
            try
            {
                action();
            }
            catch (SqlException ex)
            {
                string message = ex.Number == 547
                    ? "The entry violates a database rule. Check the student details and try again."
                    : "The student database is unavailable or rejected the request. Check the test database setup and try again.";
                lblStatus.Text = message;
                MessageBox.Show(this, message, "Database operation failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException)
            {
                string message = "The student operation could not be completed safely. Refresh the records and try again.";
                lblStatus.Text = message;
                MessageBox.Show(this, message, "Student operation failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void SaveCourseSetting(object sender, EventArgs e)
        {
            string course = cmbCourse.SelectedItem as string;
            if (string.IsNullOrEmpty(course))
            {
                lblStatus.Text = "Select a course before saving the setting.";
                return;
            }

            try
            {
                AppDataStore.SaveLastCourse(course);
                lblStatus.Text = "Last course saved for this Windows user.";
            }
            catch (UnauthorizedAccessException ex)
            {
                ShowFileFailure("save the course setting", ex);
            }
            catch (IOException ex)
            {
                ShowFileFailure("save the course setting", ex);
            }
        }

        private void RestoreCourseSetting()
        {
            try
            {
                string course = AppDataStore.ReadLastCourse();
                if (!string.IsNullOrEmpty(course) && cmbCourse.Items.Contains(course))
                    cmbCourse.SelectedItem = course;
            }
            catch (UnauthorizedAccessException ex)
            {
                ShowFileFailure("read the course setting", ex);
            }
            catch (IOException ex)
            {
                ShowFileFailure("read the course setting", ex);
            }
        }

        private void ExportStudents(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog { Filter = "CSV files (*.csv)|*.csv", DefaultExt = "csv", AddExtension = true, FileName = "students.csv" })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    List<Student> students = repository.GetAll();
                    using (var writer = new StreamWriter(dialog.FileName, false, new UTF8Encoding(true)))
                    {
                        writer.WriteLine("\"Student ID\",\"Full name\",\"Course\",\"Year\"");
                        foreach (Student student in students)
                        {
                            writer.Write(EscapeCsv(student.StudentId.ToString(CultureInfo.InvariantCulture)));
                            writer.Write(',');
                            writer.Write(EscapeCsv(student.FullName));
                            writer.Write(',');
                            writer.Write(EscapeCsv(student.Course));
                            writer.Write(',');
                            writer.WriteLine(EscapeCsv(student.YearLevel.ToString(CultureInfo.InvariantCulture)));
                        }
                    }
                    lblStatus.Text = "Student report exported.";
                }
                catch (UnauthorizedAccessException ex)
                {
                    ShowFileFailure("save the CSV report", ex);
                }
                catch (IOException ex)
                {
                    ShowFileFailure("save the CSV report", ex);
                }
                catch (SqlException)
                {
                    string message = "The student report could not be loaded from the database. Refresh and try again.";
                    lblStatus.Text = message;
                    MessageBox.Show(this, message, "Report failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private static string EscapeCsv(string value)
        {
            return "\"" + (value ?? string.Empty).Replace("\"", "\"\"") + "\"";
        }

        private void ShowFileFailure(string operation, Exception exception)
        {
            string message = "Unable to " + operation + ". Check that your user folder is available and try again.";
            try
            {
                AppDataStore.AppendLog("ERROR", "Failed to " + operation + " for user: " + signedInUserName + " (" + exception.GetType().Name + ").");
            }
            catch (UnauthorizedAccessException)
            {
                message += " The failure could not be written to the application log.";
            }
            catch (IOException)
            {
                message += " The failure could not be written to the application log.";
            }

            lblStatus.Text = message;
            MessageBox.Show(this, message, "File operation failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private Student SelectedStudent()
        {
            if (gridStudents.CurrentRow == null)
                return null;
            return gridStudents.CurrentRow.DataBoundItem as Student;
        }

        private void StudentSelectionChanged(object sender, EventArgs e)
        {
            Student selected = SelectedStudent();
            bool hasSelection = selected != null;
            btnUpdate.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;
            if (!hasSelection)
                return;

            txtName.Text = selected.FullName;
            cmbCourse.SelectedItem = selected.Course;
            txtYear.Text = selected.YearLevel.ToString(CultureInfo.InvariantCulture);
        }

        private void ClearInputs()
        {
            txtName.Clear();
            cmbCourse.SelectedIndex = -1;
            txtYear.Clear();
            gridStudents.ClearSelection();
            gridStudents.CurrentCell = null;
            StudentSelectionChanged(null, EventArgs.Empty);
            txtName.Focus();
        }
    }
}
