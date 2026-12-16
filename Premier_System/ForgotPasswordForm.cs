using System;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;

namespace Premier_System
{
    internal sealed class ForgotPasswordForm : Form
    {
        private readonly PasswordResetService service = new PasswordResetService();
        private readonly Label heading = new Label();
        private readonly Label description = new Label();
        private readonly Label status = new Label();
        private readonly TextBox email = new TextBox();
        private readonly TextBox code = new TextBox();
        private readonly TextBox password = new TextBox();
        private readonly TextBox confirm = new TextBox();
        private readonly Label emailCaption = Caption("Enter email address");
        private readonly Label codeCaption = Caption("Password reset code");
        private readonly Label passwordCaption = Caption("New password");
        private readonly Label confirmCaption = Caption("Re-enter new password");
        private readonly PremierButton primary = new PremierButton();
        private readonly LinkLabel back = new LinkLabel();
        private readonly LinkLabel resend = new LinkLabel();
        private readonly Timer resendTimer = new Timer();
        private int resendSeconds;
        private int step = 1;

        public ForgotPasswordForm()
        {
            Text = "Forgot password | Premier System"; ClientSize = new Size(480, 440);
            StartPosition = FormStartPosition.CenterParent; FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false; BackColor = Color.FromArgb(248, 250, 252);
            Font = new Font("Segoe UI", 9F); ForeColor = Color.FromArgb(15, 23, 42);
            var card = new Panel { BackColor = Color.White, Size = new Size(390, 360), Location = new Point(45, 38), BorderStyle = BorderStyle.None };
            Controls.Add(card);
            heading.SetBounds(28, 28, 330, 38); heading.Font = new Font("Segoe UI", 18F, FontStyle.Bold); heading.ForeColor = PremierTheme.Ink; card.Controls.Add(heading);
            description.SetBounds(28, 76, 330, 48); description.ForeColor = Color.FromArgb(88, 101, 121); card.Controls.Add(description);
            email.SetBounds(28, 157, 330, 34); email.MaxLength = 100;
            code.SetBounds(28, 157, 330, 34); code.MaxLength = 100;
            code.MaxLength = 6; code.Font = new Font("Segoe UI", 18F, FontStyle.Regular); code.TextAlign = HorizontalAlignment.Center;
            code.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; };
            password.SetBounds(28, 157, 330, 34); password.UseSystemPasswordChar = true; password.MaxLength = 200;
            confirm.SetBounds(28, 222, 330, 34); confirm.UseSystemPasswordChar = true; confirm.MaxLength = 200;
            emailCaption.SetBounds(28, 134, 330, 20); codeCaption.SetBounds(28, 134, 330, 20);
            passwordCaption.SetBounds(28, 134, 330, 20); confirmCaption.SetBounds(28, 199, 330, 20);
            card.Controls.AddRange(new Control[] { emailCaption, email, codeCaption, code, passwordCaption, password, confirmCaption, confirm });
            primary.SetBounds(28, 274, 330, 38); primary.FlatStyle = FlatStyle.Flat; primary.CornerRadius = 9;
            primary.FlatAppearance.BorderSize = 0; primary.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 98, 180);
            primary.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 108, 196);
            primary.BackColor = Color.FromArgb(0, 120, 212); primary.ForeColor = Color.White;
            primary.Font = new Font("Segoe UI", 10F, FontStyle.Bold); primary.Cursor = Cursors.Hand;
            primary.UseVisualStyleBackColor = false; primary.Click += Primary_Click; card.Controls.Add(primary);
            resend.Text = "Resend code"; resend.AutoSize = true; resend.LinkColor = Color.FromArgb(0, 90, 158); resend.SetBounds(28, 235, 110, 20); resend.LinkClicked += Resend_LinkClicked; card.Controls.Add(resend);
            back.Text = "Back to login"; back.AutoSize = true; back.LinkColor = Color.FromArgb(0, 90, 158); back.SetBounds(28, 324, 110, 20); back.LinkClicked += (s, e) => Close(); card.Controls.Add(back);
            status.SetBounds(28, 194, 330, 35); status.ForeColor = PremierTheme.Danger; card.Controls.Add(status);
            resendTimer.Interval = 1000; resendTimer.Tick += (s, e) => { resendSeconds--; UpdateResendText(); if (resendSeconds <= 0) resendTimer.Stop(); };
            ShowStep(1);
        }

        private static Label Caption(string text) { return new Label { Text = text, AutoSize = true }; }

        private void ShowStep(int value)
        {
            step = value; email.Visible = emailCaption.Visible = value == 1;
            code.Visible = codeCaption.Visible = value == 2;
            password.Visible = passwordCaption.Visible = confirm.Visible = confirmCaption.Visible = value == 3;
            heading.Text = value == 1 ? "Forgot your password?" : value == 2 ? "Password reset" : "Change your password";
            description.Text = value == 1 ? "Enter your account email and we’ll send a password reset code."
                : value == 2 ? "Enter the 6-digit code sent to " + email.Text + ". The code expires in 30 minutes."
                : "Enter and confirm a new password to finish resetting your account.";
            primary.Text = value == 1 ? "Request reset code" : value == 2 ? "Confirm code" : "Reset password";
            status.Text = string.Empty;
            status.Location = value == 1 ? new Point(28, 197) : value == 2 ? new Point(28, 197) : new Point(28, 257);
            resend.Visible = value == 2;
            if (value == 2) { resendSeconds = 60; UpdateResendText(); resendTimer.Start(); }
        }

        private void Primary_Click(object sender, EventArgs e)
        {
            try
            {
                if (step == 1)
                {
                    if (!IsValidEmail(email.Text.Trim())) { status.Text = "Enter a valid email address."; return; }
                    if (!service.SendCode(email.Text.Trim())) { status.Text = "No active account was found for that email address."; return; }
                    ShowStep(2); return;
                }
                if (step == 2)
                {
                    if (code.Text.Length != 6 || !service.VerifyCode(email.Text.Trim(), code.Text.Trim())) { status.Text = "The code is incorrect or expired. Check it and try again."; return; }
                    resendTimer.Stop();
                    ShowStep(3); return;
                }
                if (password.Text.Length < 10) { status.Text = "Use at least 10 characters for your password."; return; }
                if (password.Text != confirm.Text) { status.Text = "The passwords do not match."; return; }
                if (!service.Reset(email.Text.Trim(), code.Text.Trim(), password.Text)) { status.Text = "That code is invalid or expired. Request a new code."; return; }
                MessageBox.Show(this, "Your password has been changed.", "Password reset", MessageBoxButtons.OK, MessageBoxIcon.Information); Close();
            }
            catch (Exception ex) { status.Text = "Unable to continue: " + ex.Message; }
        }

        private void Resend_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (resendSeconds > 0) return;
            try
            {
                if (service.SendCode(email.Text.Trim())) { status.ForeColor = PremierTheme.Ink; status.Text = "A new code was sent. Previous codes are no longer valid."; resendSeconds = 60; UpdateResendText(); resendTimer.Start(); }
            }
            catch (Exception ex) { status.ForeColor = PremierTheme.Danger; status.Text = "Could not resend the code: " + ex.Message; }
        }

        private void UpdateResendText()
        {
            resend.Text = resendSeconds > 0 ? "Resend code in " + resendSeconds + "s" : "Resend code";
            resend.Enabled = resendSeconds <= 0;
        }

        private static bool IsValidEmail(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length > 100) return false;
            try { var address = new System.Net.Mail.MailAddress(value); return String.Equals(address.Address, value, StringComparison.OrdinalIgnoreCase); }
            catch (FormatException) { return false; } catch (ArgumentException) { return false; }
        }
    }
}
