
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class MainDashboard : Form
    {
        public event EventHandler LogoutRequested;
        private Button activeNavigationButton;
        private PremierButton btnAddUser;

        public MainDashboard()
        {
            InitializeComponent();
            // Preserve the per-control typography saved by each Designer, especially
            // the dashboard metric captions and values with fixed card positions.
            PremierTheme.ApplyPalette(this);
            dashboardOverview.ApplyMetricCardStyle();
            WindowState = FormWindowState.Maximized;
            ConfigureBrandPanel();
            AddUserNavigationButton();
            AddSessionControls();
            ApplyRoleAccess();
            ConfigureNavigationButtons();
            ShowPage(dashboardOverview, btnDashboard);
        }

        private void ConfigureBrandPanel()
        {
            panelBrand.Height = 132;
            panelSidebar.BackColor = Color.White;
            panelBrand.BackColor = Color.White;
            lblBrand.Text = String.Empty;
            brandPicture.BringToFront();
            btnDashboard.Location = new Point(12, 142);
            btnRequisition.Location = new Point(12, 190);
            btnInventory.Location = new Point(12, 238);
            btnPurchasing.Location = new Point(12, 286);
            btnDelivery.Location = new Point(12, 334);
        }

        private void ApplyRoleAccess()
        {
            btnInventory.Visible = UserSession.CanManageStock;
            btnPurchasing.Visible = UserSession.CanPurchase;
            btnDelivery.Visible = UserSession.CanViewDeliveries;
            btnAddUser.Visible = UserSession.HasRole("Admin");
        }

        private void AddUserNavigationButton()
        {
            btnAddUser = new PremierButton
            {
                Name = "btnAddUser", Text = "User", Location = new Point(12, 382),
                Size = new Size(176, 42), TextAlign = ContentAlignment.MiddleLeft
            };
            btnAddUser.Click += (s, e) =>
            {
                if (!UserSession.HasRole("Admin")) return;
                using (var form = new UserManagementForm()) form.ShowDialog(this);
            };
            panelSidebar.Controls.Add(btnAddUser);
            btnAddUser.BringToFront();
        }

        private void AddSessionControls()
        {
            var user = UserSession.Current;
            sessionIdentity.Text = user == null ? String.Empty : user.FullName + "\r\n" + user.Role;
            btnSignOut.Click += (s, e) =>
            {
                Hide();
                UserSession.Clear();
                var handler = LogoutRequested;
                if (handler != null) handler(this, EventArgs.Empty);
                Close();
            };
        }

        private void ConfigureNavigationButtons()
        {
            foreach (var button in new Button[] { btnDashboard, btnRequisition, btnInventory, btnPurchasing, btnDelivery, btnAddUser })
            {
                button.Padding = new Padding(10, 0, 8, 0);
                button.Font = new Font("Segoe UI", 9F);
                button.ImageAlign = ContentAlignment.MiddleLeft;
                button.TextImageRelation = TextImageRelation.ImageBeforeText;
                button.FlatAppearance.BorderSize = 0;
                button.FlatAppearance.MouseOverBackColor = PremierTheme.HoverAccent;
                button.FlatAppearance.MouseDownBackColor = PremierTheme.ActiveAccent;
                button.BackColor = Color.White;
                button.ForeColor = PremierTheme.Ink;
                button.Cursor = Cursors.Hand;
            }
            btnDashboard.Image = PremierTheme.Asset("Home");
            btnRequisition.Image = PremierTheme.Asset("Document");
            btnInventory.Image = PremierTheme.Asset("Box");
            btnPurchasing.Image = PremierTheme.Asset("Cart");
            btnDelivery.Image = PremierTheme.Asset("VehicleTruck");
            btnAddUser.Image = PremierTheme.Asset("PersonAdd");
        }

        private void ShowPage(UserControl page, Button navigationButton)
        {
            pnlContent.Controls.Clear();
            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
            page.BringToFront();
            page.AutoScrollPosition = Point.Empty;
            if (activeNavigationButton != null)
            {
                var previousCustomButton = activeNavigationButton as PremierButton;
                if (previousCustomButton != null) previousCustomButton.IsActive = false;
                activeNavigationButton.BackColor = Color.White;
                activeNavigationButton.ForeColor = PremierTheme.Ink;
                activeNavigationButton.FlatAppearance.BorderSize = 0;
                activeNavigationButton.FlatAppearance.MouseOverBackColor = PremierTheme.HoverAccent;
                activeNavigationButton.FlatAppearance.MouseDownBackColor = PremierTheme.ActiveAccent;
                activeNavigationButton.Invalidate();
            }
            activeNavigationButton = navigationButton;
            var activeCustomButton = activeNavigationButton as PremierButton;
            if (activeCustomButton != null) activeCustomButton.IsActive = true;
            activeNavigationButton.BackColor = PremierTheme.ActiveAccent;
            activeNavigationButton.ForeColor = PremierTheme.Accent;
            activeNavigationButton.FlatAppearance.MouseOverBackColor = PremierTheme.HoverAccent;
            activeNavigationButton.FlatAppearance.MouseDownBackColor = PremierTheme.ActiveAccent;
            activeNavigationButton.FlatAppearance.BorderSize = 0;
            activeNavigationButton.Invalidate();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            dashboardOverview.RefreshDashboard();
            ShowPage(dashboardOverview, btnDashboard);
        }

        private void btnRequisition_Click(object sender, EventArgs e)
        {
            ShowPage(new RequisitionDashboard(), btnRequisition);
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            if (!UserSession.CanManageStock) return;
            ShowPage(new InventoryControl(), btnInventory);
        }

        private void btnPurchasing_Click(object sender, EventArgs e)
        {
            if (!UserSession.CanPurchase) return;
            ShowPage(new PurchasingControl(), btnPurchasing);
        }

        private void btnDelivery_Click(object sender, EventArgs e)
        {
            if (!UserSession.CanViewDeliveries) return;
            ShowPage(new DeliveryControl(), btnDelivery);
        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {
        }

        private void dashboardOverview_Load(object sender, EventArgs e)
        {

        }


    }

}
