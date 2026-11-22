
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Premier_System
{
    public partial class MainDashboard : Form
    {
        public event EventHandler LogoutRequested;
        private Button activeNavigationButton;

        public MainDashboard()
        {
            InitializeComponent();
            WindowState = FormWindowState.Maximized;
            ConfigureBrandPanel();
            AddSessionControls();
            ApplyRoleAccess();
            ConfigureNavigationButtons();
            ShowPage(new DashboardOverview(), btnDashboard);
        }

        private void ConfigureBrandPanel()
        {
            panelBrand.Height = 132;
            var logoPlaceholder = new Panel
            {
                Name = "companyLogoPlaceholder",
                Bounds = new Rectangle(24, 12, 152, 76),
                BackColor = Color.FromArgb(53, 65, 74),
                BorderStyle = BorderStyle.FixedSingle
            };
            logoPlaceholder.Controls.Add(new Label
            {
                Text = "COMPANY LOGO\r\nPlace logo here",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(205, 213, 216),
                Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Italic)
            });
            panelBrand.Controls.Clear();
            panelBrand.Controls.Add(logoPlaceholder);
            lblBrand.AutoSize = false;
            lblBrand.Location = new Point(8, 98);
            lblBrand.Size = new Size(184, 25);
            lblBrand.Text = "Premier Airconditioning";
            lblBrand.TextAlign = ContentAlignment.MiddleCenter;
            panelBrand.Controls.Add(lblBrand);
            btnDashboard.Location = new Point(12, 142);
            btnRequisition.Location = new Point(12, 190);
            btnInventory.Location = new Point(12, 238);
            btnPurchasing.Location = new Point(12, 286);
            btnDelivery.Location = new Point(12, 334);
        }

        private void ApplyRoleAccess()
        {
            var role = UserSession.Current == null ? String.Empty : UserSession.Current.Role;
            var admin = role == "Admin";
            btnInventory.Visible = admin || role == "Warehouse";
            btnPurchasing.Visible = admin || role == "Purchasing";
            btnDelivery.Visible = admin || role == "Warehouse";
        }

        private void AddSessionControls()
        {
            var user = UserSession.Current;
            var identity = new Label
            {
                AutoSize = false,
                ForeColor = Color.White,
                Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold),
                Text = user == null ? String.Empty : user.FullName + "\r\n" + user.Role,
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            identity.SetBounds(12, panelSidebar.Height - 86, 176, 42);
            var logout = new Button
            {
                Text = "Sign out",
                BackColor = Color.FromArgb(58, 72, 82),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            logout.FlatAppearance.BorderSize = 0;
            logout.SetBounds(12, panelSidebar.Height - 40, 176, 32);
            logout.Click += (s, e) =>
            {
                // Hide the signed-in user's dashboard before the login dialog is
                // opened by the application context after this form closes.
                Hide();
                UserSession.Clear();
                var handler = LogoutRequested;
                if (handler != null) handler(this, EventArgs.Empty);
                Close();
            };
            panelSidebar.Controls.Add(identity);
            panelSidebar.Controls.Add(logout);
        }

        private void ConfigureNavigationButtons()
        {
            foreach (var button in new[] { btnDashboard, btnRequisition, btnInventory, btnPurchasing, btnDelivery })
            {
                button.Padding = new Padding(14, 0, 8, 0);
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(58, 72, 82);
                button.FlatAppearance.MouseDownBackColor = Color.FromArgb(72, 89, 100);
                button.BackColor = Color.FromArgb(43, 53, 61);
                button.ForeColor = Color.White;
                button.Cursor = Cursors.Hand;
            }
        }

        private void ShowPage(UserControl page, Button navigationButton)
        {
            pnlContent.Controls.Clear();
            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
            page.BringToFront();
            if (activeNavigationButton != null)
            {
                activeNavigationButton.BackColor = Color.FromArgb(43, 53, 61);
                activeNavigationButton.ForeColor = Color.White;
                activeNavigationButton.FlatAppearance.BorderSize = 0;
            }
            activeNavigationButton = navigationButton;
            activeNavigationButton.BackColor = Color.FromArgb(78, 101, 120);
            activeNavigationButton.ForeColor = Color.White;
            activeNavigationButton.FlatAppearance.BorderSize = 0;
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowPage(new DashboardOverview(), btnDashboard);
        }

        private void btnRequisition_Click(object sender, EventArgs e)
        {
            ShowPage(new RequisitionDashboard(), btnRequisition);
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            ShowPage(new InventoryControl(), btnInventory);
        }

        private void btnPurchasing_Click(object sender, EventArgs e)
        {
            ShowPage(new PurchasingControl(), btnPurchasing);
        }

        private void btnDelivery_Click(object sender, EventArgs e)
        {
            ShowPage(new DeliveryControl(), btnDelivery);
        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {
        }
    }

    internal sealed class DashboardOverview : UserControl
    {
        private readonly Label totalItemsValue;
        private readonly Label stockUnitsValue;
        private readonly Label lowStockValue;
        private readonly Label todayMovementValue;
        private readonly DataGridView movementsGrid;
        private readonly Label statusLabel;

        public DashboardOverview()
        {
            BackColor = Color.FromArgb(251, 244, 238);
            Padding = new Padding(28);
            AutoScroll = true;
            Size = new Size(1080, 820);

            var heading = new Label
            {
                Text = "Inventory dashboard",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.FromArgb(43, 53, 61),
                AutoSize = true,
                Location = new Point(28, 24)
            };
            Controls.Add(heading);

            var subtitle = new Label
            {
                Text = "A current view of stock levels and movement through your warehouse.",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(110, 116, 120),
                AutoSize = true,
                Location = new Point(31, 66)
            };
            Controls.Add(subtitle);

            var refresh = new Button
            {
                Text = "Refresh",
                Size = new Size(100, 34),
                Location = new Point(Width - 145, 30),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(43, 88, 103),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            refresh.FlatAppearance.BorderSize = 0;
            refresh.Click += (s, e) => LoadDashboard();
            Controls.Add(refresh);

            var cards = new TableLayoutPanel
            {
                Location = new Point(28, 108),
                Size = new Size(Width - 56, 112),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = BackColor
            };
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            totalItemsValue = AddMetricCard(cards, 0, "ACTIVE ITEMS", "—", Color.FromArgb(43, 88, 103));
            stockUnitsValue = AddMetricCard(cards, 1, "UNITS ON HAND", "—", Color.FromArgb(56, 116, 91));
            lowStockValue = AddMetricCard(cards, 2, "LOW STOCK ITEMS", "—", Color.FromArgb(190, 119, 50));
            todayMovementValue = AddMetricCard(cards, 3, "MOVEMENTS TODAY", "—", Color.FromArgb(112, 91, 142));
            Controls.Add(cards);

            var flowPanel = new Panel
            {
                Location = new Point(28, 244),
                Size = new Size(Width - 56, 124),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.White,
                Padding = new Padding(18)
            };
            Controls.Add(flowPanel);
            flowPanel.Controls.Add(new Label
            {
                Text = "Stock movement flow",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(43, 53, 61),
                AutoSize = true,
                Location = new Point(18, 14)
            });
            var flow = new TableLayoutPanel
            {
                Location = new Point(18, 48),
                Size = new Size(flowPanel.Width - 36, 55),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                ColumnCount = 5,
                RowCount = 1,
                BackColor = Color.White
            };
            for (var i = 0; i < 5; i++) flow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            AddFlowStep(flow, 0, "SUPPLIER", "Purchase order", Color.FromArgb(90, 108, 118));
            AddFlowStep(flow, 1, "RECEIVING", "Inspect delivery", Color.FromArgb(43, 88, 103));
            AddFlowStep(flow, 2, "IN STOCK", "Available balance", Color.FromArgb(56, 116, 91));
            AddFlowStep(flow, 3, "ISSUANCE", "Approved request", Color.FromArgb(112, 91, 142));
            AddFlowStep(flow, 4, "DEPARTMENT", "Items released", Color.FromArgb(190, 119, 50));
            flowPanel.Controls.Add(flow);

            var recentPanel = new Panel
            {
                Location = new Point(28, 392),
                Size = new Size(Width - 56, 300),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.White,
                Padding = new Padding(16)
            };
            Controls.Add(recentPanel);
            recentPanel.Controls.Add(new Label
            {
                Text = "Recent stock movements",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(43, 53, 61),
                AutoSize = true,
                Location = new Point(16, 12)
            });
            statusLabel = new Label
            {
                Text = "Loading…",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(110, 116, 120),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(recentPanel.Width - 130, 17)
            };
            recentPanel.Controls.Add(statusLabel);
            movementsGrid = new DataGridView
            {
                Location = new Point(16, 46),
                Size = new Size(recentPanel.Width - 32, recentPanel.Height - 62),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoGenerateColumns = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 34,
                RowTemplate = { Height = 34 },
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };
            movementsGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(242, 245, 246);
            movementsGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(70, 80, 86);
            movementsGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            movementsGrid.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            movementsGrid.DefaultCellStyle.ForeColor = Color.FromArgb(43, 53, 61);
            movementsGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 236, 239);
            movementsGrid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(43, 53, 61);
            movementsGrid.Columns.Add(CreateColumn("Date", "Movement_date", 145));
            movementsGrid.Columns.Add(CreateColumn("Item", "Item_name", 260));
            movementsGrid.Columns.Add(CreateColumn("Movement", "Movement_type", 130));
            movementsGrid.Columns.Add(CreateColumn("Change", "Quantity_change", 100));
            movementsGrid.Columns.Add(CreateColumn("Balance", "Quantity_after", 100));
            movementsGrid.Columns.Add(CreateColumn("Performed by", "Performed_by_name", 180));
            recentPanel.Controls.Add(movementsGrid);
            Load += (s, e) => LoadDashboard();
        }

        private static Label AddMetricCard(TableLayoutPanel panel, int column, string title, string value, Color accent)
        {
            var card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(0, 0, 12, 0), Padding = new Padding(14) };
            var stripe = new Panel { Dock = DockStyle.Left, Width = 4, BackColor = accent };
            card.Controls.Add(stripe);
            card.Controls.Add(new Label { Text = title, Font = new Font("Segoe UI", 8F, FontStyle.Bold), ForeColor = Color.FromArgb(110, 116, 120), AutoSize = true, Location = new Point(18, 17) });
            var number = new Label { Text = value, Font = new Font("Segoe UI", 24F, FontStyle.Bold), ForeColor = Color.FromArgb(43, 53, 61), AutoSize = true, Location = new Point(16, 42) };
            card.Controls.Add(number);
            panel.Controls.Add(card, column, 0);
            return number;
        }

        private static void AddFlowStep(TableLayoutPanel panel, int column, string title, string detail, Color color)
        {
            var step = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 10, 0) };
            step.Controls.Add(new Label { Text = title, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = color, AutoSize = true, Location = new Point(0, 2) });
            step.Controls.Add(new Label { Text = detail, Font = new Font("Segoe UI", 8F), ForeColor = Color.FromArgb(110, 116, 120), AutoSize = true, Location = new Point(0, 24) });
            if (column < 4) step.Controls.Add(new Label { Text = "›", Font = new Font("Segoe UI", 20F), ForeColor = Color.FromArgb(190, 198, 201), AutoSize = true, Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(panel.Width / 5 - 20, 8) });
            panel.Controls.Add(step, column, 0);
        }

        private static DataGridViewTextBoxColumn CreateColumn(string header, string property, int width)
        {
            return new DataGridViewTextBoxColumn { HeaderText = header, DataPropertyName = property, Width = width, SortMode = DataGridViewColumnSortMode.Automatic };
        }

        private void LoadDashboard()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            try
            {
                using (var db = new premier_dbDataContext(Properties.Settings.Default.PremierDBConnectionString))
                {
                    var inventory = db.Inventory.Where(x => x.Items.Is_active).ToList();
                    totalItemsValue.Text = inventory.Count.ToString("N0");
                    stockUnitsValue.Text = inventory.Sum(x => x.Quantity_on_hand).ToString("N0");
                    lowStockValue.Text = inventory.Count(x => x.Quantity_on_hand <= x.Items.Reorder_point).ToString("N0");
                    var today = DateTime.Today;
                    todayMovementValue.Text = db.Inventory_movement.Count(x => x.Movement_date >= today && x.Movement_date < today.AddDays(1)).ToString("N0");

                    var recent = db.Inventory_movement.OrderByDescending(x => x.Movement_date).Take(12)
                        .Select(x => new
                        {
                            Movement_date = x.Movement_date,
                            Item_name = x.Items.Item_name,
                            Movement_type = x.Movement_type,
                            Quantity_change = x.Quantity_change,
                            Quantity_after = x.Quantity_after,
                            Performed_by_name = x.Users.Full_name
                        }).ToList();
                    movementsGrid.DataSource = recent;
                    statusLabel.Text = recent.Count + " latest records";
                }
            }
            catch (SqlException)
            {
                statusLabel.Text = "Database unavailable";
                movementsGrid.DataSource = null;
            }
            catch (InvalidOperationException)
            {
                statusLabel.Text = "Could not load dashboard data";
                movementsGrid.DataSource = null;
            }
        }
    }
}
