using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.ComponentModel;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class StockAlertsForm : Form
    {
        private readonly premier_dbDataContext db =
            new premier_dbDataContext(
                Properties.Settings.Default.PremierDBConnectionString);

        public StockAlertsForm()
        {
            InitializeComponent();
            PremierTheme.Apply(this);

            txtSearchItems.TextChanged += FilterAlerts;
            cboAlertStatus.SelectedIndexChanged += FilterAlerts;
            Load += StockAlertsForm_Load;
            dgvStockAlerts.CurrentCellDirtyStateChanged +=
                dgvStockAlerts_CurrentCellDirtyStateChanged;
        }

        private void StockAlertsForm_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            cboAlertStatus.SelectedIndex = 0;
            LoadStockAlerts();
        }

        private void FilterAlerts(object sender, EventArgs e)
        {
            string query = txtSearchItems.Text.Trim();
            foreach (DataGridViewRow row in dgvStockAlerts.Rows)
            {
                var item = row.Tag as Usp_items_getResult;
                if (item == null) continue;
                string status = item.Available_qty <= 0 ? "Out of stock" : "Low stock";
                row.Visible = (cboAlertStatus.SelectedIndex <= 0 || status == cboAlertStatus.Text) &&
                    (query.Length == 0 || (item.Item_name ?? "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                     (item.Item_code ?? "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0);
            }
            UpdateSelectionDisplay();
        }

        private void LoadStockAlerts()
        {
            try
            {
                var alerts = db.Usp_items_get(null, null, true, true).ToList();

                var progress = new InventoryRecordsRepository().ReplenishmentProgress().Rows
                    .Cast<DataRow>().ToDictionary(request => Convert.ToInt32(request["item_id"]));
                dgvStockAlerts.Rows.Clear();

                foreach (var item in alerts)
                {
                    int index = dgvStockAlerts.Rows.Add();
                    var row = dgvStockAlerts.Rows[index];
                    row.Tag = item;
                    row.Cells["colSelect"].Value = false;
                    row.Cells["colAlertItemId"].Value = item.Item_id;
                    row.Cells["colAlertItem"].Value = item.Item_name;
                    row.Cells["colAlertAvailable"].Value = item.Available_qty;
                    row.Cells["colAlertUnit"].Value = item.Unit_of_measure;
                    row.Cells["colAlertReorderPoint"].Value = item.Reorder_point;
                    row.Cells["colAlertStatus"].Value = item.Available_qty <= 0 ? "Out of stock" : "Low stock";
                    var cell = row.Cells["colReplenishmentStatus"];
                    DataRow request;
                    if (item.Item_id.HasValue && progress.TryGetValue(item.Item_id.Value, out request))
                    {
                        cell.Value = Convert.ToString(request["progress"]);
                        cell.ToolTipText = "RQ: " + Convert.ToString(request["replenishment_no"]) +
                            "\nPR: " + Convert.ToString(request["pr_number"]) +
                            "\nRequested: " + Convert.ToString(request["requested_quantity"]) + " " + item.Unit_of_measure +
                            "\nAccepted for this request: " + Convert.ToString(request["accepted_quantity"]) +
                            "\nOpen replenishment requests for this item: " + Convert.ToString(request["active_requests"]);
                    }
                    else
                    {
                        cell.Value = "Not requested";
                        cell.ToolTipText = "No inventory replenishment request has been submitted for this item.";
                        cell.Style.ForeColor = PremierTheme.Muted;
                    }
                }

                lblAlertsEmpty.Visible = alerts.Count == 0;
                lblAlertsEmpty.Text = alerts.Count == 0
                    ? "No stock alerts to display."
                    : string.Empty;

                FilterAlerts(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                lblAlertsEmpty.Visible = true;
                lblAlertsEmpty.Text = "Unable to load stock alerts.";

                MessageBox.Show(this, ex.Message, "Stock alerts",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvStockAlerts_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvStockAlerts.IsCurrentCellDirty)
                dgvStockAlerts.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgvStockAlerts_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 &&
                dgvStockAlerts.Columns[e.ColumnIndex].Name == "colSelect")
                UpdateSelectionDisplay();
        }

        private void UpdateSelectionDisplay()
        {
            int count = dgvStockAlerts.Rows
                .Cast<DataGridViewRow>()
                .Count(row => Convert.ToBoolean(row.Cells["colSelect"].Value ?? false));

            lblSelectedCount.Text = count + " item(s) selected";
            btnRequestReplenishment.Enabled = count > 0;
        }

        private void btnRequestReplenishment_Click(object sender, EventArgs e)
        {
            var selected = new List<ReplenishmentItem>();

            foreach (DataGridViewRow row in dgvStockAlerts.Rows)
            {
                if (!Convert.ToBoolean(row.Cells["colSelect"].Value ?? false))
                    continue;

                selected.Add(new ReplenishmentItem
                {
                    ItemId = Convert.ToInt32(row.Cells["colAlertItemId"].Value),
                    ItemName = Convert.ToString(row.Cells["colAlertItem"].Value),
                    Available = Convert.ToInt32(row.Cells["colAlertAvailable"].Value),
                    Unit = Convert.ToString(row.Cells["colAlertUnit"].Value)
                });
            }

            if (selected.Count == 0)
            {
                MessageBox.Show(this, "Select at least one item.");
                return;
            }

            using (var form = new ReplenishmentRequestForm(selected))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                    LoadStockAlerts();
            }
        }

        private void dgvStockAlerts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
