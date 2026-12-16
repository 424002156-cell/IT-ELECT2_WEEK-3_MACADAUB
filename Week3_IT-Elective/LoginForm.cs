using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Week3_IT_Elective
{
    internal sealed class LoginForm : Form
    {
        private readonly AuthRepository repository;
        private readonly TextBox txtUsername;
        private readonly TextBox txtPassword;

        internal string SignedInUserName { get; private set; }

        internal LoginForm()
        {
            repository = new AuthRepository();
            Text = "Sign in";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(360, 220);
            Font = new Font("Segoe UI", 9F);

            var title = new Label { Text = "Student CRUD Manager", Font = new Font("Segoe UI", 16F, FontStyle.Bold), AutoSize = true, Location = new Point(24, 20) };
            var usernameLabel = new Label { Text = "Username", AutoSize = true, Location = new Point(26, 73) };
            txtUsername = new TextBox { Location = new Point(110, 69), Size = new Size(220, 25), MaxLength = 100 };
            var passwordLabel = new Label { Text = "Password", AutoSize = true, Location = new Point(26, 109) };
            txtPassword = new TextBox { Location = new Point(110, 105), Size = new Size(220, 25), UseSystemPasswordChar = true, MaxLength = 256 };
            var signIn = new Button { Text = "Sign in", Location = new Point(110, 151), Size = new Size(100, 31) };
            var createAccount = new Button { Text = "Create account", Location = new Point(218, 151), Size = new Size(112, 31) };

            signIn.Click += SignIn;
            createAccount.Click += CreateAccount;
            Controls.AddRange(new Control[] { title, usernameLabel, txtUsername, passwordLabel, txtPassword, signIn, createAccount });
            AcceptButton = signIn;
        }

        private void SignIn(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            bool valid = false;
            try
            {
                if (username.Length > 0 && txtPassword.Text.Length > 0)
                    valid = repository.VerifyCredentials(username, txtPassword.Text);
            }
            catch (SqlException)
            {
                MessageBox.Show(this, "The sign-in service is unavailable. Check that the database is set up and try again.", "Sign-in unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (InvalidOperationException)
            {
                MessageBox.Show(this, "The sign-in service is not configured correctly. Contact the application administrator.", "Sign-in unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!valid)
            {
                try
                {
                    AppDataStore.AppendLog("WARN", "Failed login for username: " + (username.Length == 0 ? "(blank)" : username));
                }
                catch (UnauthorizedAccessException)
                {
                    MessageBox.Show(this, "Invalid username or password. The failed login could not be written to the local log.", "Sign-in failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                catch (IOException)
                {
                    MessageBox.Show(this, "Invalid username or password. The failed login could not be written to the local log.", "Sign-in failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(this, "Invalid username or password", "Sign-in failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            SignedInUserName = username;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void CreateAccount(object sender, EventArgs e)
        {
            using (var registration = new RegistrationForm(repository, txtUsername.Text.Trim()))
            {
                if (registration.ShowDialog(this) == DialogResult.OK)
                {
                    txtUsername.Text = registration.CreatedUserName;
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
        }
    }
}
