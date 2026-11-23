using System;
using System.Collections.Generic;
using System.Linq;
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

            Load += StockAlertsForm_Load;
            dgvStockAlerts.CurrentCellDirtyStateChanged +=
                dgvStockAlerts_CurrentCellDirtyStateChanged;
        }

        private void StockAlertsForm_Load(object sender, EventArgs e)
        {
            cboAlertStatus.SelectedIndex = 0;
            LoadStockAlerts();
        }

        private void LoadStockAlerts()
        {
            try
            {
                var alerts = db.Usp_items_get(null, null, true, true).ToList();

                dgvStockAlerts.Rows.Clear();

                foreach (var item in alerts)
                {
                    int row = dgvStockAlerts.Rows.Add(
    false,       // colSelect
    null,        // colAlertItemId
    item.Item_name,
    item.Available_qty,
    item.Unit_of_measure,
    item.Reorder_point,
    item.Available_qty <= 0 ? "Out of stock" : "Low stock");

                    dgvStockAlerts.Rows[row].Cells["colAlertItemId"].Value =
                        item.Item_id;
                }

                lblAlertsEmpty.Visible = alerts.Count == 0;
                lblAlertsEmpty.Text = alerts.Count == 0
                    ? "No stock alerts to display."
                    : string.Empty;

                UpdateSelectionDisplay();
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
            if (e.RowIndex >= 0 &&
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
