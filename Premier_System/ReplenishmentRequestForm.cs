using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Premier_System
{
    public partial class ReplenishmentRequestForm : Form
    {
        private List<ReplenishmentItem> selectedItems =
            new List<ReplenishmentItem>();

        public ReplenishmentRequestForm()
        {
            InitializeComponent();
            PremierTheme.Apply(this);
            btnSubmitToPurchasing.Click += btnSubmitToPurchasing_Click;
        }

        public ReplenishmentRequestForm(List<ReplenishmentItem> items)
            : this()
        {
            selectedItems = items ?? new List<ReplenishmentItem>();
            LoadSelectedItems();
        }

        public ReplenishmentRequestForm(ReplenishmentItem item)
    : this(item == null
        ? new List<ReplenishmentItem>()
        : new List<ReplenishmentItem> { item })
        {
        }

        //________
        // LOADS
        //________

        private void LoadSelectedItems()
        {
            dgvReplenishmentItems.Rows.Clear();

            foreach (ReplenishmentItem item in selectedItems)
            {
                int rowIndex = dgvReplenishmentItems.Rows.Add(
                    item.ItemName,
                    item.Available,
                    item.Unit,
                    0);

                // Keep the database item ID with this grid row.
                dgvReplenishmentItems.Rows[rowIndex].Tag = item.ItemId;
            }

            bool hasItems = selectedItems.Count > 0;

            dgvReplenishmentItems.Visible = hasItems;
            lblRequestItemsEmpty.Visible = !hasItems;
            btnSubmitToPurchasing.Enabled = hasItems;

            lblRequestedBy.Text = UserSession.Current == null
                ? "Requested by: —"
                : "Requested by: " + UserSession.Current.FullName;
        }

        //________
        // BUTTONS
        //________

        private void btnSubmitToPurchasing_Click(object sender, EventArgs e)
        {
            if (QuantityEditorHasPendingChanges())
            {
                MessageBox.Show(this, "Click Set Quantity or Set Quantities to apply the entered values before continuing.");
                return;
            }

            dgvReplenishmentItems.EndEdit();

            if (UserSession.Current == null)
            {
                MessageBox.Show(this, "Please sign in again.");
                return;
            }

            if (cboReplenishmentReason.SelectedItem == null)
            {
                MessageBox.Show(this, "Select a reason.");
                cboReplenishmentReason.Focus();
                return;
            }

            var linesXml = new XElement("Lines");

            foreach (DataGridViewRow row in dgvReplenishmentItems.Rows)
            {
                if (row.IsNewRow)
                    continue;

                if (!int.TryParse(
                        Convert.ToString(
                            row.Cells["colRequestQuantity"].Value),
                        out int quantity) ||
                    quantity <= 0)
                {
                    MessageBox.Show(
                        this,
                        "Enter a quantity greater than zero for each item.");

                    dgvReplenishmentItems.CurrentCell =
                        row.Cells["colRequestQuantity"];
                    return;
                }

                if (row.Tag == null ||
                    !int.TryParse(Convert.ToString(row.Tag), out int itemId))
                {
                    MessageBox.Show(
                        this,
                        "An item ID is missing. Close this form and select the alert again.");
                    return;
                }

                linesXml.Add(
                    new XElement("Line",
                        new XElement("ItemId", itemId),
                        new XElement("Quantity", quantity)));
            }

            if (!linesXml.HasElements)
            {
                MessageBox.Show(this, "There are no items to submit.");
                return;
            }

            string remarks = cboReplenishmentReason.Text;

            if (!string.IsNullOrWhiteSpace(txtReplenishmentRemarks.Text))
            {
                remarks += " - " + txtReplenishmentRemarks.Text.Trim();
            }

            try
            {
                using (var connection = new SqlConnection(
                    Properties.Settings.Default.PremierDBConnectionString))
                using (var command = new SqlCommand(
                    "dbo.usp_inventory_replenishment_submit",
                    connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@requested_by", SqlDbType.Int).Value =
                        UserSession.Current.UserId;

                    command.Parameters.Add("@lines_xml", SqlDbType.Xml).Value =
                        linesXml.ToString(SaveOptions.DisableFormatting);

                    command.Parameters.Add("@remarks", SqlDbType.VarChar, 500).Value =
                        string.IsNullOrWhiteSpace(remarks)
                            ? (object)DBNull.Value
                            : remarks;

                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            MessageBox.Show(
                                this,
                                "The database did not return a purchase request number.");
                            return;
                        }

                        string prNumber =
                            Convert.ToString(reader["pr_number"]);

                        MessageBox.Show(
                            this,
                            "Replenishment " + Convert.ToString(reader["replenishment_no"]) + " submitted to Purchasing as " + prNumber,
                            "Replenishment submitted",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        DialogResult = DialogResult.OK;
                        Close();
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    this,
                    ex.Message,
                    "Replenishment submission",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void QuantitySelectionChanged(object sender, EventArgs e)
        {
            if (numItemQuantity == null) return;
            var row = dgvReplenishmentItems.CurrentRow;
            bool usable = row != null && !row.IsNewRow;
            btnSetQuantity.Enabled = usable;
            numItemQuantity.Enabled = usable;
            if (!usable) { lblQuantityItem.Text = "Select an item to set its quantity."; return; }
            lblQuantityItem.Text = "Selected item: " + Convert.ToString(row.Cells["colRequestItem"].Value);
            numItemQuantity.Maximum = int.MaxValue;
            numItemQuantity.Value = Math.Max(0, Math.Min(numItemQuantity.Maximum, Convert.ToDecimal(row.Cells["colRequestQuantity"].Value ?? 0)));
        }

        private void SetItemQuantity_Click(object sender, EventArgs e)
        {
            var row = dgvReplenishmentItems.CurrentRow;
            if (row == null || row.IsNewRow || !btnSetQuantity.Enabled) return;
            if (!ValidateChildren()) return;
            if (numItemQuantity.Value < 1) { MessageBox.Show(this, "Request quantity must be greater than zero."); return; }
            row.Cells["colRequestQuantity"].Value = (int)numItemQuantity.Value;
            dgvReplenishmentItems.EndEdit();
            if (dgvReplenishmentItems.DataSource != null) BindingContext[dgvReplenishmentItems.DataSource].EndCurrentEdit();
        }

        private bool QuantityEditorHasPendingChanges()
        {
            var row = dgvReplenishmentItems.CurrentRow;
            if (row == null || row.IsNewRow || !btnSetQuantity.Enabled) return false;
            return numItemQuantity.Value != Convert.ToDecimal(row.Cells["colRequestQuantity"].Value ?? 0);
        }
    }
}
