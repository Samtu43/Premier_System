using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Premier_System
{
    internal sealed class EditUserForm : Form
    {
        private readonly int userId;
        private readonly TextBox firstName = new TextBox();
        private readonly TextBox middleName = new TextBox();
        private readonly TextBox lastName = new TextBox();
        private readonly TextBox email = new TextBox();
        private readonly TextBox position = new TextBox();
        private readonly ComboBox department = new ComboBox();
        private readonly ComboBox role = new ComboBox();
        private readonly CheckBox active = new CheckBox();
        private readonly Button save = new PremierButton();

        public EditUserForm(int id)
        {
            UserSession.Require(UserSession.HasRole("Admin"));
            userId = id;
            Text = "Edit User";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            ClientSize = new Size(560, 520);
            BackColor = PremierTheme.Canvas;
            Font = new Font("Segoe UI", 9F);

            Controls.Add(new Label { Text = "Edit user", Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = PremierTheme.Ink, Location = new Point(28, 20), Size = new Size(480, 36) });
            Field("First name *", firstName, 76, 30, 230);
            Field("Last name *", lastName, 76, 280, 250);
            Field("Middle name", middleName, 142, 30, 230);
            Field("Email", email, 142, 280, 250);
            Field("Position title", position, 208, 30, 500);
            Field("Department *", department, 274, 30, 230);
            Field("Role *", role, 274, 280, 250);

            firstName.MaxLength = lastName.MaxLength = 70;
            middleName.MaxLength = 70;
            email.MaxLength = 100;
            position.MaxLength = 100;
            department.DropDownStyle = role.DropDownStyle = ComboBoxStyle.DropDownList;
            role.Items.AddRange(new object[] { "Requestor", "Department Head", "Staff In Charge", "Warehouse", "Purchasing", "Admin" });
            active.Text = "Account active";
            active.Location = new Point(30, 350);
            active.Size = new Size(180, 26);
            Controls.Add(active);

            var cancel = new PremierButton { Text = "Cancel", DialogResult = DialogResult.Cancel,
                Location = new Point(278, 420), Size = new Size(112, 40) };
            save.Text = "Save Changes";
            save.Location = new Point(404, 420);
            save.Size = new Size(126, 40);
            save.Click += Save_Click;
            Controls.Add(cancel);
            Controls.Add(save);
            AcceptButton = save;
            CancelButton = cancel;
            PremierTheme.ApplyPalette(this);
            Load += LoadUser;
        }

        private void Field(string caption, Control control, int top, int left, int width)
        {
            Controls.Add(new Label { Text = caption, Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = PremierTheme.Ink, Location = new Point(left, top), Size = new Size(width, 22) });
            control.Location = new Point(left, top + 25);
            control.Size = new Size(width, 28);
            Controls.Add(control);
        }

        private void LoadUser(object sender, EventArgs e)
        {
            try
            {
                using (var db = new premier_dbDataContext(Properties.Settings.Default.PremierDBConnectionString))
                {
                    var user = db.Usp_users_get(userId, null, null).SingleOrDefault();
                    if (user == null) { MessageBox.Show(this, "User not found.", "Edit User", MessageBoxButtons.OK, MessageBoxIcon.Warning); Close(); return; }

                    var departments = db.Usp_departments_get(null, null).OrderBy(item => item.Department_name).ToList();
                    department.DisplayMember = "Department_name";
                    department.ValueMember = "Department_id";
                    department.DataSource = departments;
                    department.SelectedValue = user.Department_id;
                    role.SelectedItem = role.Items.Cast<string>().FirstOrDefault(item => item == user.Role);

                    string[] nameParts = (user.Full_name ?? String.Empty).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    firstName.Text = nameParts.FirstOrDefault() ?? String.Empty;
                    lastName.Text = nameParts.Length > 1 ? nameParts[nameParts.Length - 1] : String.Empty;
                    middleName.Text = nameParts.Length > 2 ? String.Join(" ", nameParts.Skip(1).Take(nameParts.Length - 2)) : String.Empty;
                    email.Text = user.Email ?? String.Empty;
                    position.Text = user.Position_title ?? String.Empty;
                    active.Checked = user.Is_active == true;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Unable to load user details.\n\n" + ex.Message, "Edit User",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
            }
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (!UserSession.HasRole("Admin")) return;
            string first = firstName.Text.Trim();
            string middle = middleName.Text.Trim();
            string last = lastName.Text.Trim();
            string full = String.Join(" ", new[] { first, middle, last }.Where(part => part.Length > 0));
            if (first.Length == 0 || last.Length == 0 || full.Length > 150 || department.SelectedValue == null || role.SelectedItem == null)
            {
                MessageBox.Show(this, "Enter a first name, last name, department, and role. The combined name must be 150 characters or fewer.",
                    "Missing details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (UserSession.Current != null && userId == UserSession.Current.UserId &&
                (!active.Checked || Convert.ToString(role.SelectedItem) != "Admin"))
            {
                MessageBox.Show(this, "You cannot deactivate your own account or remove your Admin role.",
                    "Keep an Admin account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            save.Enabled = false;
            try
            {
                using (var db = new premier_dbDataContext(Properties.Settings.Default.PremierDBConnectionString))
                    db.Usp_users_update(userId, full, String.IsNullOrWhiteSpace(email.Text) ? null : email.Text.Trim(),
                        Convert.ToInt32(department.SelectedValue), String.IsNullOrWhiteSpace(position.Text) ? null : position.Text.Trim(),
                        Convert.ToString(role.SelectedItem), active.Checked, null);
                MessageBox.Show(this, "User details updated.", "User updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Unable to update the user.\n\n" + ex.Message, "Edit User",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally { if (!IsDisposed) save.Enabled = true; }
        }
    }
}
