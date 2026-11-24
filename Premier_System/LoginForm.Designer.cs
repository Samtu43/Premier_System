namespace Premier_System
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel cardPanel;
        private System.Windows.Forms.PictureBox logoPicture;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.Label usernameLabel;
        private System.Windows.Forms.TextBox usernameBox;
        private System.Windows.Forms.Label passwordLabel;
        private System.Windows.Forms.TextBox passwordBox;
        private System.Windows.Forms.CheckBox showPasswordCheckBox;
        private System.Windows.Forms.Label messageLabel;
        private System.Windows.Forms.Button loginButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.logoPicture = new System.Windows.Forms.PictureBox();
            this.cardPanel = new System.Windows.Forms.Panel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.usernameLabel = new System.Windows.Forms.Label();
            this.usernameBox = new System.Windows.Forms.TextBox();
            this.passwordLabel = new System.Windows.Forms.Label();
            this.passwordBox = new System.Windows.Forms.TextBox();
            this.showPasswordCheckBox = new System.Windows.Forms.CheckBox();
            this.messageLabel = new System.Windows.Forms.Label();
            this.loginButton = new Premier_System.PremierButton();
            this.cardPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // cardPanel
            // 
            this.cardPanel.BackColor = System.Drawing.Color.White;
            this.cardPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardPanel.Controls.Add(this.logoPicture);
            this.cardPanel.Controls.Add(this.titleLabel);
            this.cardPanel.Controls.Add(this.subtitleLabel);
            this.cardPanel.Controls.Add(this.usernameLabel);
            this.cardPanel.Controls.Add(this.usernameBox);
            this.cardPanel.Controls.Add(this.passwordLabel);
            this.cardPanel.Controls.Add(this.passwordBox);
            this.cardPanel.Controls.Add(this.showPasswordCheckBox);
            this.cardPanel.Controls.Add(this.messageLabel);
            this.cardPanel.Controls.Add(this.loginButton);
            // Match LayoutLoginCard() for the Designer's 480x480 client surface.
            this.cardPanel.Location = new System.Drawing.Point(60, 24);
            this.cardPanel.Name = "cardPanel";
            this.cardPanel.Size = new System.Drawing.Size(360, 500);
            this.cardPanel.TabIndex = 0;
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.titleLabel.Location = new System.Drawing.Point(28, 110);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(222, 38);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Premier System";
            // 
            // subtitleLabel
            // 
            this.subtitleLabel.AutoSize = true;
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.subtitleLabel.Location = new System.Drawing.Point(31, 151);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.Size = new System.Drawing.Size(195, 15);
            this.subtitleLabel.TabIndex = 1;
            this.subtitleLabel.Text = "Sign in with your company account";
            // 
            // usernameLabel
            // 
            this.usernameLabel.AutoSize = true;
            this.usernameLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.usernameLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.usernameLabel.Location = new System.Drawing.Point(31, 192);
            this.usernameLabel.Name = "usernameLabel";
            this.usernameLabel.Size = new System.Drawing.Size(64, 15);
            this.usernameLabel.TabIndex = 2;
            this.usernameLabel.Text = "Username";
            // 
            // usernameBox
            // 
            this.usernameBox.Location = new System.Drawing.Point(31, 215);
            this.usernameBox.MaxLength = 50;
            this.usernameBox.Name = "usernameBox";
            this.usernameBox.Size = new System.Drawing.Size(298, 23);
            this.usernameBox.TabIndex = 3;
            // 
            // passwordLabel
            // 
            this.passwordLabel.AutoSize = true;
            this.passwordLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.passwordLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.passwordLabel.Location = new System.Drawing.Point(31, 256);
            this.passwordLabel.Name = "passwordLabel";
            this.passwordLabel.Size = new System.Drawing.Size(59, 15);
            this.passwordLabel.TabIndex = 4;
            this.passwordLabel.Text = "Password";
            // 
            // passwordBox
            // 
            this.passwordBox.Location = new System.Drawing.Point(31, 279);
            this.passwordBox.MaxLength = 200;
            this.passwordBox.Name = "passwordBox";
            this.passwordBox.Size = new System.Drawing.Size(298, 23);
            this.passwordBox.TabIndex = 5;
            this.passwordBox.UseSystemPasswordChar = true;
            this.passwordBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.passwordBox_KeyDown);
            // 
            // showPasswordCheckBox
            // 
            this.showPasswordCheckBox.AutoSize = true;
            this.showPasswordCheckBox.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.showPasswordCheckBox.Location = new System.Drawing.Point(31, 319);
            this.showPasswordCheckBox.Name = "showPasswordCheckBox";
            this.showPasswordCheckBox.Size = new System.Drawing.Size(108, 19);
            this.showPasswordCheckBox.TabIndex = 6;
            this.showPasswordCheckBox.Text = "Show password";
            this.showPasswordCheckBox.UseVisualStyleBackColor = true;
            this.showPasswordCheckBox.CheckedChanged += new System.EventHandler(this.showPasswordCheckBox_CheckedChanged);
            // 
            // messageLabel
            // 
            this.messageLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.messageLabel.Location = new System.Drawing.Point(31, 346);
            this.messageLabel.Name = "messageLabel";
            this.messageLabel.Size = new System.Drawing.Size(298, 35);
            this.messageLabel.TabIndex = 7;
            this.messageLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // loginButton
            // 
            this.loginButton.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.loginButton.FlatAppearance.BorderSize = 0;
            this.loginButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.loginButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.loginButton.ForeColor = System.Drawing.Color.White;
            this.loginButton.Location = new System.Drawing.Point(31, 401);
            this.loginButton.Name = "loginButton";
            this.loginButton.Size = new System.Drawing.Size(298, 38);
            this.loginButton.TabIndex = 8;
            this.loginButton.Text = "Sign in";
            this.loginButton.UseVisualStyleBackColor = false;
            this.loginButton.Click += new System.EventHandler(this.loginButton_Click);
            // 
            // LoginForm
            // 
            this.AcceptButton = this.loginButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(480, 548);
            this.Controls.Add(this.cardPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sign in | Premier System";
            this.cardPanel.ResumeLayout(false);
            this.cardPanel.PerformLayout();
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
this.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.loginButton.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.loginButton.ForeColor = System.Drawing.Color.White;
this.loginButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.loginButton.UseVisualStyleBackColor = false;
this.loginButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.loginButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.loginButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.usernameBox.BackColor = System.Drawing.Color.White;
this.usernameBox.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.passwordBox.BackColor = System.Drawing.Color.White;
this.passwordBox.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.logoPicture.Name = "logoPicture";
            this.logoPicture.Location = new System.Drawing.Point(74, 16);
            this.logoPicture.Size = new System.Drawing.Size(210, 88);
            this.logoPicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logoPicture.Image = global::Premier_System.Properties.Resources.PremierLogo;
            this.logoPicture.TabStop = false;
            this.cardPanel.BackColor = System.Drawing.Color.White;
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(88, 101, 121);
            this.ResumeLayout(false);

        }
    }
}
