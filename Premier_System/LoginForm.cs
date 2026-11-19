using System;
using System.Drawing;
using System.Windows.Forms;

namespace Premier_System
{
    internal sealed partial class LoginForm : Form
    {
        private readonly AuthenticationService authentication = new AuthenticationService();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void passwordBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SignIn();
            }
        }

        private void showPasswordCheckBox_CheckedChanged(object sender, System.EventArgs e)
        {
            passwordBox.UseSystemPasswordChar = !showPasswordCheckBox.Checked;
        }

        private void loginButton_Click(object sender, System.EventArgs e)
        {
            SignIn();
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
