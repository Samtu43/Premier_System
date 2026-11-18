
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class MainDashboard : Form
    {
        public MainDashboard()
        {
            InitializeComponent();
            WindowState = FormWindowState.Maximized;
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
            ShowEmptyPage();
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
        public DashboardOverview()
        {
            BackColor = Color.FromArgb(251, 244, 238);
            Padding = new Padding(24);
        }
    }
}
