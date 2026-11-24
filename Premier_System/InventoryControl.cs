using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Linq;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace Premier_System
{
    public partial class InventoryControl : UserControl
    {
           premier_dbDataContext db = new premier_dbDataContext(
    Properties.Settings.Default.PremierDBConnectionString);
        private List<Usp_items_getResult> loadedItems = new List<Usp_items_getResult>();
        private string selectedStockStatus = "All items";
        private int itemPage;
        private const int ItemsPerPage = 10;

        public InventoryControl()
        {
            InitializeComponent();
            PremierTheme.Apply(this);
            foreach (var button in new[]
            {
                btnStockAlertsViewAll, btnRecentActivityViewAll, btnAddItem, btnManageCategories,
                btnPreviousPage, btnNextPage, btnReceiveItems,
                btnInventoryRecords
            })
            {
                ActionButton_Resize(button, EventArgs.Empty);
            }
            txtSearchItems.TextChanged += ItemsSearch_Changed;
            cboStockFilter.SelectedIndexChanged += StockDropdown_Changed;
            btnPreviousPage.Click += (sender, e) => { if (itemPage > 0) { itemPage--; ApplyItemFilters(); } };
            btnNextPage.Click += (sender, e) => { itemPage++; ApplyItemFilters(); };
            flpInventoryRequests.SizeChanged += Requests_SizeChanged;
            btnReceiveItems.Click += (sender, e) =>
            {
                using (var form = new ReceivingForm())
                    if (form.ShowDialog(this) == DialogResult.OK)
                    {
                        LoadItems(); LoadStockAlerts(); LoadInventoryRequests(); LoadRecentActivity();
                    }
            };
            btnInventoryRecords.Click += btnRecentActivityViewAll_Click;

            this.Load += InventoryControl_Load;
            InventoryControl_Resize(this, EventArgs.Empty);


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

                    loadedItems = items;
                    itemPage = 0;
                    ApplyItemFilters();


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
            var panels = new[] { pnlActivity1, pnlActivity2, pnlActivity3 };
            var titles = new[] { lblActivity1Title, lblActivity2Title, lblActivity3Title };
            var details = new[] { lblActivity1Item, lblActivity2Item, lblActivity3Item };
            var dates = new[] { lblActivity1Date, lblActivity2Date, lblActivity3Date };
            var icons = new[] { picActivity1, picActivity2, picActivity3 };
            foreach (var panel in panels) panel.Visible = false;
            try
            {
                using (var context = new premier_dbDataContext(Properties.Settings.Default.PremierDBConnectionString))
                {
                    context.CommandTimeout = 15;
                    var activities = context.Usp_inventory_movement_get(null, null, null, null).Take(3).ToList();
                    lblRecentActivityEmpty.Visible = activities.Count == 0;
                    lblRecentActivityEmpty.Text = "No recent activity";
                    lblRecentActivityHint.Visible = activities.Count == 0;
                    for (int i = 0; i < activities.Count; i++)
                    {
                        var activity = activities[i];
                        bool receipt = activity.Movement_type == "RECEIPT";
                        bool issuance = activity.Movement_type == "ISSUANCE";
                        string action = receipt ? "Received" : issuance ? "Released" : "Adjusted";
                        long change = activity.Quantity_change ?? 0;
                        titles[i].Text = action + " " + (action == "Adjusted" && change > 0 ? "+" : "") +
                            (action == "Adjusted" ? change : Math.Abs(change)).ToString("N0");
                        details[i].Text = activity.Item_name;
                        dates[i].Text = activity.Movement_date?.ToString("dd MMM, HH:mm") ?? "â€”";
                        icons[i].Image = PremierTheme.Asset(receipt ? "ArrowDownload" : issuance ? "ArrowUpload" : "Options");
                        Color fill, ink;
                        PremierTheme.StatusColors(action, out fill, out ink);
                        icons[i].BackColor = fill;
                        PremierTheme.Round(icons[i], 13);
                        panels[i].Visible = true;
                    }
                }
            }
            catch (SqlException)
            {
                lblRecentActivityEmpty.Visible = true;
                lblRecentActivityEmpty.Text = "Unable to load recent activity";
                lblRecentActivityHint.Visible = true;
                lblRecentActivityHint.Text = "Check your database connection and reopen Inventory.";
            }
        }

        private static string StockStatus(Usp_items_getResult item)
        {
            if (!item.Available_qty.HasValue || !item.Reorder_point.HasValue) return "Unknown";
            return item.Available_qty <= 0 ? "Out of stock" :
                item.Available_qty <= item.Reorder_point ? "Low stock" : "In stock";
        }

        private void ApplyItemFilters()
        {
            string query = txtSearchItems.Text.Trim();
            var matches = loadedItems.Where(item =>
                (selectedStockStatus == "All items" || StockStatus(item) == selectedStockStatus) &&
                (query.Length == 0 || new[] { item.Item_name, item.Item_code, item.Category_name, item.Item_id.ToString() }
                    .Any(value => value != null && value.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0))).ToList();
            itemPage = Math.Max(0, Math.Min(itemPage, Math.Max(0, (matches.Count - 1) / ItemsPerPage)));
            dgvItems.DataSource = matches.Skip(itemPage * ItemsPerPage).Take(ItemsPerPage).ToList();
            lblItemsEmpty.Text = loadedItems.Count == 0 ? "No active items to display." : "No items match your filters.";
            lblItemsEmpty.Visible = matches.Count == 0;
            lblItemCount.Text = matches.Count == 0 ? "0 items" :
                string.Format("Showing {0}â€“{1} of {2}", itemPage * ItemsPerPage + 1,
                    Math.Min((itemPage + 1) * ItemsPerPage, matches.Count), matches.Count);
            btnPreviousPage.Enabled = itemPage > 0;
            btnNextPage.Enabled = (itemPage + 1) * ItemsPerPage < matches.Count;
            foreach (var button in new[] { btnStockAll, btnStockIn, btnStockLow, btnStockOut })
            {
                string status = Convert.ToString(button.Tag);
                int count = status == "All items" ? loadedItems.Count : loadedItems.Count(item => StockStatus(item) == status);
                button.Text = status + Environment.NewLine + count.ToString("N0");
                button.BackColor = status == selectedStockStatus ? PremierTheme.SkyTint : Color.White;
                button.FlatAppearance.BorderColor = status == selectedStockStatus ? PremierTheme.Accent : PremierTheme.Border;
                button.AccessibleName = status + ", " + count + " items";
            }
        }

        private void StockFilter_Click(object sender, EventArgs e)
        {
            selectedStockStatus = Convert.ToString(((Button)sender).Tag);
            itemPage = 0;
            ApplyItemFilters();
        }

        private void ItemsSearch_Changed(object sender, EventArgs e)
        {
            itemPage = 0;
            ApplyItemFilters();
        }

        private void StockDropdown_Changed(object sender, EventArgs e)
        {
            selectedStockStatus = cboStockFilter.SelectedIndex <= 0 ? "All items" : cboStockFilter.Text;
            itemPage = 0;
            ApplyItemFilters();
        }

        private void Requests_SizeChanged(object sender, EventArgs e)
        {
            foreach (Control control in flpInventoryRequests.Controls)
                control.Width = Math.Max(120, flpInventoryRequests.ClientSize.Width - 24);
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
            Color color = PremierTheme.Ink;
            e.CellStyle.ForeColor = color;
            e.CellStyle.SelectionForeColor = color;
            e.CellStyle.SelectionBackColor = PremierTheme.SelectionTint;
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
                    string action = request.Status_name == "Reserved" ? "Ready to release" :
                        request.Status_name == "Partially Fulfilled" ? "Remaining items to release" :
                        request.Status_name == "For Procurement" ? "Waiting for missing stock" : "Awaiting stock reservation";

                    var button = new Button
                    {
                        Text = string.Empty,
                        AccessibleName = request.Requisition_no + " Â· " + request.Requestor_name + " Â· " + action,
                        Width = Math.Max(
                            120, flpInventoryRequests.ClientSize.Width - 24),
                        Height = 132,
                        Margin = new Padding(0, 0, 0, 12),
                        Padding = new Padding(12),
                        FlatStyle = FlatStyle.Flat,
                        BackColor = PremierTheme.Canvas,
                        ForeColor = PremierTheme.Ink,
                        TextAlign = ContentAlignment.MiddleLeft,
                        UseMnemonic = false,

                        // Remember which RF this entry represents.
                        Tag = request
                    };

                    PremierTheme.StyleButton(button);
                    button.Paint += (paintSender, paintArgs) =>
                    {
                        var flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter
                            | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
                        int textWidth = Math.Max(1, button.ClientSize.Width - 36);
                        TextRenderer.DrawText(paintArgs.Graphics, request.Requisition_no, button.Font,
                            new Rectangle(18, 16, textWidth, 24), button.ForeColor, flags);
                        TextRenderer.DrawText(paintArgs.Graphics,
                            request.Requestor_name + " Â· " + request.Department_name, button.Font,
                            new Rectangle(18, 41, textWidth, 24), button.ForeColor, flags);
                        PremierTheme.DrawBadge(paintArgs.Graphics, request.Status_name, button.Font,
                            new Rectangle(14, 66, textWidth, 28));
                        TextRenderer.DrawText(paintArgs.Graphics, action, button.Font,
                            new Rectangle(18, 97, textWidth, 22), PremierTheme.Muted, flags);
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
                    Color color = empty ? PremierTheme.Danger : PremierTheme.Warning;
                    names[i].Text = item.Item_name;
                    quantities[i].Text = $"{item.Available_qty:N0} {item.Unit_of_measure} available";
                    quantities[i].ForeColor = color;
                    badges[i].Text = empty ? "Out of stock" : "Low stock";
                    badges[i].ForeColor = color;
                    Color fill, ink;
                    PremierTheme.StatusColors(badges[i].Text, out fill, out ink);
                    badges[i].BackColor = fill;
                    badges[i].ForeColor = ink;
                    PremierTheme.Round(badges[i], 6);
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
            int left = wide ? width - 372 : width;
            int workTop = wide ? 318 : 410;
            int height = Math.Max(460, ClientSize.Height - workTop - 38);
            pnlInventoryCanvas.SetBounds(24, 22, width, wide ? workTop + height : workTop + height + 218);
            pnlStockAlerts.SetBounds(0, 82, half, 216);
            pnlRecentActivity.SetBounds(half + 16, 82, half, 216);
            pnlItemsStock.SetBounds(0, workTop, left, height);
            pnlInventoryActions.SetBounds(wide ? left + 16 : 0, wide ? workTop : 318, wide ? 356 : width, 76);
            pnlNeedsAttention.SetBounds(wide ? left + 16 : 0, wide ? workTop + 92 : workTop + height + 16,
                wide ? 356 : width, wide ? height - 92 : 202);
            lblStockAlertsHint.Top = 190;
            bool inlineFilters = left >= 1080;
            var filters = new[] { btnStockAll, btnStockIn, btnStockLow, btnStockOut };
            for (int i = 0; i < filters.Length; i++)
                filters[i].SetBounds((inlineFilters ? 184 : 20) + i * 86, inlineFilters ? 14 : 62, 80, 48);
            int searchTop = inlineFilters ? 78 : 128;
            lblSearchItems.SetBounds(20, searchTop, 250, 20);
            txtSearchItems.SetBounds(20, searchTop + 23, left - 40, 26);
            dgvItems.SetBounds(20, searchTop + 65, left - 40, height - searchTop - 160);
            foreach (var row in new[] { pnlActivity1, pnlActivity2, pnlActivity3 })
                row.Top = 54 + Array.IndexOf(new[] { pnlActivity1, pnlActivity2, pnlActivity3 }, row) * 44;
            foreach (var row in new[] { pnlStockAlert1, pnlStockAlert2, pnlStockAlert3 })
                row.Top = 54 + Array.IndexOf(new[] { pnlStockAlert1, pnlStockAlert2, pnlStockAlert3 }, row) * 42;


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
            LoadRecentActivity();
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
