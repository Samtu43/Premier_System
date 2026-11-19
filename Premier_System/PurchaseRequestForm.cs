using System;
using System.Linq;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class PurchaseRequestForm : Form
    {
        private bool updatingTotals;

        public string ApprovedRf { get { return cboApprovedRf.Text; } }
        public string RequestedBy { get { return txtRequestedBy.Text; } }
        public DateTime RequestDate
        {
            get
            {
                DateTime date;
                return DateTime.TryParse(txtRequestDate.Text, out date) ? date : DateTime.Today;
            }
        }
        public decimal TotalAmount { get { return CalculateTotal(); } }
        public string PurchaseRequestNumber { get { return txtPrNo.Text; } }

        public DemoPurchaseRequest BuildDemoRequestRecord()
        {
            var lines = new System.Collections.Generic.List<DemoQuotationLine>();
            for (var i = 0; i < dgvItems.Rows.Count; i++)
            {
                var row = dgvItems.Rows[i];
                int quantity;
                decimal unitPrice;
                if (!int.TryParse(Convert.ToString(row.Cells["colQuantity"].Value), out quantity) ||
                    !decimal.TryParse(Convert.ToString(row.Cells["colUnitPrice"].Value), out unitPrice))
                    continue;
                lines.Add(new DemoQuotationLine
                {
                    PrDetailId = 300 + i,
                    ItemName = Convert.ToString(row.Cells["colItem"].Value),
                    RequestedQuantity = quantity,
                    QuotedQuantity = quantity,
                    UnitPrice = unitPrice
                });
            }
            return new DemoPurchaseRequest
            {
                Number = PurchaseRequestNumber,
                RequisitionNumber = ApprovedRf,
                RequestedBy = RequestedBy,
                RequestDate = RequestDate,
                TotalAmount = TotalAmount,
                BudgetStatus = "Pending",
                ApprovalStatus = "Pending",
                Lines = lines
            };
        }

        public PurchaseRequestForm()
            : this(new string[0], null)
        {
        }

        public PurchaseRequestForm(string approvedRf)
            : this(new[] { approvedRf }, approvedRf)
        {
        }

        public PurchaseRequestForm(System.Collections.Generic.IEnumerable<string> availableApprovedRfs, string approvedRf)
        {
            InitializeComponent();
            lblTitle.Text = "New Purchase Request";
            lblSubtitle.Text = "Review the approved requisition and enter estimated prices for its items.";
            grpRequest.Text = "Approved Requisition and Request Information";
            grpReview.Text = "Request Review";
            grpItems.Text = "Items from Approved Requisition";
            cboBudget.SelectedIndex = 0;
            cboApproval.SelectedIndex = 0;
            cboBudget.Enabled = false;
            cboApproval.Enabled = false;
            btnAddItem.Visible = false;
            btnRemoveItem.Visible = false;
            itemToolbar.Visible = false;
            itemsLayout.RowStyles[0].Height = 0F;
            btnSave.Text = "Create Purchase Request";
            dgvItems.Columns["colItem"].ReadOnly = true;
            dgvItems.Columns["colQuantity"].ReadOnly = true;
            cboApprovedRf.Items.Clear();
            cboApprovedRf.Items.AddRange(availableApprovedRfs.Cast<object>().ToArray());
            if (cboApprovedRf.Items.Count > 0) cboApprovedRf.SelectedIndex = 0;
            if (!String.IsNullOrWhiteSpace(approvedRf))
            {
                var selectedIndex = cboApprovedRf.FindStringExact(approvedRf);
                if (selectedIndex >= 0) cboApprovedRf.SelectedIndex = selectedIndex;
            }
        }

        private void LoadSampleRequisition()
        {
            if (cboApprovedRf.SelectedIndex < 0) cboApprovedRf.SelectedIndex = 0;
            SetRequisitionDetails();
            LoadSampleItems();
            UpdateTotalAmount();
        }

        private void cboApprovedRf_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetRequisitionDetails();
            LoadSampleItems();
            UpdateTotalAmount();
        }

        private void SetRequisitionDetails()
        {
            txtPrNo.Text = "PR-2026-" + (PurchasingDemoData.PurchaseRequests.Count + 1).ToString("000");
            txtRequisitionRef.Clear();
            txtRequestedBy.Clear();
            txtRequestDate.Clear();
        }

        private void LoadSampleItems()
        {
            dgvItems.Rows.Clear();
            UpdateTotalAmount();
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            dgvItems.Rows.Add("", 1, 0m, 0m);
            var rowIndex = dgvItems.Rows.Count - 1;
            dgvItems.CurrentCell = dgvItems.Rows[rowIndex].Cells[0];
            dgvItems.BeginEdit(true);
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
            if (dgvItems.Rows.Count == 0 || dgvItems.Rows.Cast<DataGridViewRow>().Any(row => row.IsNewRow ||
                String.IsNullOrWhiteSpace(Convert.ToString(row.Cells["colItem"].Value))))
            {
                MessageBox.Show(this, "The approved requisition must contain at least one item.", "Missing items",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            foreach (DataGridViewRow row in dgvItems.Rows)
            {
                decimal quantity;
                decimal unitPrice;
                if (!decimal.TryParse(Convert.ToString(row.Cells["colQuantity"].Value), out quantity) || quantity <= 0 ||
                    !decimal.TryParse(Convert.ToString(row.Cells["colUnitPrice"].Value), out unitPrice) || unitPrice < 0)
                {
                    MessageBox.Show(this, "Each item needs a valid quantity and a non-negative estimated unit price.",
                        "Invalid item values", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            UpdateTotalAmount();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void dgvItems_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            UpdateTotalAmount();
        }

        private void dgvItems_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            UpdateTotalAmount();
        }

        private void dgvItems_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            UpdateTotalAmount();
        }

        private decimal CalculateTotal()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dgvItems.Rows)
            {
                decimal quantity;
                decimal unitPrice;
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
                    decimal quantity;
                    decimal unitPrice;
                    if (decimal.TryParse(Convert.ToString(row.Cells["colQuantity"].Value), out quantity) &&
                        decimal.TryParse(Convert.ToString(row.Cells["colUnitPrice"].Value), out unitPrice))
                    {
                        var subtotal = quantity * unitPrice;
                        decimal oldSubtotal;
                        if (!decimal.TryParse(Convert.ToString(row.Cells["colSubtotal"].Value), out oldSubtotal) || oldSubtotal != subtotal)
                            row.Cells["colSubtotal"].Value = subtotal;
                        total += subtotal;
                    }
                }
                txtTotalAmount.Text = total.ToString("C2");
            }
            finally
            {
                updatingTotals = false;
            }
        }

        private void txtTotalAmount_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
