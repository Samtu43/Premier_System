
using System;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class MainDashboard : Form
    {
        public MainDashboard()
        {
            InitializeComponent();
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
            ShowEmptyPage();
        }

        private void btnRequisition_Click(object sender, EventArgs e)
        {
            ShowEmptyPage();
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
}
