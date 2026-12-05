using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Premier_System
{
    internal sealed class AddUserForm : Form
    {
        private readonly TextBox employeeNo = new TextBox();
        private readonly TextBox username = new TextBox();
        private readonly TextBox fullName = new TextBox();
        private readonly TextBox email = new TextBox();
        private readonly TextBox position = new TextBox();
        private readonly TextBox password = new TextBox();
        private readonly TextBox confirmPassword = new TextBox();
        private readonly ComboBox department = new ComboBox();
        private readonly ComboBox role = new ComboBox();
        private readonly Button create = new PremierButton();

        public AddUserForm()
        {
            UserSession.Require(UserSession.HasRole("Admin"));
            Text = "Add User";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            ClientSize = new Size(560, 600);
            BackColor = PremierTheme.Canvas;
            Font = new Font("Segoe UI", 9F);

            Controls.Add(new Label { Text = "Add user", Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = PremierTheme.Ink, Location = new Point(28, 20), Size = new Size(480, 36) });
            Field("Employee number *", employeeNo, 76, 30, 230);
            Field("Username *", username, 76, 280, 250);
            Field("Full name *", fullName, 142, 30, 500);
            Field("Email", email, 208, 30, 500);
            Field("Position title", position, 274, 30, 500);
            Field("Department *", department, 340, 30, 230);
            Field("Role *", role, 340, 280, 250);
            Field("Initial password *", password, 406, 30, 230);
            Field("Confirm password *", confirmPassword, 406, 280, 250);

            employeeNo.MaxLength = 30; username.MaxLength = 50; fullName.MaxLength = 150;
            email.MaxLength = 100; position.MaxLength = 100;
            password.UseSystemPasswordChar = confirmPassword.UseSystemPasswordChar = true;
            department.DropDownStyle = role.DropDownStyle = ComboBoxStyle.DropDownList;
            role.Items.AddRange(new object[] { "Requestor", "Department Head", "Staff In Charge", "Warehouse", "Purchasing", "Admin" });
            role.SelectedIndex = 0;
            Controls.Add(new Label { Text = "Use at least 8 characters for the initial password.",
                ForeColor = PremierTheme.Muted, Location = new Point(30, 474), Size = new Size(500, 22) });

            var cancel = new PremierButton { Text = "Cancel", DialogResult = DialogResult.Cancel,
                Location = new Point(278, 520), Size = new Size(112, 40) };
            create.Text = "Create User"; create.Location = new Point(404, 520); create.Size = new Size(126, 40);
            create.Click += Create_Click;
            Controls.Add(cancel); Controls.Add(create);
            AcceptButton = create; CancelButton = cancel;
            PremierTheme.ApplyPalette(this);
            Load += LoadDepartments;
        }

        private void Field(string caption, Control control, int top, int left, int width)
        {
            Controls.Add(new Label { Text = caption, Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = PremierTheme.Ink, Location = new Point(left, top), Size = new Size(width, 22) });
            control.Location = new Point(left, top + 25);
            control.Size = new Size(width, 28);
            Controls.Add(control);
        }

        private void LoadDepartments(object sender, EventArgs e)
        {
            try
            {
                using (var db = new premier_dbDataContext(Properties.Settings.Default.PremierDBConnectionString))
                {
                    var active = db.Usp_departments_get(null, true).Where(x => x.Is_active == true)
                        .OrderBy(x => x.Department_name).ToList();
                    department.DisplayMember = "Department_name";
                    department.ValueMember = "Department_id";
                    department.DataSource = active;
                    if (active.Count == 0)
                    {
                        create.Enabled = false;
                        MessageBox.Show(this, "Add an active department before creating a user.", "No departments",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Unable to load departments.\n\n" + ex.Message, "Add User",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
            }
        }

        private void Create_Click(object sender, EventArgs e)
        {
            if (!UserSession.HasRole("Admin")) return;
            string pass = password.Text;
            if (String.IsNullOrWhiteSpace(employeeNo.Text) || String.IsNullOrWhiteSpace(username.Text) ||
                String.IsNullOrWhiteSpace(fullName.Text) || department.SelectedValue == null || role.SelectedItem == null)
            {
                MessageBox.Show(this, "Fill in all required fields.", "Missing details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (pass.Length < 8)
            {
                MessageBox.Show(this, "Use at least 8 characters for the initial password.", "Password too short", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                password.Focus(); return;
            }
            if (!String.Equals(pass, confirmPassword.Text, StringComparison.Ordinal))
            {
                MessageBox.Show(this, "The passwords do not match.", "Check password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                confirmPassword.Focus(); return;
            }

            create.Enabled = false;
            try
            {
                using (var db = new premier_dbDataContext(Properties.Settings.Default.PremierDBConnectionString))
                    db.Usp_users_insert(employeeNo.Text.Trim(), username.Text.Trim(), PasswordHasher.Hash(pass),
                        fullName.Text.Trim(), String.IsNullOrWhiteSpace(email.Text) ? null : email.Text.Trim(),
                        Convert.ToInt32(department.SelectedValue), String.IsNullOrWhiteSpace(position.Text) ? null : position.Text.Trim(),
                        Convert.ToString(role.SelectedItem)).ToList();
                MessageBox.Show(this, "The user account was created.", "User added", MessageBoxButtons.OK, MessageBoxIcon.Information);
                password.Clear(); confirmPassword.Clear();
                DialogResult = DialogResult.OK; Close();
            }
            catch (SqlException ex)
            {
                string message = ex.Number == 2601 || ex.Number == 2627
                    ? "That employee number or username is already in use."
                    : "Unable to create the account.\n\n" + ex.Message;
                MessageBox.Show(this, message, "Could not add user", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally { if (!IsDisposed) create.Enabled = true; }
        }
    }
}
