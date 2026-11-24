
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class MainDashboard : Form
    {
        public event EventHandler LogoutRequested;
        private Button activeNavigationButton;

        public MainDashboard()
        {
            InitializeComponent();
            // Preserve the per-control typography saved by each Designer, especially
            // the dashboard metric captions and values with fixed card positions.
            PremierTheme.ApplyPalette(this);
            dashboardOverview.ApplyMetricCardStyle();
            WindowState = FormWindowState.Maximized;
            ConfigureBrandPanel();
            AddSessionControls();
            ApplyRoleAccess();
            ConfigureNavigationButtons();
            ShowPage(dashboardOverview, btnDashboard);
        }

        private void ConfigureBrandPanel()
        {
            panelBrand.Height = 132;
            var logoPlaceholder = new Panel
            {
                Name = "companyLogoPlaceholder",
                Bounds = new Rectangle(24, 12, 152, 76),
                BackColor = PremierTheme.SteelAccent,
                BorderStyle = BorderStyle.FixedSingle
            };
            logoPlaceholder.Controls.Add(new Label
            {
                Text = "COMPANY LOGO\r\nPlace logo here",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = PremierTheme.Ink,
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
                ForeColor = PremierTheme.Ink,
                Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold),
                Text = user == null ? String.Empty : user.FullName + "\r\n" + user.Role,
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            identity.SetBounds(12, panelSidebar.Height - 86, 176, 42);
            var logout = new Button
            {
                Text = "Sign out",
                BackColor = PremierTheme.HoverAccent,
                ForeColor = PremierTheme.Ink,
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
                button.FlatAppearance.MouseOverBackColor = PremierTheme.ActiveAccent;
                button.FlatAppearance.MouseDownBackColor = PremierTheme.ActiveAccent;
                button.BackColor = PremierTheme.HoverAccent;
                button.ForeColor = PremierTheme.Ink;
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
                activeNavigationButton.BackColor = PremierTheme.HoverAccent;
                activeNavigationButton.ForeColor = PremierTheme.Ink;
                activeNavigationButton.FlatAppearance.BorderSize = 0;
                activeNavigationButton.FlatAppearance.MouseOverBackColor = PremierTheme.ActiveAccent;
                activeNavigationButton.FlatAppearance.MouseDownBackColor = PremierTheme.ActiveAccent;
            }
            activeNavigationButton = navigationButton;
            activeNavigationButton.BackColor = PremierTheme.ActiveAccent;
            activeNavigationButton.ForeColor = PremierTheme.Ink;
            activeNavigationButton.FlatAppearance.MouseOverBackColor = PremierTheme.ActiveAccent;
            activeNavigationButton.FlatAppearance.MouseDownBackColor = PremierTheme.ActiveAccent;
            activeNavigationButton.FlatAppearance.BorderSize = 0;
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

        private void dashboardOverview_Load(object sender, EventArgs e)
        {

        }


    }

}
