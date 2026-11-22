using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class RequisitionDashboard : UserControl
    {
        private readonly DataTable requisitions = new DataTable();
        private readonly Panel lowStockCard;
        private readonly Panel purchaseOrdersCard;
        private readonly RequisitionRepository repository = new RequisitionRepository();
        private readonly PurchaseOrderRepository purchaseOrderRepository = new PurchaseOrderRepository();

        public RequisitionDashboard()
        {
            InitializeComponent();
            foreach (var button in new[] { btnNewRequisition, btnClearFilter })
            {
                button.Resize += (sender, e) => SetRoundedRegion(button);
                SetRoundedRegion(button);
            }
            lowStockCard = CreateSummaryCard("Low Stock Items", "Item", "Available", "Reorder", "No low stock items");
            purchaseOrdersCard = CreateSummaryCard("Open Purchase Orders", "PO No.", "Supplier", "Status", "No open purchase orders");
            Controls.Add(lowStockCard);
            Controls.Add(purchaseOrdersCard);
            ConfigureCards();
            Resize += (sender, e) => LayoutCards();
            requisitions.Columns.Add("RequisitionId", typeof(int));
            requisitions.Columns.Add("RequisitionNo");
            requisitions.Columns.Add("Requestor");
            requisitions.Columns.Add("Department");
            requisitions.Columns.Add("Date");
            requisitions.Columns.Add("Status");
            dgvRequisitions.DataSource = requisitions;
            dgvRequisitions.Columns["RequisitionId"].Visible = false;
            cboStatusFilter.SelectedIndex = 0;
            LoadRequisitions();
            LoadInventorySummary();
            LoadPurchaseOrderSummary();
            RefreshRequisitionView();
        }

        private static void SetRoundedRegion(Control control)
        {
            if (control.Width < 2 || control.Height < 2) return;
            const int diameter = 12;
            using (var path = new GraphicsPath())
            {
                var bounds = new Rectangle(0, 0, control.Width, control.Height);
                path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
                path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
                path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
                path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();
                var oldRegion = control.Region;
                control.Region = new Region(path);
                if (oldRegion != null) oldRegion.Dispose();
            }
        }

        private void ConfigureCards()
        {
            ConfigureCard(pnlCardPending, lblCardPendingCount, "Pending");
            ConfigureCard(pnlCardRevision, lblCardRevisionCount, "For Revision");
            ConfigureCard(pnlCardApproved, lblCardApprovedCount, "Approved");
            ConfigureCard(pnlCardProcurement, lblCardProcurementCount, "For Procurement");

            pnlCardPending.Click += FilterCard_Click;
            pnlCardRevision.Click += FilterCard_Click;
            pnlCardApproved.Click += FilterCard_Click;
            pnlCardProcurement.Click += FilterCard_Click;
            LayoutCards();
        }

        private void LayoutCards()
        {
            const int left = 20;
            const int gap = 10;
            const int right = 20;
            var cards = new[] { pnlCardPending, pnlCardRevision, pnlCardApproved, pnlCardProcurement };
            var cardWidth = Math.Max(128, (ClientSize.Width - left - right - gap * (cards.Length - 1)) / cards.Length);

            for (var i = 0; i < cards.Length; i++)
            {
                cards[i].Location = new Point(left + i * (cardWidth + gap), 65);
                cards[i].Size = new Size(cardWidth, 74);
            }

            const int panelGap = 12;
            const int panelTop = 154;
            const int panelHeight = 136;
            var panelWidth = Math.Max(100, (ClientSize.Width - left - right - panelGap) / 2);
            lowStockCard.SetBounds(left, panelTop, panelWidth, panelHeight);
            purchaseOrdersCard.SetBounds(left + panelWidth + panelGap, panelTop, panelWidth, panelHeight);
            LayoutSummaryGrid(lowStockCard, panelWidth, panelHeight);
            LayoutSummaryGrid(purchaseOrdersCard, panelWidth, panelHeight);

            panelTable.SetBounds(left, panelTop + panelHeight + 12,
                Math.Max(100, ClientSize.Width - left - right),
                Math.Max(100, ClientSize.Height - (panelTop + panelHeight + 12) - 20));
        }

        private Panel CreateSummaryCard(string title, string firstColumn, string secondColumn, string thirdColumn, string emptyMessage)
        {
            var card = new Panel { BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            var heading = new Label
            {
                AutoSize = true,
                Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(102, 153, 204),
                Location = new Point(12, 10),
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
                ColumnHeadersHeight = 25,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                EnableHeadersVisualStyles = false,
                Location = new Point(12, 36),
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(102, 153, 204);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 239, 246);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(43, 53, 61);
            grid.RowTemplate.Height = 24;
            grid.Columns.Add("First", firstColumn);
            grid.Columns.Add("Second", secondColumn);
            grid.Columns.Add("Third", thirdColumn);
            grid.Rows.Add(emptyMessage, "", "");
            card.Controls.Add(heading);
            card.Controls.Add(grid);
            return card;
        }

        private static void LayoutSummaryGrid(Panel card, int width, int height)
        {
            foreach (Control control in card.Controls)
            {
                var grid = control as DataGridView;
                if (grid != null)
                    grid.SetBounds(12, 36, Math.Max(76, width - 26), Math.Max(40, height - 46));
            }
        }

        private void ConfigureCard(Panel card, Label count, string title)
        {
            card.BackColor = Color.White;
            card.Name = "card" + title.Replace(" ", "");
            card.Tag = title;
            card.Cursor = Cursors.Hand;

            var titleLabel = new Label();
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(83, 93, 100);
            titleLabel.Location = new Point(10, 10);
            titleLabel.Text = title;
            titleLabel.Cursor = Cursors.Hand;
            titleLabel.Click += (sender, e) => FilterCard_Click(card, e);

            count.AutoSize = true;
            count.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            count.ForeColor = Color.FromArgb(43, 53, 61);
            count.Location = new Point(10, 32);
            count.Text = "0";
            count.Cursor = Cursors.Hand;
            count.Click += (sender, e) => FilterCard_Click(card, e);

            card.Controls.Add(titleLabel);
            card.Controls.Add(count);
        }

        private void btnNewRequisition_Click(object sender, EventArgs e)
        {
            using (var form = new RequisitionForm())
                if (form.ShowDialog(FindForm()) == DialogResult.OK) LoadRequisitions();
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cboStatusFilter.SelectedIndex = 0;
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            RefreshRequisitionView();
        }

        private void FilterCard_Click(object sender, EventArgs e)
        {
            var card = sender as Panel;
            if (card == null) return;
            cboStatusFilter.SelectedItem = card.Tag.ToString();
        }

        private void RefreshRequisitionView()
        {
            var search = txtSearch.Text.Trim().Replace("'", "''");
            var status = cboStatusFilter.SelectedItem as string;
            var filters = new System.Collections.Generic.List<string>();
            if (!String.IsNullOrEmpty(status) && status != "All statuses")
                filters.Add("Status = '" + status.Replace("'", "''") + "'");
            if (!String.IsNullOrEmpty(search))
                filters.Add("(RequisitionNo LIKE '%" + search + "%' OR Requestor LIKE '%" + search + "%' OR Department LIKE '%" + search + "%')");

            requisitions.DefaultView.RowFilter = String.Join(" AND ", filters);
            lblCardPendingCount.Text = requisitions.Select("Status = 'Pending'").Length.ToString();
            lblCardRevisionCount.Text = requisitions.Select("Status = 'For Revision'").Length.ToString();
            lblCardApprovedCount.Text = requisitions.Select("Status = 'Approved'").Length.ToString();
            lblCardProcurementCount.Text = requisitions.Select("Status = 'For Procurement'").Length.ToString();
        }

        private void LoadRequisitions()
        {
            try
            {
                var data = repository.GetRequisitions();
                requisitions.Rows.Clear();
                foreach (DataRow row in data.Rows)
                    requisitions.Rows.Add(row["requisition_id"], row["requisition_no"], row["requestor_name"], row["department_name"],
                        Convert.ToDateTime(row["request_date"]).ToShortDateString(), row["status_name"]);
                RefreshRequisitionView();
            }
            catch (Exception ex)
            {
                MessageBox.Show(FindForm(), "Could not load requisitions. Check the PremierDB connection and database scripts.\n\n" + ex.Message,
                    "Database connection", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadInventorySummary()
        {
            var grid = lowStockCard.Controls.OfType<DataGridView>().First();
            try
            {
                var items = repository.GetItems();
                grid.Rows.Clear();
                foreach (DataRow item in items.Rows)
                {
                    if (item["available_qty"] == DBNull.Value || item["reorder_point"] == DBNull.Value ||
                        Convert.ToDecimal(item["available_qty"]) > Convert.ToDecimal(item["reorder_point"])) continue;
                    grid.Rows.Add(item["item_name"], item["available_qty"], item["reorder_point"]);
                }
                if (grid.Rows.Count == 0) grid.Rows.Add("No low stock items", "", "");
            }
            catch (Exception ex)
            {
                grid.Rows.Clear();
                grid.Rows.Add("Inventory unavailable", "", "");
                grid.Rows[0].Cells[0].ToolTipText = ex.Message;
            }
        }

        private void LoadPurchaseOrderSummary()
        {
            var grid = purchaseOrdersCard.Controls.OfType<DataGridView>().First();
            try
            {
                var orders = purchaseOrderRepository.GetPurchaseOrders();
                var openOrders = orders.AsEnumerable()
                    .Where(order => String.Equals(Convert.ToString(order["status"]), "Open", StringComparison.OrdinalIgnoreCase))
                    .ToList();
                grid.Rows.Clear();
                foreach (var order in openOrders)
                    grid.Rows.Add(order["po_number"], order["supplier_name"], order["status"]);
                if (grid.Rows.Count == 0) grid.Rows.Add("No open purchase orders", "", "");
            }
            catch (Exception ex)
            {
                grid.Rows.Clear();
                grid.Rows.Add("Purchasing unavailable", "", "");
                grid.Rows[0].Cells[0].ToolTipText = ex.Message;
            }
        }

        private void dgvRequisitions_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var id = Convert.ToInt32(dgvRequisitions.Rows[e.RowIndex].Cells["RequisitionId"].Value);
            using (var form = new RequisitionForm(id))
                if (form.ShowDialog(FindForm()) == DialogResult.OK) LoadRequisitions();
        }
    }
}
