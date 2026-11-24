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
        private bool arrangingInventory;
        private const int ItemsPerPage = 10;

        public InventoryControl()
        {
            InitializeComponent();
            PremierTheme.EnableRowHover(dgvItems);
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
            var summaries = new[] { lblActivity1Summary, lblActivity2Summary, lblActivity3Summary };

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
                        titles[i].Text = action;
                        string unit = loadedItems.FirstOrDefault(item => item.Item_id == activity.Item_id)?.Unit_of_measure;
                        if (string.IsNullOrWhiteSpace(unit)) unit = "units";
                        if (Math.Abs(change) != 1)
                        {
                            switch (unit.ToLowerInvariant())
                            {
                                case "pc": case "piece": unit = "pieces"; break;
                                case "roll": unit = "rolls"; break;
                                case "meter": unit = "meters"; break;
                                case "box": unit = "boxes"; break;
                                case "set": unit = "sets"; break;
                            }
                        }
                        summaries[i].Text = action == "Adjusted"
                            ? "Stock " + (change >= 0 ? "increased" : "decreased") + " by " + Math.Abs(change).ToString("N0") + " " + unit
                            : Math.Abs(change).ToString("N0") + " " + unit + " " + action.ToLowerInvariant();
                        details[i].Text = activity.Item_name;
                        dates[i].Text = activity.Movement_date?.ToString("dd MMM, HH:mm") ?? "\u2014";

                        Color fill, ink;
                        PremierTheme.StatusColors(action, out fill, out ink);
                        titles[i].BackColor = fill;
                        titles[i].ForeColor = ink;
                        summaries[i].ForeColor = ink;
                        titles[i].TextAlign = ContentAlignment.MiddleCenter;
                        PremierTheme.Round(titles[i], 6);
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
                string.Format("Showing {0}\u00e2\u20ac\u201c{1} of {2}", itemPage * ItemsPerPage + 1,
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
                control.Width = Math.Max(120, flpInventoryRequests.ClientSize.Width - (int)Math.Round(20 * DeviceDpi / 96.0));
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
            flpInventoryRequests.AutoScrollPosition = Point.Empty;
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

                    Func<int, int> requestPx = value => (int)Math.Round(value * DeviceDpi / 96.0);
                    var button = new Button
                    {
                        Text = string.Empty,
                        AccessibleName = request.Requisition_no + " \u00c2\u00b7 " + request.Requestor_name + " \u00c2\u00b7 " + action,
                        Width = Math.Max(
                            120, flpInventoryRequests.ClientSize.Width - 24),
                        Height = requestPx(132),
                        Margin = new Padding(0, 0, 0, requestPx(12)),
                        Padding = new Padding(requestPx(12)),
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
                        int textWidth = Math.Max(1, button.ClientSize.Width - requestPx(36));
                        TextRenderer.DrawText(paintArgs.Graphics, request.Requisition_no, button.Font,
                            new Rectangle(requestPx(18), requestPx(16), textWidth, requestPx(24)), button.ForeColor, flags);
                        TextRenderer.DrawText(paintArgs.Graphics,
                            request.Requestor_name + " \u00c2\u00b7 " + request.Department_name, button.Font,
                            new Rectangle(requestPx(18), requestPx(41), textWidth, requestPx(24)), button.ForeColor, flags);
                        PremierTheme.DrawBadge(paintArgs.Graphics, request.Status_name, button.Font,
                            new Rectangle(requestPx(14), requestPx(66), textWidth, requestPx(28)));
                        TextRenderer.DrawText(paintArgs.Graphics, action, button.Font,
                            new Rectangle(requestPx(18), requestPx(97), textWidth, requestPx(22)), PremierTheme.Muted, flags);
                    };
                    button.FlatAppearance.BorderSize = 0;
                    button.Cursor = Cursors.Hand;
                    button.Resize += ActionButton_Resize;
                    ActionButton_Resize(button, EventArgs.Empty);
                    button.Click += InventoryRequest_Click;

                    flpInventoryRequests.Controls.Add(button);
                }
                flpInventoryRequests.AutoScrollPosition = Point.Empty;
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
                    accents[i].Visible = false;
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
            if (pnlInventoryCanvas == null || arrangingInventory || DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            arrangingInventory = true;
            Size viewportBeforeLayout = ClientSize;
            SuspendLayout();
            try
            {
                double scale = DeviceDpi / 96.0;
                Func<int, int> px = value => (int)Math.Round(value * scale);
                int width = Math.Max(px(440), ClientSize.Width - px(40));
                int logicalWidth = (int)(width / scale);
                bool side = logicalWidth >= 1180;
                bool stackedCards = logicalWidth < 760;
                int gap = px(16);
                int cardHeight = px(224);
                int top = px(82);
                int left = side ? width - px(340) - gap : width;
                int workTop = top + cardHeight + gap;
                int half = (width - gap) / 2;
                pnlStockAlerts.SetBounds(0, top, stackedCards ? width : half, cardHeight);
                pnlRecentActivity.SetBounds(stackedCards ? 0 : half + gap,
                    stackedCards ? workTop : top, stackedCards ? width : half, cardHeight);
                if (stackedCards) workTop += cardHeight + gap;
                pnlInventoryActions.SetBounds(side ? left + gap : 0, workTop, side ? px(340) : width, px(70));
                int itemsTop = side ? workTop : workTop + px(86);
                int height = Math.Max(px(470), ClientSize.Height - itemsTop - px(40));
                pnlItemsStock.SetBounds(0, itemsTop, left, height);
                pnlNeedsAttention.SetBounds(side ? left + gap : 0, side ? workTop + px(86) : itemsTop + height + gap,
                    side ? px(340) : width, side ? height - px(86) : px(330));
                int canvasHeight = side ? itemsTop + height : pnlNeedsAttention.Bottom;
                var scroll = AutoScrollPosition;
                pnlInventoryCanvas.SetBounds(px(20) + scroll.X, px(20) + scroll.Y, width, canvasHeight);
                AutoScrollMinSize = new Size(0, canvasHeight + px(40));
                lblInventoryTitle.SetBounds(0, 0, Math.Min(px(400), width - px(130)), px(40));
                lblInventorySubtitle.SetBounds(0, px(43), width - px(10), px(24));
                lblActiveItemCount.SetBounds(width - px(130), px(12), px(130), px(24));
                lblItemsStockTitle.SetBounds(px(20), px(18), px(150), px(30));
                bool inline = left >= px(1080);
                var filters = new[] { btnStockAll, btnStockIn, btnStockLow, btnStockOut };
                for (int i = 0; i < filters.Length; i++)
                    filters[i].SetBounds(px((inline ? 180 : 20) + i * 88), px(inline ? 12 : 65), px(82), px(48));
                btnAddItem.SetBounds(left - px(136), px(16), px(116), px(38));
                btnManageCategories.SetBounds(left - px(312), px(16), px(164), px(38));
                int search = inline ? 78 : 128;
                lblSearchItems.SetBounds(px(20), px(search), px(250), px(20));
                txtSearchItems.SetBounds(px(20), px(search + 23), left - px(40), px(27));
                dgvItems.SetBounds(px(20), px(search + 65), left - px(40), height - px(search + 155));
                lblItemsEmpty.SetBounds(px(30), px(search + 118), left - px(60), px(48));
                lblStockExplanation.SetBounds(px(20), height - px(72), left - px(40), px(22));
                lblItemCount.SetBounds(px(20), height - px(38), Math.Max(px(180), left - px(260)), px(24));
                btnPreviousPage.SetBounds(left - px(196), height - px(44), px(90), px(36));
                btnNextPage.SetBounds(left - px(98), height - px(44), px(78), px(36));
                btnReceiveItems.SetBounds(px(16), px(16), px(124), px(38));
                btnInventoryRecords.SetBounds(px(150), px(16), px(174), px(38));
                lblNeedsAttentionTitle.SetBounds(px(20), px(16), pnlNeedsAttention.Width - px(128), px(28));
                btnInventoryRequestsViewAll.SetBounds(pnlNeedsAttention.Width - px(96), px(13), px(76), px(34));
                flpInventoryRequests.SetBounds(px(16), px(58), pnlNeedsAttention.Width - px(32), pnlNeedsAttention.Height - px(74));
                foreach (var panel in new[] { pnlStockAlerts, pnlRecentActivity })
                {
                    var view = panel == pnlStockAlerts ? btnStockAlertsViewAll : btnRecentActivityViewAll;
                    view.SetBounds(panel.Width - px(96), px(13), px(76), px(34));
                }
                var alerts = new[] { pnlStockAlert1, pnlStockAlert2, pnlStockAlert3 };
                var accents = new[] { lblStockAlert1Accent, lblStockAlert2Accent, lblStockAlert3Accent };
                var names = new[] { lblStockAlert1Name, lblStockAlert2Name, lblStockAlert3Name };
                var quantities = new[] { lblStockAlert1Quantity, lblStockAlert2Quantity, lblStockAlert3Quantity };
                var badges = new[] { lblStockAlert1Badge, lblStockAlert2Badge, lblStockAlert3Badge };
                var activities = new[] { pnlActivity1, pnlActivity2, pnlActivity3 };
                var titles = new[] { lblActivity1Title, lblActivity2Title, lblActivity3Title };
                var details = new[] { lblActivity1Item, lblActivity2Item, lblActivity3Item };
                var dates = new[] { lblActivity1Date, lblActivity2Date, lblActivity3Date };
                for (int i = 0; i < 3; i++)
                {
                    alerts[i].SetBounds(px(20), px(54 + i * 44), pnlStockAlerts.Width - px(40), px(36));
                    accents[i].SetBounds(0, px(8), px(3), px(28));
                    accents[i].Text = string.Empty;
                    int statusWidth = px(106);
                    int quantityWidth = px(128);
                    int statusLeft = alerts[i].Width - statusWidth;
                    int quantityLeft = statusLeft - quantityWidth - px(12);
                    names[i].SetBounds(0, px(4), Math.Max(px(64), quantityLeft - px(12)), px(26));
                    names[i].AutoEllipsis = true;
                    names[i].TextAlign = ContentAlignment.MiddleLeft;
                    quantities[i].SetBounds(quantityLeft, px(4), quantityWidth, px(26));
                    quantities[i].TextAlign = ContentAlignment.MiddleLeft;
                    badges[i].SetBounds(statusLeft, px(4), statusWidth, px(26));
                    PremierTheme.Round(badges[i], px(6));
                    activities[i].SetBounds(px(20), px(54 + i * 48), pnlRecentActivity.Width - px(40), px(48));
                    int dateLeft = activities[i].Width - px(122);
                    int badgeLeft = dateLeft - px(112);
                    int infoWidth = Math.Max(px(80), badgeLeft - px(16));
                    int itemWidth = (int)(infoWidth * 0.56);
                    details[i].SetBounds(0, px(10), itemWidth, px(26));
                    details[i].TextAlign = ContentAlignment.MiddleLeft;
                    var summary = new[] { lblActivity1Summary, lblActivity2Summary, lblActivity3Summary }[i];
                    summary.SetBounds(itemWidth + px(8), px(10), Math.Max(px(40), infoWidth - itemWidth - px(8)), px(26));
                    titles[i].SetBounds(badgeLeft, px(10), px(100), px(26));
                    PremierTheme.Round(titles[i], px(6));
                    dates[i].SetBounds(dateLeft, px(10), px(122), px(26));
                    dates[i].TextAlign = ContentAlignment.MiddleRight;


                }
                lblStockAlertsHint.SetBounds(px(20), px(194), pnlStockAlerts.Width - px(40), px(22));
                Requests_SizeChanged(this, EventArgs.Empty);
            }
            finally { ResumeLayout(true); arrangingInventory = false; }
            PerformLayout();
            if (viewportBeforeLayout != ClientSize) InventoryControl_Resize(this, EventArgs.Empty);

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
            LoadItems();
            LoadStockAlerts();
            LoadInventoryRequests();
            LoadRecentActivity();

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
            LoadItems();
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
            LoadItems();
            LoadStockAlerts();
            LoadInventoryRequests();
            LoadRecentActivity();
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
