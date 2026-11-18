using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class InventoryControl : UserControl
    {
        public InventoryControl()
        {
            InitializeComponent();
        }

        // All controls and their editable properties are in InventoryControl.Designer.cs.
        // Only presentation behavior lives here; no inventory data or business logic.
        private void InventoryControl_Resize(object sender, EventArgs e)
        {
            if (pnlInventoryCanvas == null || DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            int width = Math.Max(660, ClientSize.Width - 48 - (VerticalScroll.Visible ? SystemInformation.VerticalScrollBarWidth : 0));
            bool wide = width >= 1100;
            int half = (width - 16) / 2;
            int left = wide ? width - 432 : width;
            int height = Math.Max(430, ClientSize.Height - 334);
            pnlInventoryCanvas.SetBounds(24, 22, width, wide ? 302 + height : 606 + height);
            pnlStockAlerts.SetBounds(0, 92, half, 190);
            pnlRecentActivity.SetBounds(half + 16, 92, half, 190);
            pnlItemsStock.SetBounds(0, wide ? 302 : 400, left, height);
            pnlInventoryActions.SetBounds(wide ? left + 16 : 0, 302, wide ? 416 : width, 82);
            pnlNeedsAttention.SetBounds(wide ? left + 16 : 0, wide ? 400 : 416 + height, wide ? 416 : width, wide ? height - 98 : 190);
        }

        private void ActionButton_Resize(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button == null || button.Width < 24 || button.Height < 24) return;
            const int diameter = 24;
            using (var path = new GraphicsPath())
            {
                path.AddArc(0, 0, diameter, diameter, 180, 90);
                path.AddArc(button.Width - diameter, 0, diameter, diameter, 270, 90);
                path.AddArc(button.Width - diameter, button.Height - diameter, diameter, diameter, 0, 90);
                path.AddArc(0, button.Height - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();
                var previous = button.Region;
                button.Region = new Region(path);
                if (previous != null) previous.Dispose();
            }
        }
    }
}
