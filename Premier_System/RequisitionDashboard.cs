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
        private readonly RequisitionRepository repository = new RequisitionRepository();
        private readonly PurchaseOrderRepository purchaseOrderRepository = new PurchaseOrderRepository();

        public RequisitionDashboard()
        {
            InitializeComponent();
            PremierTheme.EnableRowHover(dgvRequisitions);
            // Preserve the compact card captions configured in the Designer.
            PremierTheme.ApplyPalette(this);
            foreach (var button in new[] { btnNewRequisition, btnClearFilter })
            {
                button.Resize += (sender, e) => SetRoundedRegion(button);
                SetRoundedRegion(button);
            }
            ConfigureCards();
            dgvLowStockItems.Rows.Add("No low stock items", "", "");
            dgvOpenPurchaseOrders.Rows.Add("No open purchase orders", "", "");
            if (IsDesignSurface())
            {
                lblCardPendingCount.Text = "12";
                lblCardRevisionCount.Text = "3";
                lblCardApprovedCount.Text = "8";
                lblCardProcurementCount.Text = "5";
                return;
            }

            requisitions.Columns.Add("RequisitionId", typeof(int));
            requisitions.Columns.Add("RequisitionNo");
            requisitions.Columns.Add("Requestor");
            requisitions.Columns.Add("Department");
            requisitions.Columns.Add("Date");
            requisitions.Columns.Add("Status");
            dgvRequisitions.DataSource = requisitions;
            dgvRequisitions.Columns["RequisitionId"].Visible = false;
            dgvRequisitions.Columns.Add(GridActionIcon.CreateEditColumn());
            dgvRequisitions.Columns["EditAction"].DisplayIndex = 0;
            dgvRequisitions.CellContentClick += dgvRequisitions_EditClick;
            cboStatusFilter.SelectedIndex = 0;
            LoadRequisitions();
            LoadInventorySummary();
            if (UserSession.IsRequestor)
            {
                lblDashboardTitle.Text = "My requisitions";
                purchaseOrdersCard.Visible = false;
                tlpSummaryCards.ColumnStyles[0].Width = 100F;
                tlpSummaryCards.ColumnStyles[1].Width = 0F;
            }
            else LoadPurchaseOrderSummary();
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
            ConfigureCard(pnlCardPending, lblCardPendingTitle, lblCardPendingCount, "Pending");
            ConfigureCard(pnlCardRevision, lblCardRevisionTitle, lblCardRevisionCount, "For Revision");
            ConfigureCard(pnlCardApproved, lblCardApprovedTitle, lblCardApprovedCount, "Approved");
            ConfigureCard(pnlCardProcurement, lblCardProcurementTitle, lblCardProcurementCount, "For Procurement");

            pnlCardPending.Click += FilterCard_Click;
            pnlCardRevision.Click += FilterCard_Click;
            pnlCardApproved.Click += FilterCard_Click;
            pnlCardProcurement.Click += FilterCard_Click;
        }

        private static bool IsDesignSurface()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime;
        }

        private void ConfigureCard(Panel card, Label titleLabel, Label count, string title)
        {
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.None;
            card.Tag = title;
            card.Cursor = Cursors.Hand;

            titleLabel.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            titleLabel.ForeColor = PremierTheme.Ink;
            titleLabel.Location = new Point(10, 8);
            titleLabel.Text = title;
            titleLabel.Cursor = Cursors.Hand;
            titleLabel.Click += (sender, e) => FilterCard_Click(card, e);

            count.AutoSize = true;
            count.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            count.ForeColor = PremierTheme.Ink;
            count.Location = new Point(10, 32);
            count.Text = "0";
            count.Cursor = Cursors.Hand;
            count.Click += (sender, e) => FilterCard_Click(card, e);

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
            var grid = dgvLowStockItems;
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
            var grid = dgvOpenPurchaseOrders;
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

        private void dgvRequisitions_EditClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgvRequisitions.Columns[e.ColumnIndex].Name != "EditAction") return;
            dgvRequisitions_CellDoubleClick(sender, e);
        }
    }
}
