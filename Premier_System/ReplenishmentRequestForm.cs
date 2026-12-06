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
        private readonly int revisionId;
        private DateTime? expectedReviewedAt;
        private bool syncingQuantityEditor;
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

        internal ReplenishmentRequestForm(int purchaseRequestId) : this()
        {
            UserSession.Require(UserSession.CanManageStock);
            var repository = new InventoryRecordsRepository();
            var header = repository.Details(InventoryRecordType.ReplenishmentRequests, purchaseRequestId).Header.Rows[0];
            if (Convert.ToString(header["Status"]) != "Returned")
                throw new InvalidOperationException("Only Returned replenishment requests can be revised.");
            revisionId = purchaseRequestId;
            expectedReviewedAt = header.IsNull("_reviewed_on") ? (DateTime?)null : Convert.ToDateTime(header["_reviewed_on"]);
            var items = repository.RevisionItems(purchaseRequestId);
            foreach (DataRow item in items.Rows)
                selectedItems.Add(new ReplenishmentItem { ItemId = Convert.ToInt32(item["_item_id"]),
                    ItemName = Convert.ToString(item["Item"]), Unit = Convert.ToString(item["Unit"]),
                    Available = Convert.ToInt32(item["Available"]) });
            LoadSelectedItems();
            syncingQuantityEditor = true;
            for (int i = 0; i < items.Rows.Count; i++)
                dgvReplenishmentItems.Rows[i].Cells["colRequestQuantity"].Value = items.Rows[i]["Quantity"];
            syncingQuantityEditor = false;
            QuantitySelectionChanged(this, EventArgs.Empty);
            Text = "Revise replenishment - " + Convert.ToString(header["RQ Number"]);
            lblTitle.Text = "Revise replenishment";
            lblSubtitle.Text = Convert.ToString(header["RQ Number"]) + " / " + Convert.ToString(header["PR Number"]);
            txtReturnReason.Text = "Purchasing return reason: " + Convert.ToString(header["Review Remarks"]);
            int returnSpace = (int)Math.Round(52 * DeviceDpi / 96.0);
            dgvReplenishmentItems.Top += returnSpace;
            dgvReplenishmentItems.Height -= returnSpace;
            pnlReturnReason.Visible = true;
            string remarks = Convert.ToString(header["Request Remarks"]);
            bool matched = false;
            foreach (object reason in cboReplenishmentReason.Items)
            {
                string name = Convert.ToString(reason);
                if (remarks == name || remarks.StartsWith(name + " - ", StringComparison.Ordinal))
                {
                    cboReplenishmentReason.SelectedItem = reason;
                    txtReplenishmentRemarks.Text = remarks.Length == name.Length ? "" : remarks.Substring(name.Length + 3);
                    matched = true;
                    break;
                }
            }
            if (!matched) { cboReplenishmentReason.SelectedItem = "Other"; txtReplenishmentRemarks.Text = remarks; }
            lblRequestedBy.Text = "Originally requested by: " + Convert.ToString(header["Requested By"]);
            lblRequestNotice.Text = "Select an item and revise its quantity below the table. Resubmission keeps the same RQ/PR; Purchasing reviews prices again.";
            btnSubmitToPurchasing.Text = "Resubmit to Purchasing";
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
            if (!ValidateChildren() || !UpdateRequestQuantity())
            {
                MessageBox.Show(this, "Enter a non-negative whole-number request quantity.");
                numItemQuantity.Focus();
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

            if (remarks.Length > 500)
            {
                MessageBox.Show(this, "Reason and remarks must total no more than 500 characters.");
                return;
            }
            try
            {
                UserSession.Require(UserSession.CanManageStock);
                using (var connection = new SqlConnection(
                    Properties.Settings.Default.PremierDBConnectionString))
                using (var command = new SqlCommand(
                    revisionId > 0 ? "dbo.usp_inventory_replenishment_resubmit" : "dbo.usp_inventory_replenishment_submit",
                    connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    if (revisionId > 0)
                    {
                        command.Parameters.Add("@purchase_request_id", SqlDbType.Int).Value = revisionId;
                        command.Parameters.Add("@expected_reviewed_at", SqlDbType.DateTime).Value =
                            expectedReviewedAt.HasValue ? (object)expectedReviewedAt.Value : DBNull.Value;
                    }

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
                            "Replenishment " + Convert.ToString(reader["replenishment_no"]) +
                            (revisionId > 0 ? " resubmitted to Purchasing as " : " submitted to Purchasing as ") + prNumber,
                            "Replenishment submitted",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        DialogResult = DialogResult.OK;
                        Close();
                    }
                }
            }
            catch (Exception ex)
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
            if (syncingQuantityEditor) return;
            syncingQuantityEditor = true;
            try
            {
                var row = dgvReplenishmentItems.CurrentRow;
                bool usable = row != null && !row.IsNewRow;
                numItemQuantity.Enabled = usable;
                lblQuantityItem.Text = usable ? "Selected item: " + Convert.ToString(row.Cells["colRequestItem"].Value) : "Select an item to enter its quantity.";
                numItemQuantity.Value = usable ? Convert.ToDecimal(row.Cells["colRequestQuantity"].Value ?? 0) : 0;
                numItemQuantity.Text = numItemQuantity.Value.ToString();
            }
            finally { syncingQuantityEditor = false; }
        }

        private void RequestQuantityValueChanged(object sender, EventArgs e)
        {
            if (syncingQuantityEditor) return;
            syncingQuantityEditor = true;
            try { numItemQuantity.Text = numItemQuantity.Value.ToString(); }
            finally { syncingQuantityEditor = false; }
            UpdateRequestQuantity();
        }

        private void RequestQuantityTextChanged(object sender, EventArgs e)
        {
            if (!syncingQuantityEditor) UpdateRequestQuantity();
        }

        private bool UpdateRequestQuantity()
        {
            var row = dgvReplenishmentItems.CurrentRow;
            if (syncingQuantityEditor || row == null || row.IsNewRow) return false;
            int quantity;
            if (!int.TryParse(numItemQuantity.Text, out quantity) || quantity < 0)
            {
                row.ErrorText = "Enter a non-negative whole-number request quantity.";
                return false;
            }
            row.Cells["colRequestQuantity"].Value = quantity;
            row.ErrorText = string.Empty;
            return true;
        }
    }
}
