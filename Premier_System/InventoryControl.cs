using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Linq;
using System.Data.SqlClient;

namespace Premier_System
{
    public partial class InventoryControl : UserControl
    {
           premier_dbDataContext db = new premier_dbDataContext(
    Properties.Settings.Default.PremierDBConnectionString);
        public InventoryControl()
        {
            InitializeComponent();
            foreach (var button in new[]
            {
                btnStockAlertsViewAll, btnRecentActivityViewAll, btnAddItem, btnManageCategories,
                btnPreviousPage, btnNextPage, btnReceiveItems,
                btnInventoryRecords
            })
            {
                ActionButton_Resize(button, EventArgs.Empty);
            }
            this.Load += InventoryControl_Load;


        }

        //------------------------
        // LOAD
        //

        private void InventoryControl_Load(object sender, EventArgs e)
        {
            
            if (DesignMode ||
                LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            LoadItems();
            LoadInventoryRequests();
            LoadStockAlerts();
            LoadRecentActivity();
        }

        private void LoadItems()
        {
            try
            {
                using (var db = new premier_dbDataContext(
                    Properties.Settings.Default.PremierDBConnectionString))
                {

                    var items = db.Usp_items_get(null, null, true, false).ToList();

                    dgvItems.AutoGenerateColumns = false;

                    // Map database result properties to the Designer columns.
                    colItemId.DataPropertyName = "Item_id";
                    colItemCode.DataPropertyName = "Item_code";
                    colItem.DataPropertyName = "Item_name";
                    colCategory.DataPropertyName = "Category_name";
                    colUnit.DataPropertyName = "Unit_of_measure";
                    colOnHand.DataPropertyName = "Quantity_on_hand";
                    colReserved.DataPropertyName = "Reserved_qty";
                    colAvailable.DataPropertyName = "Available_qty";
                    colReorderPoint.DataPropertyName = "Reorder_point";

                    dgvItems.DataSource = items;

                    lblItemsEmpty.Text = "No active items to display.";
                    lblItemsEmpty.Visible = items.Count == 0;
                    lblItemCount.Text = $"{items.Count} items";
                    lblActiveItemCount.Text = $"Active items: {items.Count}";
                }
            }
            catch (SqlException ex)
            {
                lblItemsEmpty.Text = "Unable to load inventory items.";
                lblItemsEmpty.Visible = true;

                MessageBox.Show(
                    "Check your SQL Server connection.\n\n" + ex.Message,
                    "Inventory",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        //________________________
        // LOAD RECENT ACTIVITY
        //________________________

        private void LoadRecentActivity()
        {
            try
            {
                using (var context = new premier_dbDataContext(
                    Properties.Settings.Default.PremierDBConnectionString))
                {
                    context.CommandTimeout = 15;

                    var activities = context.Usp_inventory_movement_get(
                            null, null, null, null)
                        .Take(3)
                        .ToList();

                    lblRecentActivityEmpty.AutoSize = false;
                    lblRecentActivityEmpty.Height = 78;

                    lblRecentActivityHint.Top =
                        lblRecentActivityEmpty.Bottom + 4;
                    lblRecentActivityHint.Height = 24;

                    if (activities.Count == 0)
                    {
                        lblRecentActivityEmpty.Text = "No recent activity";
                        lblRecentActivityHint.Text =
                            "Receipts, releases, and adjustments will appear here.";
                        return;
                    }

                    lblRecentActivityEmpty.Text = string.Join(
                        Environment.NewLine,
                        activities.Select(activity =>
                        {
                            string action;

                            switch (activity.Movement_type)
                            {
                                case "RECEIPT":
                                    action = "Received";
                                    break;

                                case "ISSUANCE":
                                    action = "Released";
                                    break;

                                default:
                                    action = "Adjusted";
                                    break;
                            }

                            string quantity = activity.Quantity_change.HasValue
                                ? Math.Abs((long)activity.Quantity_change.Value)
                                    .ToString("N0")
                                : "—";

                            string date = activity.Movement_date.HasValue
                                ? activity.Movement_date.Value
                                    .ToString("dd MMM, HH:mm")
                                : "—";

                            return $"{action} {quantity} · {activity.Item_name} · {date}";
                        }));

                    lblRecentActivityHint.Text =
                        "Latest stock movements · View all for details";
                }
            }
            catch (SqlException)
            {
                lblRecentActivityEmpty.Text = "Unable to load recent activity";
                lblRecentActivityHint.Text =
                    "Check your database connection and reopen Inventory.";
            }
        }


        // Stock status is a display value; no database column or stock update is needed.
        private void dgvItems_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            var column = dgvItems.Columns[e.ColumnIndex];
            if (column != colStockStatus && column != colAvailable) return;
            var item = dgvItems.Rows[e.RowIndex].DataBoundItem as Usp_items_getResult;
            if (item == null) return;

            if (!item.Available_qty.HasValue || !item.Reorder_point.HasValue)
            {
                if (column == colStockStatus) { e.Value = "Unknown"; e.FormattingApplied = true; }
                return;
            }
            int available = item.Available_qty.Value;
            bool empty = available <= 0;
            bool low = !empty && available <= item.Reorder_point.Value;
            if (column == colStockStatus)
            {
                e.Value = empty ? "Out of stock" : low ? "Low stock" : "In stock";
                e.FormattingApplied = true;
            }
            Color color = empty ? Color.FromArgb(174, 47, 47) : low ? Color.FromArgb(145, 94, 0) : Color.FromArgb(43, 53, 61);
            e.CellStyle.ForeColor = color;
            e.CellStyle.SelectionForeColor = color;
            e.CellStyle.SelectionBackColor = Color.FromArgb(232, 239, 246);
        }



        private void LoadInventoryRequests()
        {
            // Dispose old entries before rebuilding the list.
            while (flpInventoryRequests.Controls.Count > 0)
            {
                var control = flpInventoryRequests.Controls[0];
                flpInventoryRequests.Controls.Remove(control);
                control.Dispose();
            }

            try
            {
                var requests = db.Usp_requisitions_get(
                        null, null, null, null)
                    .Where(r =>
                        r.Status_name == "Approved" ||
                        r.Status_name == "Reserved" ||
                        r.Status_name == "Partially Fulfilled" ||
                        r.Status_name == "For Procurement")
                    .ToList();

                lblNeedsAttentionEmpty.Text = "No active inventory requests";
                lblNeedsAttentionHint.Text =
                    "Approved requests, releases, and procurement progress appear here.";

                lblNeedsAttentionEmpty.Visible = requests.Count == 0;
                lblNeedsAttentionHint.Visible = requests.Count == 0;

                foreach (var request in requests)
                {
                    string action;

                    if (request.Status_name == "Reserved")
                        action = "Reserved · Ready to release";
                    else if (request.Status_name == "Partially Fulfilled")
                        action = "Partially fulfilled · Remaining items to release";
                    else if (request.Status_name == "For Procurement")
                        action = "For Procurement · Waiting for missing stock";
                    else
                        action = "Approved · Awaiting stock reservation";

                    var button = new Button
                    {
                        Text = string.Empty,
                        AccessibleName = request.Requisition_no + " · " + request.Requestor_name + " · " + action,
                        Width = Math.Max(
                            120, flpInventoryRequests.ClientSize.Width - 24),
                        Height = 110,
                        Margin = new Padding(0, 0, 0, 12),
                        Padding = new Padding(12),
                        FlatStyle = FlatStyle.Flat,
                        BackColor = Color.FromArgb(251, 244, 238),
                        ForeColor = Color.FromArgb(43, 53, 61),
                        TextAlign = ContentAlignment.MiddleLeft,
                        UseMnemonic = false,

                        // Remember which RF this entry represents.
                        Tag = request
                    };

                    Color statusColor;
                    if (request.Status_name == "Reserved")
                        statusColor = Color.FromArgb(36, 118, 70);
                    else if (request.Status_name == "Partially Fulfilled")
                        statusColor = Color.FromArgb(40, 94, 163);
                    else if (request.Status_name == "For Procurement")
                        statusColor = Color.FromArgb(145, 94, 0);
                    else
                        statusColor = Color.FromArgb(116, 74, 159);

                    // Draw only the status line in color; keep the card and identity neutral.
                    button.Paint += (paintSender, paintArgs) =>
                    {
                        var flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter
                            | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
                        int textWidth = Math.Max(1, button.ClientSize.Width - 36);
                        TextRenderer.DrawText(paintArgs.Graphics, request.Requisition_no, button.Font,
                            new Rectangle(18, 16, textWidth, 24), button.ForeColor, flags);
                        TextRenderer.DrawText(paintArgs.Graphics,
                            request.Requestor_name + " · " + request.Department_name, button.Font,
                            new Rectangle(18, 41, textWidth, 24), button.ForeColor, flags);
                        using (var brush = new SolidBrush(statusColor))
                            paintArgs.Graphics.FillEllipse(brush, 20, 77, 8, 8);
                        TextRenderer.DrawText(paintArgs.Graphics, action, button.Font,
                            new Rectangle(35, 68, Math.Max(1, textWidth - 17), 26), statusColor, flags);
                    };
                    button.FlatAppearance.BorderSize = 0;
                    button.Cursor = Cursors.Hand;
                    button.Resize += ActionButton_Resize;
                    ActionButton_Resize(button, EventArgs.Empty);
                    button.Click += InventoryRequest_Click;

                    flpInventoryRequests.Controls.Add(button);
                }
            }
            catch (SqlException ex)
            {
                lblNeedsAttentionEmpty.Text = "Unable to load requests";
                lblNeedsAttentionHint.Text =
                    "Check your database connection and reload Inventory.";

                lblNeedsAttentionEmpty.Visible = true;
                lblNeedsAttentionHint.Visible = true;

                MessageBox.Show(
                    ex.Message,
                    "Inventory requests",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void LoadStockAlerts()
        {
            var rows = new[] { pnlStockAlert1, pnlStockAlert2, pnlStockAlert3 };
            var names = new[] { lblStockAlert1Name, lblStockAlert2Name, lblStockAlert3Name };
            var quantities = new[] { lblStockAlert1Quantity, lblStockAlert2Quantity, lblStockAlert3Quantity };
            var badges = new[] { lblStockAlert1Badge, lblStockAlert2Badge, lblStockAlert3Badge };
            var accents = new[] { lblStockAlert1Accent, lblStockAlert2Accent, lblStockAlert3Accent };
            foreach (var row in rows) row.Visible = false;
            try
            {
                var alerts = db.Usp_items_get(null, null, true, true).ToList()
                    .OrderBy(item => item.Available_qty ?? int.MaxValue)
                    .ThenBy(item => item.Item_name).ToList();
                lblStockAlertsEmpty.Visible = alerts.Count == 0;
                lblStockAlertsEmpty.Text = "No stock alerts to display";
                lblStockAlertsHint.Text = alerts.Count == 0
                    ? "All active items are above their reorder points."
                    : $"Showing {Math.Min(3, alerts.Count)} of {alerts.Count} items needing attention";
                for (int i = 0; i < Math.Min(3, alerts.Count); i++)
                {
                    var item = alerts[i];
                    bool empty = item.Available_qty <= 0;
                    Color color = empty ? Color.FromArgb(163, 44, 44) : Color.FromArgb(142, 92, 0);
                    names[i].Text = item.Item_name;
                    quantities[i].Text = $"{item.Available_qty:N0} {item.Unit_of_measure} available";
                    quantities[i].ForeColor = color;
                    badges[i].Text = empty ? "Out of stock" : "Low stock";
                    badges[i].ForeColor = color;
                    badges[i].BackColor = empty ? Color.FromArgb(252, 235, 233) : Color.FromArgb(255, 244, 215);
                    accents[i].BackColor = color;
                    rows[i].Visible = true;
                }
                // View All and replenishment selection will be connected separately.
                btnStockAlertsViewAll.Enabled = true;
            }
            catch (SqlException)
            {
                lblStockAlertsEmpty.Visible = true;
                lblStockAlertsEmpty.Text = "Unable to load stock alerts";
                lblStockAlertsHint.Text = "Check your database connection and reopen Inventory.";
            }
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

        private void dgvItems_CellClick(
    object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvItems.Rows[e.RowIndex].IsNewRow)
                return;

            var item = dgvItems.Rows[e.RowIndex].DataBoundItem as Usp_items_getResult;
            if (item == null || !item.Item_id.HasValue) return;

            using (var details = new ItemDetailsForm(item.Item_id.Value))
            {
                details.ShowDialog(this);
            }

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

        private void InventoryRequest_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            var request = button == null ? null : button.Tag as Usp_requisitions_getResult;
            if (request == null || !request.Requisition_id.HasValue) return;
            using (var form = new ReleaseItemsForm())
            {
                // Reuse metadata already loaded for the dashboard. No new database call.
                form.ShowRequestSummary(request, false);
                form.ShowDialog(this);

            }
            LoadItems();
            LoadInventoryRequests();
            LoadStockAlerts();
        }

        /*----------------------------
        BUTTONS
         ___________________________*/
        private void btnManageCategories_Click(object sender, EventArgs e)
        {
            using (var form = new ManageCategoriesForm())
            {
                form.ShowDialog(this);
            }
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            using (var form = new AddItemForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadItems();
                    LoadStockAlerts();
                }
            }
        }

        private void btnStockAlertsViewAll_Click(object sender, EventArgs e)
        {
            using (var form = new StockAlertsForm())
            {
                form.ShowDialog(this);
            }
        }

        private void btnRecentActivityViewAll_Click(object sender, EventArgs e)
        {
            using (var form = new RecentActivityForm())
            {
                form.ShowDialog(this);
            }
        }

        private void btnInventoryRequestsViewAll_Click(object sender, EventArgs e)
        {
            using (var form = new ReleaseItemsForm())
            {
                form.ShowDialog(this);
            }
        }
        

        private void dgvItems_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pnlRecentActivity_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblRecentActivityEmpty_Click(object sender, EventArgs e)
        {

        }

        private void lblRecentActivityTitle_Click(object sender, EventArgs e)
        {

        }

        private void lblRecentActivityHint_Click(object sender, EventArgs e)
        {

        }
    }
}
