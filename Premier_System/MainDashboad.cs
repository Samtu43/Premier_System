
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
            WindowState = FormWindowState.Maximized;
            AddSessionControls();
            ApplyRoleAccess();
            ConfigureNavigationButtons();
            ShowPage(new DashboardOverview(), btnDashboard);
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
        public DashboardOverview()
        {
            BackColor = Color.FromArgb(251, 244, 238);
        }
    }
}
