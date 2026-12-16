using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Week3_IT_Elective
{
    internal sealed class RegistrationForm : Form
    {
        private readonly AuthRepository repository;
        private readonly TextBox txtUsername;
        private readonly TextBox txtPassword;
        private readonly TextBox txtConfirmPassword;

        internal string CreatedUserName { get; private set; }

        internal RegistrationForm(AuthRepository repository, string suggestedUsername)
        {
            this.repository = repository;
            Text = "Create account";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(390, 240);
            Font = new Font("Segoe UI", 9F);

            var usernameLabel = new Label { Text = "Username", AutoSize = true, Location = new Point(26, 31) };
            txtUsername = new TextBox { Location = new Point(158, 27), Size = new Size(205, 25), MaxLength = 100, Text = suggestedUsername };
            var passwordLabel = new Label { Text = "Password (12+ characters)", AutoSize = true, Location = new Point(26, 72) };
            txtPassword = new TextBox { Location = new Point(158, 68), Size = new Size(205, 25), UseSystemPasswordChar = true, MaxLength = 256 };
            var confirmLabel = new Label { Text = "Confirm password", AutoSize = true, Location = new Point(26, 113) };
            txtConfirmPassword = new TextBox { Location = new Point(158, 109), Size = new Size(205, 25), UseSystemPasswordChar = true, MaxLength = 256 };
            var create = new Button { Text = "Create account", Location = new Point(158, 163), Size = new Size(125, 31) };
            var cancel = new Button { Text = "Cancel", Location = new Point(292, 163), Size = new Size(71, 31), DialogResult = DialogResult.Cancel };
            create.Click += Create;
            Controls.AddRange(new Control[] { usernameLabel, txtUsername, passwordLabel, txtPassword, confirmLabel, txtConfirmPassword, create, cancel });
            AcceptButton = create;
            CancelButton = cancel;
        }

        private void Create(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            if (username.Length == 0)
            {
                MessageBox.Show(this, "Enter a username.", "Username required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtUsername.Focus();
                return;
            }
            if (txtPassword.Text.Length < 12)
            {
                MessageBox.Show(this, "Choose a password with at least 12 characters.", "Password too short", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtPassword.Focus();
                return;
            }
            if (!string.Equals(txtPassword.Text, txtConfirmPassword.Text, StringComparison.Ordinal))
            {
                MessageBox.Show(this, "The passwords do not match.", "Check password", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtConfirmPassword.Clear();
                txtConfirmPassword.Focus();
                return;
            }

            try
            {
                repository.CreateUser(username, txtPassword.Text);
            }
            catch (SqlException ex)
            {
                string message = ex.Number == 2601 || ex.Number == 2627
                    ? "That username is already in use. Choose another username."
                    : "The account could not be created. Check that the database is set up and try again.";
                MessageBox.Show(this, message, "Account creation failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (InvalidOperationException)
            {
                MessageBox.Show(this, "The account service is not configured correctly. Contact the application administrator.", "Account creation failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CreatedUserName = username;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
