using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Premier_System
{
    internal sealed partial class LoginForm : Form
    {
        private readonly AuthenticationService authentication = new AuthenticationService();

        public LoginForm()
        {
            InitializeComponent();
            PremierTheme.Apply(this);
            PremierTheme.Round(cardPanel, 12);
            subtitleLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            Resize += (sender, e) => LayoutLoginCard();
            LayoutLoginCard();
            loginButton.Resize += (sender, e) => SetRoundedRegion(loginButton);
            SetRoundedRegion(loginButton);
        }

        private void LayoutLoginCard()
        {
            if (cardPanel == null) return;

            cardPanel.Location = new Point(
                Math.Max(0, (ClientSize.Width - cardPanel.Width) / 2),
                Math.Max(0, (ClientSize.Height - cardPanel.Height) / 2));

            var contentWidth = Math.Max(0, cardPanel.ClientSize.Width - 62);
            usernameBox.Width = contentWidth;
            passwordBox.Width = contentWidth;
            messageLabel.Width = contentWidth;
            loginButton.Width = contentWidth;
        }

        private static void SetRoundedRegion(Control control)
        {
            if (control.Width < 2 || control.Height < 2) return;
            const int diameter = 12;
            using (var path = new GraphicsPath())
            {
                var bounds = new Rectangle(0, 0, control.Width, control.Height);
                path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
                path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
                path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
                path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();
                var oldRegion = control.Region;
                control.Region = new Region(path);
                if (oldRegion != null) oldRegion.Dispose();
            }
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

        private void forgotPasswordLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (var form = new ForgotPasswordForm()) form.ShowDialog(this);
        }

        private void SignIn()
        {
            if (String.IsNullOrWhiteSpace(usernameBox.Text) || String.IsNullOrEmpty(passwordBox.Text))
            {
                messageLabel.Text = "Enter both your username and password.";
                return;
            }
            loginButton.Enabled = false;
            messageLabel.ForeColor = PremierTheme.Ink;
            messageLabel.Text = "Checking your account...";
            UseWaitCursor = true;
            try
            {
                var user = authentication.Authenticate(usernameBox.Text, passwordBox.Text);
                if (user == null)
                {
                    passwordBox.Clear();
                    messageLabel.ForeColor = PremierTheme.Danger;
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
                messageLabel.ForeColor = PremierTheme.Danger;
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
