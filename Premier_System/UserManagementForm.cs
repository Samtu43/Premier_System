using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Premier_System
{
    internal sealed class UserManagementForm : Form
    {
        private readonly DataGridView usersGrid = new DataGridView();
        private readonly Label statusLabel = new Label();
        private readonly ComboBox departmentFilter = new ComboBox();
        private readonly Button editButton = new PremierButton();
        private List<Usp_users_getResult> allUsers = new List<Usp_users_getResult>();

        private sealed class DepartmentOption
        {
            public int? Id { get; set; }
            public string Name { get; set; }
            public override string ToString() { return Name; }
        }

        public UserManagementForm()
        {
            UserSession.Require(UserSession.HasRole("Admin"));
            Text = "Users";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(760, 480);
            Size = new Size(980, 620);
            BackColor = PremierTheme.Canvas;
            Font = new Font("Segoe UI", 9F);

            var title = new Label
            {
                Text = "Users",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = PremierTheme.Ink,
                Location = new Point(24, 18),
                Size = new Size(500, 36),
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };
            var addButton = new PremierButton
            {
                Text = "Add User",
                BackColor = PremierTheme.Accent,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(820, 20),
                Size = new Size(124, 38),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                UseVisualStyleBackColor = false
            };
            addButton.FlatAppearance.BorderSize = 0;
            addButton.Click += AddUser_Click;

            editButton.Text = "Edit User";
            editButton.BackColor = PremierTheme.Surface;
            editButton.ForeColor = PremierTheme.Ink;
            editButton.FlatStyle = FlatStyle.Flat;
            editButton.FlatAppearance.BorderColor = PremierTheme.Border;
            editButton.Location = new Point(680, 20);
            editButton.Size = new Size(124, 38);
            editButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            editButton.Enabled = false;
            editButton.Click += EditUser_Click;

            var departmentLabel = new Label
            {
                Text = "Department:",
                ForeColor = PremierTheme.Ink,
                Location = new Point(26, 67),
                Size = new Size(90, 24)
            };
            departmentFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            departmentFilter.Location = new Point(116, 63);
            departmentFilter.Size = new Size(250, 28);
            departmentFilter.SelectedIndexChanged += (s, e) => ApplyDepartmentFilter();
            statusLabel.ForeColor = PremierTheme.Muted;
            statusLabel.Location = new Point(382, 67);
            statusLabel.Size = new Size(300, 24);
            statusLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            usersGrid.Location = new Point(24, 96);
            usersGrid.Size = new Size(920, 455);
            usersGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            usersGrid.ReadOnly = true;
            usersGrid.AllowUserToAddRows = false;
            usersGrid.AllowUserToDeleteRows = false;
            usersGrid.AllowUserToResizeRows = false;
            usersGrid.AutoGenerateColumns = false;
            usersGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            usersGrid.BackgroundColor = Color.White;
            usersGrid.BorderStyle = BorderStyle.None;
            usersGrid.RowHeadersVisible = false;
            usersGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            usersGrid.SelectionChanged += (s, e) => editButton.Enabled = usersGrid.SelectedRows.Count == 1;
            usersGrid.CellContentClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && usersGrid.Columns[e.ColumnIndex].Name == "EditAction")
                {
                    usersGrid.ClearSelection();
                    usersGrid.Rows[e.RowIndex].Selected = true;
                    EditUser_Click(s, EventArgs.Empty);
                }
            };
            var userIdColumn = Column("", "User_id", 0.1F);
            userIdColumn.Visible = false;
            usersGrid.Columns.Add(userIdColumn);
            usersGrid.Columns.Add(Column("Full name", "Full_name", 1.5F));
            usersGrid.Columns.Add(Column("Username", "Username", 1F));
            usersGrid.Columns.Add(Column("Employee number", "Employee_no", 1F));
            usersGrid.Columns.Add(Column("Department", "Department_name", 1.2F));
            usersGrid.Columns.Add(Column("Role", "Role", 1F));
            usersGrid.Columns.Add(Column("Email", "Email", 1.4F));
            usersGrid.Columns.Add(Column("Status", "User_status", 0.8F));
            usersGrid.Columns.Add(GridActionIcon.CreateEditColumn());
            usersGrid.Columns["EditAction"].DisplayIndex = 0;

            Controls.Add(title);
            Controls.Add(editButton);
            Controls.Add(addButton);
            Controls.Add(departmentLabel);
            Controls.Add(departmentFilter);
            Controls.Add(statusLabel);
            Controls.Add(usersGrid);
            PremierTheme.ApplyPalette(this);
            Load += (s, e) => { LoadDepartments(); LoadUsers(); };
        }

        private static DataGridViewTextBoxColumn Column(string title, string property, float weight)
        {
            return new DataGridViewTextBoxColumn
            {
                HeaderText = title,
                DataPropertyName = property,
                Name = property,
                FillWeight = weight,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.Automatic
            };
        }

        private void LoadUsers()
        {
            if (!UserSession.HasRole("Admin")) return;
            try
            {
                using (var db = new premier_dbDataContext(Properties.Settings.Default.PremierDBConnectionString))
                {
                    allUsers = db.Usp_users_get(null, null, null)
                        .OrderBy(user => user.Full_name).ToList();
                    ApplyDepartmentFilter();
                }
            }
            catch (SqlException ex)
            {
                statusLabel.Text = "Could not load users.";
                MessageBox.Show(this, "Unable to load users.\n\n" + ex.Message, "Users",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadDepartments()
        {
            try
            {
                using (var db = new premier_dbDataContext(Properties.Settings.Default.PremierDBConnectionString))
                {
                    var options = new List<DepartmentOption>
                    {
                        new DepartmentOption { Id = null, Name = "All departments" }
                    };
                    options.AddRange(db.Usp_departments_get(null, null)
                        .OrderBy(item => item.Department_name)
                        .Select(item => new DepartmentOption { Id = item.Department_id, Name = item.Department_name }));
                    departmentFilter.DataSource = options;
                    departmentFilter.DisplayMember = "Name";
                }
            }
            catch (SqlException ex)
            {
                statusLabel.Text = "Could not load departments.";
                MessageBox.Show(this, "Unable to load departments.\n\n" + ex.Message, "Users",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ApplyDepartmentFilter()
        {
            var selected = departmentFilter.SelectedItem as DepartmentOption;
            var filtered = selected == null || !selected.Id.HasValue
                ? allUsers
                : allUsers.Where(user => user.Department_id == selected.Id).ToList();
            usersGrid.DataSource = filtered.Select(user => new
            {
                user.User_id,
                user.Full_name,
                user.Username,
                user.Employee_no,
                user.Department_name,
                user.Role,
                user.Email,
                User_status = user.Is_active == true ? "Active" : "Inactive"
            }).ToList();
            statusLabel.Text = filtered.Count + (filtered.Count == 1 ? " user" : " users");
        }

        private void AddUser_Click(object sender, EventArgs e)
        {
            if (!UserSession.HasRole("Admin")) return;
            using (var form = new AddUserForm())
                if (form.ShowDialog(this) == DialogResult.OK) LoadUsers();
        }

        private void EditUser_Click(object sender, EventArgs e)
        {
            if (!UserSession.HasRole("Admin") || usersGrid.SelectedRows.Count != 1) return;
            var userId = Convert.ToInt32(usersGrid.SelectedRows[0].Cells["User_id"].Value);
            using (var form = new EditUserForm(userId))
                if (form.ShowDialog(this) == DialogResult.OK) LoadUsers();
        }
    }
}
