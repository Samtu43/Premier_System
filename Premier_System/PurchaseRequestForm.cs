using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class PurchaseRequestForm : Form
    {
        private readonly PurchaseRequestRepository repository = new PurchaseRequestRepository();
        private readonly int purchaseRequestId;
        private ApprovedRequisition selectedRequisition;
        private bool updatingTotals;
        private TextBox priceEditingTextBox;
        private Button btnDelete;

        public string ApprovedRf { get { return selectedRequisition == null ? String.Empty : selectedRequisition.Number; } }
        public string RequestedBy { get { return UserSession.Current == null ? String.Empty : UserSession.Current.FullName; } }
        public decimal TotalAmount { get { return CalculateTotal(); } }

        public PurchaseRequestForm(int purchaseRequestId)
        {
            this.purchaseRequestId = purchaseRequestId;
            InitializeComponent();
            PremierTheme.Apply(this);
            AutoScroll = true;
            ConfigureViewEditMode();
        }

        internal PurchaseRequestForm(IEnumerable<ApprovedRequisition> approvedRequisitions)
        {
            this.purchaseRequestId = 0;
            InitializeComponent();
            PremierTheme.Apply(this);
            AutoScroll = true;
            lblTitle.Text = "New Purchase Request";
            lblSubtitle.Text = "Choose an approved requisition and enter estimated prices for its remaining items.";
            grpRequest.Text = "Approved Requisition and Request Information";
            grpReview.Text = "Request Review";
            grpItems.Text = "Items from Approved Requisition";
            cboBudget.SelectedIndex = 0;
            cboApproval.SelectedIndex = 0;
            var canReview = UserSession.Current != null &&
                (UserSession.Current.Role == "Purchasing" || UserSession.Current.Role == "Admin");
            cboBudget.Enabled = canReview;
            cboApproval.Enabled = canReview;
            btnAddItem.Visible = false;
            btnRemoveItem.Visible = false;
            itemToolbar.Visible = false;
            itemsLayout.RowStyles[0].Height = 0F;
            btnSave.Text = "Create Purchase Request";
            dgvItems.Columns["colItem"].ReadOnly = true;
            dgvItems.Columns["colQuantity"].ReadOnly = true;
            cboApprovedRf.Items.Clear();
            foreach (var requisition in approvedRequisitions ?? Enumerable.Empty<ApprovedRequisition>())
                cboApprovedRf.Items.Add(requisition);
            if (cboApprovedRf.Items.Count > 0) cboApprovedRf.SelectedIndex = 0;
        }

        private void PrintRequest(object sender, EventArgs e)
        {
            BusinessDocumentPrinting.Preview(this, BusinessDocumentKind.PurchaseRequest, purchaseRequestId);
        }

        private void ConfigureViewEditMode()
        {
            grpRequest.Text = "Request Information";
            grpReview.Text = "Request Review";
            grpItems.Text = "Purchase Request Items";
            cboApprovedRf.Visible = false;
            lblApprovedRf.Visible = false;
            btnAddItem.Visible = false;
            btnRemoveItem.Visible = false;
            itemToolbar.Visible = false;
            itemsLayout.RowStyles[0].Height = 0F;

            try
            {
                var row = repository.GetPurchaseRequest(purchaseRequestId);
                if (row == null)
                {
                    MessageBox.Show(this, "Purchase request was not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                    return;
                }

                btnPrint.Visible = UserSession.CanPurchase;
                txtPrNo.Text = Convert.ToString(row["pr_number"]);
                txtRequisitionRef.Text = PurchaseRequestRepository.GetSourceReference(row);
                txtRequestedBy.Text = Convert.ToString(row["requested_by_name"]);
                txtRequestDate.Text = Convert.ToDateTime(row["request_date"]).ToShortDateString();
                txtRemarks.Text = row["review_remarks"] == DBNull.Value ? String.Empty : Convert.ToString(row["review_remarks"]);

                var budget = Convert.ToString(row["budget_status"]);
                var approval = Convert.ToString(row["approval_status"]);
                SetComboValue(cboBudget, budget);
                SetComboValue(cboApproval, approval);

                dgvItems.Rows.Clear();
                var lines = repository.GetPurchaseRequestLines(purchaseRequestId);
                foreach (DataRow line in lines.Rows)
                {
                    var price = Convert.ToDecimal(line["estimated_unit_price"]);
                    var qty = Convert.ToInt32(line["quantity"]);
                    var subtotal = qty * price;
                    var rowIndex = dgvItems.Rows.Add(Convert.ToString(line["item_name"]), qty, price, subtotal);
                    dgvItems.Rows[rowIndex].Tag = Convert.ToInt32(line["pr_detail_id"]);
                }
                UpdateTotalAmount();

                var isPending = String.Equals(approval, "Pending", StringComparison.OrdinalIgnoreCase);
                if (isPending)
                {
                    lblTitle.Text = "Edit Purchase Request";
                    lblSubtitle.Text = "Update estimated unit prices, budget status, or approve/return the purchase request.";
                    Text = "Edit Purchase Request - " + txtPrNo.Text;
                    btnSave.Text = "Save Changes";
                    btnSave.Enabled = true;
                    dgvItems.Columns["colItem"].ReadOnly = true;
                    dgvItems.Columns["colQuantity"].ReadOnly = true;
                    dgvItems.Columns["colUnitPrice"].ReadOnly = false;
                    cboBudget.Enabled = true;
                    cboApproval.Enabled = true;
                    txtRemarks.ReadOnly = false;

                    btnDelete = new PremierButton
                    {
                        Text = "Delete Request",
                        Size = new System.Drawing.Size(130, 38),
                        BackColor = PremierTheme.HoverAccent,
                        ForeColor = System.Drawing.Color.White,
                        FlatStyle = FlatStyle.Flat,
                        Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                        UseVisualStyleBackColor = false
                    };
                    btnDelete.FlatAppearance.BorderSize = 0;
                    btnDelete.Click += (s, e) => DeleteRequest_Click();
                    footerButtons.Controls.Add(btnDelete);
                }
                else
                {
                    lblTitle.Text = "Purchase Request Details (" + approval + ")";
                    lblSubtitle.Text = "This purchase request is " + approval + " and is read-only.";
                    Text = "Purchase Request - " + txtPrNo.Text;
                    btnSave.Visible = false;
                    btnCancel.Text = "Close";
                    dgvItems.ReadOnly = true;
                    cboBudget.Enabled = false;
                    cboApproval.Enabled = false;
                    txtRemarks.ReadOnly = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not load purchase request details.\n\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private static void SetComboValue(ComboBox combo, string value)
        {
            var idx = combo.Items.IndexOf(value);
            combo.SelectedIndex = idx >= 0 ? idx : 0;
        }

        private void DeleteRequest_Click()
        {
            if (MessageBox.Show(this, "Are you sure you want to permanently delete this purchase request?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                repository.DeletePurchaseRequest(purchaseRequestId);
                MessageBox.Show(this, "Purchase request deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not delete the purchase request.\n\n" + ex.Message,
                    "Delete Purchase Request", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboApprovedRf_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedRequisition = cboApprovedRf.SelectedItem as ApprovedRequisition;
            dgvItems.Rows.Clear();
            txtPrNo.Clear();
            txtRequisitionRef.Text = selectedRequisition == null ? String.Empty : selectedRequisition.Number;
            txtRequestedBy.Text = selectedRequisition == null ? String.Empty : RequestedBy;
            txtRequestDate.Text = DateTime.Today.ToShortDateString();
            btnSave.Enabled = false;
            if (selectedRequisition == null)
            {
                btnSave.Enabled = false;
                UpdateTotalAmount();
                return;
            }

            try
            {
                if (String.Equals(selectedRequisition.Status, "Approved", StringComparison.OrdinalIgnoreCase))
                    selectedRequisition.Status = repository.CheckStock(selectedRequisition.Id);

                var details = repository.GetRequisitionDetails(selectedRequisition.Id);
                foreach (DataRow detail in details.Rows)
                {
                    var approved = detail["approved_qty"] == DBNull.Value ? 0 : Convert.ToInt32(detail["approved_qty"]);
                    var reserved = detail["reserved_qty"] == DBNull.Value ? 0 : Convert.ToInt32(detail["reserved_qty"]);
                    var issued = detail["issued_qty"] == DBNull.Value ? 0 : Convert.ToInt32(detail["issued_qty"]);
                    var shortfall = Math.Max(0, approved - reserved - issued);
                    if (shortfall <= 0) continue;
                    var rowIndex = dgvItems.Rows.Add(Convert.ToString(detail["item_name"]), shortfall, 0m, 0m);
                    dgvItems.Rows[rowIndex].Tag = Convert.ToInt32(detail["item_id"]);
                }
                btnSave.Enabled = dgvItems.Rows.Count > 0;
                if (dgvItems.Rows.Count == 0)
                    MessageBox.Show(this, "The stock check found no shortage to purchase. The requisition is now " +
                        (String.IsNullOrWhiteSpace(selectedRequisition.Status) ? "fully stocked" : selectedRequisition.Status) + ".",
                        "No purchase needed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                UpdateTotalAmount();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not load the approved requisition items.\n\n" + ex.Message,
                    "Purchase request", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            dgvItems.Rows.Add("", 1, 0m, 0m);
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvItems.SelectedRows)
                if (!row.IsNewRow) dgvItems.Rows.Remove(row);
            UpdateTotalAmount();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            dgvItems.EndEdit();
            if (purchaseRequestId == 0 && (selectedRequisition == null || dgvItems.Rows.Count == 0))
            {
                MessageBox.Show(this, "Choose an approved requisition with items still to purchase.", "Missing items",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var prices = new Dictionary<int, decimal>();
            foreach (DataGridViewRow row in dgvItems.Rows)
            {
                decimal unitPrice;
                if (row.Tag == null || !decimal.TryParse(Convert.ToString(row.Cells["colUnitPrice"].Value), out unitPrice) || unitPrice < 0)
                {
                    MessageBox.Show(this, "Each item needs a valid, non-negative estimated unit price.",
                        "Invalid item values", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                prices[Convert.ToInt32(row.Tag)] = unitPrice;
            }

            var budgetStatus = Convert.ToString(cboBudget.SelectedItem);
            var approvalStatus = Convert.ToString(cboApproval.SelectedItem);
            if (approvalStatus == "Pending" && budgetStatus != "Pending")
            {
                MessageBox.Show(this, "Keep both statuses Pending, or select an approval decision with a budget status.",
                    "Incomplete review", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (approvalStatus != "Pending" && budgetStatus == "Pending")
            {
                MessageBox.Show(this, "Select a budget status before reviewing this purchase request.",
                    "Incomplete review", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (approvalStatus == "Approved" && budgetStatus == "Over Budget")
            {
                MessageBox.Show(this, "An over-budget purchase request must be returned for revision.",
                    "Budget limit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (approvalStatus == "Approved" && TotalAmount <= 0)
            {
                MessageBox.Show(this, "Enter estimated unit prices before approving the purchase request.",
                    "Missing prices", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (approvalStatus == "Returned" && String.IsNullOrWhiteSpace(txtRemarks.Text))
            {
                MessageBox.Show(this, "Enter remarks when returning a purchase request.",
                    "Remarks required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (purchaseRequestId > 0)
                {
                    repository.UpdatePricesAndReview(purchaseRequestId, prices, budgetStatus, approvalStatus, txtRemarks.Text.Trim());
                    MessageBox.Show(this, "Purchase request updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var created = repository.CreateFromRequisition(selectedRequisition.Id, prices,
                        budgetStatus, approvalStatus, txtRemarks.Text.Trim());
                    txtPrNo.Text = Convert.ToString(created.Rows[0]["pr_number"]);
                    MessageBox.Show(this, "Purchase request created successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                var msg = purchaseRequestId > 0
                    ? "Could not update the purchase request.\n\n" + ex.Message
                    : "Could not create the purchase request. Confirm the requisition has been stock-checked and has a shortage to purchase.\n\n" + ex.Message;
                MessageBox.Show(this, msg, "Purchase request", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvItems_CellValueChanged(object sender, DataGridViewCellEventArgs e) { UpdateTotalAmount(); }
        private void dgvItems_CellEndEdit(object sender, DataGridViewCellEventArgs e) { UpdateTotalAmount(); }
        private void dgvItems_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e) { UpdateTotalAmount(); }
        private void txtTotalAmount_TextChanged(object sender, EventArgs e) { }

        private void dgvItems_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (priceEditingTextBox != null)
                priceEditingTextBox.TextChanged -= PriceEditingTextBox_TextChanged;

            priceEditingTextBox = null;
            if (dgvItems.CurrentCell == null || dgvItems.CurrentCell.OwningColumn.Name != "colUnitPrice")
                return;

            priceEditingTextBox = e.Control as TextBox;
            if (priceEditingTextBox != null)
                priceEditingTextBox.TextChanged += PriceEditingTextBox_TextChanged;
        }

        private void PriceEditingTextBox_TextChanged(object sender, EventArgs e)
        {
            var textBox = sender as TextBox;
            if (textBox == null) return;

            var decimalSeparator = System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
            var selectionStart = textBox.SelectionStart;
            var filtered = new System.Text.StringBuilder();
            var hasDecimalSeparator = false;
            for (var i = 0; i < textBox.Text.Length; i++)
            {
                var ch = textBox.Text[i];
                if (Char.IsDigit(ch))
                {
                    filtered.Append(ch);
                    continue;
                }

                if (!hasDecimalSeparator && decimalSeparator.Length == 1 && ch == decimalSeparator[0])
                {
                    filtered.Append(ch);
                    hasDecimalSeparator = true;
                }
            }

            var sanitized = filtered.ToString();
            if (textBox.Text == sanitized) return;

            var removedBeforeCaret = 0;
            for (var i = 0; i < Math.Min(selectionStart, textBox.Text.Length); i++)
            {
                var ch = textBox.Text[i];
                if (!Char.IsDigit(ch) && !(decimalSeparator.Length == 1 && ch == decimalSeparator[0]))
                    removedBeforeCaret++;
            }

            textBox.TextChanged -= PriceEditingTextBox_TextChanged;
            textBox.Text = sanitized;
            textBox.SelectionStart = Math.Max(0, selectionStart - removedBeforeCaret);
            textBox.TextChanged += PriceEditingTextBox_TextChanged;
        }

        private decimal CalculateTotal()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dgvItems.Rows)
            {
                decimal quantity, unitPrice;
                if (decimal.TryParse(Convert.ToString(row.Cells["colQuantity"].Value), out quantity) &&
                    decimal.TryParse(Convert.ToString(row.Cells["colUnitPrice"].Value), out unitPrice))
                    total += quantity * unitPrice;
            }
            return total;
        }

        private void UpdateTotalAmount()
        {
            if (dgvItems.Columns.Count == 0 || updatingTotals) return;
            updatingTotals = true;
            try
            {
                decimal total = 0;
                foreach (DataGridViewRow row in dgvItems.Rows)
                {
                    decimal quantity, unitPrice;
                    if (decimal.TryParse(Convert.ToString(row.Cells["colQuantity"].Value), out quantity) &&
                        decimal.TryParse(Convert.ToString(row.Cells["colUnitPrice"].Value), out unitPrice))
                    {
                        var subtotal = quantity * unitPrice;
                        row.Cells["colSubtotal"].Value = subtotal;
                        total += subtotal;
                    }
                }
                txtTotalAmount.Text = total.ToString("C2");
            }
            finally { updatingTotals = false; }
        }
    }
}
