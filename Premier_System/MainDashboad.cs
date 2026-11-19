
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class MainDashboard : Form
    {
        public event EventHandler LogoutRequested;

        public MainDashboard()
        {
            InitializeComponent();
            WindowState = FormWindowState.Maximized;
            AddSessionControls();
            ApplyRoleAccess();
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

        private void ShowPage(UserControl page)
        {
            pnlContent.Controls.Clear();
            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
            page.BringToFront();
        }

        private void ShowEmptyPage()
        {
            ShowPage(new UserControl());
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowPage(new DashboardOverview());
        }

        private void btnRequisition_Click(object sender, EventArgs e)
        {
            ShowPage(new RequisitionDashboard());
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            ShowPage(new InventoryControl());
        }

        private void btnPurchasing_Click(object sender, EventArgs e)
        {
            ShowPage(new PurchasingControl());
        }

        private void btnDelivery_Click(object sender, EventArgs e)
        {
            ShowEmptyPage();
        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {
        }
    }

    internal sealed class DashboardOverview : UserControl
    {
        private readonly Panel lowStockCard;
        private readonly Panel purchaseOrdersCard;

        public DashboardOverview()
        {
            BackColor = Color.FromArgb(251, 244, 238);
            Padding = new Padding(24);

            lowStockCard = CreateCard("Low Stock Items", "Item", "On hand", "Reorder", "Awaiting inventory data");
            purchaseOrdersCard = CreateCard("Open Purchase Orders", "PO No.", "Supplier", "Status", "Awaiting purchasing data");
            Controls.Add(lowStockCard);
            Controls.Add(purchaseOrdersCard);
            Resize += (sender, e) => LayoutCards();
            LayoutCards();
        }

        private Panel CreateCard(string title, string firstColumn, string secondColumn, string thirdColumn, string emptyMessage)
        {
            var card = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(16)
            };
            var heading = new Label
            {
                AutoSize = true,
                Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(43, 83, 125),
                Location = new Point(16, 14),
                Text = title
            };
            var grid = new DataGridView
            {
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                ColumnHeadersHeight = 28,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                EnableHeadersVisualStyles = false,
                Location = new Point(16, 44),
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Size = new Size(400, 90)
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(43, 83, 125);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 239, 246);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(43, 53, 61);
            grid.RowTemplate.Height = 28;
            grid.Columns.Add("Item", firstColumn);
            grid.Columns.Add("OnHand", secondColumn);
            grid.Columns.Add("Reorder", thirdColumn);
            grid.Rows.Add(emptyMessage, "", "");

            card.Controls.Add(heading);
            card.Controls.Add(grid);
            return card;
        }

        private void LayoutCards()
        {
            const int gap = 16;
            var width = Math.Max(0, ClientSize.Width - Padding.Horizontal);
            var height = Math.Max(0, ClientSize.Height - Padding.Vertical);

            if (width >= 800)
            {
                var cardWidth = (width - gap) / 2;
                lowStockCard.SetBounds(Padding.Left, Padding.Top, cardWidth, height);
                purchaseOrdersCard.SetBounds(Padding.Left + cardWidth + gap, Padding.Top, cardWidth, height);
                LayoutGrid(lowStockCard, cardWidth, height);
                LayoutGrid(purchaseOrdersCard, cardWidth, height);
            }
            else
            {
                var cardHeight = (height - gap) / 2;
                lowStockCard.SetBounds(Padding.Left, Padding.Top, width, cardHeight);
                purchaseOrdersCard.SetBounds(Padding.Left, Padding.Top + cardHeight + gap, width, cardHeight);
                LayoutGrid(lowStockCard, width, cardHeight);
                LayoutGrid(purchaseOrdersCard, width, cardHeight);
            }
        }

        private static void LayoutGrid(Panel card, int width, int height)
        {
            foreach (Control control in card.Controls)
            {
                var grid = control as DataGridView;
                if (grid != null)
                    grid.SetBounds(16, 44, Math.Max(100, width - 34), Math.Max(40, height - 60));
            }
        }
    }
}
