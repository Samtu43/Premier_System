using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class DashboardOverview : UserControl
    {
        public DashboardOverview()
        {
            InitializeComponent();
            // Keep the Designer's compact metric captions and large value sizes.
            // ApplyPalette colors controls without replacing their configured fonts.
            PremierTheme.ApplyPalette(this);
            ApplyMetricCardStyle();
            movementsGrid.Rows.Add("—", "Sample inventory item", "Receipt", "+12", "48", "Warehouse");
            Load += (sender, e) => LoadDashboard();
        }

        internal void ApplyMetricCardStyle()
        {
            foreach (var card in new[] { metricActiveCard, metricUnitsCard, metricLowStockCard, metricMovementsCard })
            {
                card.BackColor = System.Drawing.Color.White;
                card.BorderStyle = BorderStyle.FixedSingle;
            }

            activeAccent.BackColor = System.Drawing.Color.FromArgb(30, 144, 255);
            unitsAccent.BackColor = System.Drawing.Color.FromArgb(0, 191, 255);
            lowStockAccent.BackColor = System.Drawing.Color.FromArgb(135, 206, 235);
            movementsAccent.BackColor = System.Drawing.Color.FromArgb(100, 149, 237);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshDashboard();
        }

        internal void RefreshDashboard()
        {
            LoadDashboard();
        }

        private void LoadDashboard()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            try
            {
                using (var db = new premier_dbDataContext(Properties.Settings.Default.PremierDBConnectionString))
                {
                    var inventory = db.Inventory.Where(x => x.Items.Is_active).ToList();
                    totalItemsValue.Text = inventory.Count.ToString("N0");
                    stockUnitsValue.Text = inventory.Sum(x => x.Quantity_on_hand).ToString("N0");
                    lowStockValue.Text = inventory.Count(x => x.Quantity_on_hand <= x.Items.Reorder_point).ToString("N0");
                    var today = DateTime.Today;
                    todayMovementValue.Text = db.Inventory_movement.Count(x =>
                        x.Movement_date >= today && x.Movement_date < today.AddDays(1)).ToString("N0");

                    var openPurchaseOrders = db.Purchase_orders.Count(order =>
                        order.Status == "Open" || order.Status == "Partially Delivered");
                    var receiptChanges = db.Inventory_movement
                        .Where(movement => movement.Movement_type == "RECEIPT")
                        .Select(movement => movement.Quantity_change)
                        .ToList();
                    var issuanceChanges = db.Inventory_movement
                        .Where(movement => movement.Movement_type == "ISSUANCE")
                        .Select(movement => movement.Quantity_change)
                        .ToList();
                    var departmentsServed = db.Inventory_movement
                        .Where(movement => movement.Movement_type == "ISSUANCE" && movement.Inventory_issuance_details != null)
                        .Select(movement => movement.Inventory_issuance_details.Inventory_issuances.Requisitions.Department_id)
                        .Distinct()
                        .Count();

                    lblSupplierDetail.Text = openPurchaseOrders.ToString("N0") + " open purchase orders";
                    lblReceivingDetail.Text = receiptChanges.Count.ToString("N0") + " receipts / " +
                        receiptChanges.Where(quantity => quantity > 0).Sum(quantity => (long)quantity).ToString("N0") + " units";
                    lblStockDetail.Text = inventory.Sum(item => (long)item.Quantity_on_hand).ToString("N0") + " units on hand";
                    lblIssuanceDetail.Text = issuanceChanges.Count.ToString("N0") + " issues / " +
                        issuanceChanges.Where(quantity => quantity < 0).Sum(quantity => -(long)quantity).ToString("N0") + " units";
                    lblDepartmentDetail.Text = departmentsServed.ToString("N0") + " departments served";

                    var recent = db.Inventory_movement.OrderByDescending(x => x.Movement_date).Take(12)
                        .Select(x => new
                        {
                            Movement_date = x.Movement_date,
                            Item_name = x.Items.Item_name,
                            Movement_type = x.Movement_type,
                            Quantity_change = x.Quantity_change,
                            Quantity_after = x.Quantity_after,
                            Performed_by_name = x.Users.Full_name
                        }).ToList();
                    movementsGrid.DataSource = recent;
                    statusLabel.Text = recent.Count + " latest records";
                }
            }
            catch (SqlException)
            {
                statusLabel.Text = "Database unavailable";
                movementsGrid.DataSource = null;
                SetFlowUnavailable();
            }
            catch (InvalidOperationException)
            {
                statusLabel.Text = "Could not load dashboard data";
                movementsGrid.DataSource = null;
                SetFlowUnavailable();
            }
        }

        private void SetFlowUnavailable()
        {
            lblSupplierDetail.Text = "Data unavailable";
            lblReceivingDetail.Text = "Data unavailable";
            lblStockDetail.Text = "Data unavailable";
            lblIssuanceDetail.Text = "Data unavailable";
            lblDepartmentDetail.Text = "Data unavailable";
        }
    }
}
