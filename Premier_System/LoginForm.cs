using System;
using System.Drawing;
using System.Windows.Forms;

namespace Premier_System
{
    internal sealed class LoginForm : Form
    {
        private readonly AuthenticationService authentication = new AuthenticationService();
        private readonly TextBox usernameBox;
        private readonly TextBox passwordBox;
        private readonly Label messageLabel;
        private readonly Button loginButton;

        public LoginForm()
        {
            Text = "Sign in | Premier System";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(430, 430);
            BackColor = Color.FromArgb(251, 244, 238);
            Font = new Font("Segoe UI", 9F);

            var card = new Panel { BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            card.SetBounds(35, 28, 360, 374);
            Controls.Add(card);

            var title = new Label { Text = "Premier System", Font = new Font("Segoe UI", 21F, FontStyle.Bold),
                ForeColor = Color.FromArgb(43, 53, 61), AutoSize = true };
            title.SetBounds(28, 25, 310, 42);
            card.Controls.Add(title);
            var subtitle = new Label { Text = "Sign in with your company account", ForeColor = Color.FromArgb(90, 100, 108), AutoSize = true };
            subtitle.SetBounds(31, 72, 300, 24);
            card.Controls.Add(subtitle);

            AddLabel(card, "Username", 31, 116);
            usernameBox = new TextBox { MaxLength = 50 };
            usernameBox.SetBounds(31, 140, 298, 32);
            card.Controls.Add(usernameBox);
            AddLabel(card, "Password", 31, 190);
            passwordBox = new TextBox { UseSystemPasswordChar = true, MaxLength = 200 };
            passwordBox.SetBounds(31, 214, 298, 32);
            passwordBox.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; SignIn(); } };
            card.Controls.Add(passwordBox);

            var showPassword = new CheckBox { Text = "Show password", AutoSize = true, ForeColor = Color.FromArgb(83, 93, 100) };
            showPassword.SetBounds(31, 253, 150, 24);
            showPassword.CheckedChanged += (s, e) => passwordBox.UseSystemPasswordChar = !showPassword.Checked;
            card.Controls.Add(showPassword);

            messageLabel = new Label { ForeColor = Color.Firebrick, AutoSize = false, TextAlign = ContentAlignment.MiddleLeft };
            messageLabel.SetBounds(31, 282, 298, 35);
            card.Controls.Add(messageLabel);
            loginButton = new Button { Text = "Sign in", BackColor = Color.FromArgb(43, 83, 125), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            loginButton.FlatAppearance.BorderSize = 0;
            loginButton.SetBounds(31, 326, 298, 38);
            loginButton.Click += (s, e) => SignIn();
            card.Controls.Add(loginButton);
            AcceptButton = loginButton;
        }

        private static void AddLabel(Control parent, string text, int x, int y)
        {
            var label = new Label { Text = text, AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(83, 93, 100) };
            label.SetBounds(x, y, 200, 22);
            parent.Controls.Add(label);
        }

        private void SignIn()
        {
            if (String.IsNullOrWhiteSpace(usernameBox.Text) || String.IsNullOrEmpty(passwordBox.Text))
            {
                messageLabel.Text = "Enter both your username and password.";
                return;
            }
            loginButton.Enabled = false;
            messageLabel.ForeColor = Color.FromArgb(83, 93, 100);
            messageLabel.Text = "Checking your account…";
            UseWaitCursor = true;
            try
            {
                var user = authentication.Authenticate(usernameBox.Text, passwordBox.Text);
                if (user == null)
                {
                    passwordBox.Clear();
                    messageLabel.ForeColor = Color.Firebrick;
                    messageLabel.Text = "Username or password is incorrect, or the account is inactive.";
                    passwordBox.Focus();
                    return;
                }
                UserSession.Start(user);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                messageLabel.ForeColor = Color.Firebrick;
                messageLabel.Text = "Could not connect to the Premier database.";
                MessageBox.Show(this, ex.Message, "Sign in failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UseWaitCursor = false;
                loginButton.Enabled = true;
            }
        }
    }
}
