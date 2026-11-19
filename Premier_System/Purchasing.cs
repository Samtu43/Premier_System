using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class PurchasingControl : UserControl
    {
        public PurchasingControl()
        {
            InitializeComponent();
            dgvRecords.CellContentClick += dgvRecords_CellContentClick;
            dgvRecords.Resize += dgvRecords_Resize;
            dgvRecords.RowsAdded += dgvRecords_RowsAdded;
            dgvRecords.RowsRemoved += dgvRecords_RowsRemoved;
            ShowPurchaseRequests();
        }

        private void btnPurchaseRequest_Click(object sender, EventArgs e)
        {
            ShowPurchaseRequests();
        }

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            switch (btnAddRecord.Tag as string)
            {
                case "Purchase Requests":
                    if (readyRequisitionIds.Count == 0)
                    {
                        MessageBox.Show(this, "There are no approved requisitions ready for a purchase request.",
                            "No approved requisitions", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        break;
                    }
                    using (var requestForm = new PurchaseRequestForm(readyRequisitionIds.ToArray(), readyRequisitionIds[0]))
                    {
                        if (requestForm.ShowDialog(this.FindForm()) == DialogResult.OK)
                        {
                            var request = requestForm.BuildDemoRequestRecord();
                            PurchasingDemoData.PurchaseRequests.Add(request);
                            readyRequisitionIds.Remove(request.RequisitionNumber);
                            ShowPurchaseRequests();
                        }
                    }
                    break;
                case "Purchase Orders":
                    using (var purchaseForm = new PurchaseOrderForm())
                    {
                        purchaseForm.ShowDialog(this.FindForm());
                    }
                    break;
                case "Supplier Quotations":
                    using (var quotationForm = new SupplierQuotationForm())
                    {
                        if (quotationForm.ShowDialog(this.FindForm()) == DialogResult.OK)
                            RefreshQuotationRows();
                    }

                    break;
                case "Suppliers":
                    using (var SuppliersForm = new SupplierForm())
                    {
                        SuppliersForm.ShowDialog(this.FindForm());
                    }

                    break;
            }
        }

        private void btnPurchaseOrders_Click(object sender, EventArgs e)
        {
            ShowSection(
                "Purchase Orders",
                "Review and track purchase orders.",
                "+ Purchase Order",
                "PO #", "Supplier", "Order Date", "Status");
            SetActiveButton(btnPurchaseOrders);
        }

        private void btnSupplierQuotations_Click(object sender, EventArgs e)
        {
            ShowSection(
                "Supplier Quotations",
                "Compare supplier quotations linked to purchase requests.",
                "+ Supplier Quotation",
                "Quotation #", "Linked PR #", "Supplier", "Quote Date", "Valid Until", "Total Amount", "Status", "Action");
            RefreshQuotationRows();
            SetActiveButton(btnSupplierQuotations);
        }

        private void btnSupplier_Click(object sender, EventArgs e)
        {
            ShowSection(
                "Suppliers",
                "View and manage supplier information.",
                "+ Supplier",
                "Supplier ID", "Supplier Name", "Contact", "Status");
            SetActiveButton(btnSupplier);
        }

        private void ShowPurchaseRequests()
        {
            ShowSection("Purchase Requests", "Manage requests linked to approved requisitions.",
                "+ Purchase Request", "PR #", "RF #", "Requested By", "Request Date", "Total Amount", "Status");
            foreach (var request in PurchasingDemoData.PurchaseRequests)
                dgvRecords.Rows.Add(request.Number, request.RequisitionNumber, request.RequestedBy,
                    request.RequestDate.ToShortDateString(), request.TotalAmount.ToString("C2"), request.ApprovalStatus);
            ResizePurchasingRows();
            SetActiveButton(btnPurchaseRequest);
        }

        private readonly List<string> readyRequisitionIds = new List<string>();

        private void ShowSection(string title, string description, string addButtonText, params string[] columns)
        {
            lblSectionTitle.Text = title;
            lblSectionDescription.Text = description;
            btnAddRecord.Text = addButtonText;
            btnAddRecord.Tag = title;
            btnAddRecord.Visible = true;
            dgvRecords.Visible = true;
            dgvRecords.Rows.Clear();
            dgvRecords.Columns.Clear();

            if (title == "Supplier Quotations")
            {
                dgvRecords.Columns.Add("QuotationNumber", "Quotation #");
                dgvRecords.Columns.Add("PurchaseRequestNumber", "Linked PR #");
                dgvRecords.Columns.Add("Supplier", "Supplier");
                dgvRecords.Columns.Add("QuoteDate", "Quote Date");
                dgvRecords.Columns.Add("ValidUntil", "Valid Until");
                dgvRecords.Columns.Add("TotalAmount", "Total Amount");
                dgvRecords.Columns.Add("Status", "Status");
                dgvRecords.Columns.Add(new DataGridViewButtonColumn { Name = "Action", HeaderText = "Action", Text = "Enter/Edit Quote", UseColumnTextForButtonValue = true });
                return;
            }
            foreach (string column in columns)
            {
                dgvRecords.Columns.Add(column, column);
            }
            ResizePurchasingRows();
        }

        private void dgvRecords_Resize(object sender, EventArgs e)
        {
            ResizePurchasingRows();
        }

        private void dgvRecords_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            ResizePurchasingRows();
        }

        private void dgvRecords_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            ResizePurchasingRows();
        }

        private void ResizePurchasingRows()
        {
            if (dgvRecords.Rows.Count == 0) return;
            var availableHeight = Math.Max(0, dgvRecords.ClientSize.Height - dgvRecords.ColumnHeadersHeight - 2);
            var targetHeight = availableHeight / dgvRecords.Rows.Count;
            var rowHeight = Math.Max(44, Math.Min(90, targetHeight));
            foreach (DataGridViewRow row in dgvRecords.Rows)
                row.Height = rowHeight;
        }

        private void RefreshQuotationRows()
        {
            if (Convert.ToString(btnAddRecord.Tag) != "Supplier Quotations") return;
            dgvRecords.Rows.Clear();
            foreach (var quotation in PurchasingDemoData.Quotations)
                dgvRecords.Rows.Add(quotation.Number, quotation.PurchaseRequest.Number, quotation.Supplier,
                    quotation.QuoteDate.ToShortDateString(), quotation.ValidUntil.ToShortDateString(),
                    quotation.TotalAmount.ToString("C2"), quotation.Status);
        }

        private void dgvRecords_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || Convert.ToString(btnAddRecord.Tag) != "Supplier Quotations" ||
                dgvRecords.Columns[e.ColumnIndex].Name != "Action") return;
            var number = Convert.ToString(dgvRecords.Rows[e.RowIndex].Cells["QuotationNumber"].Value);
            var quotation = PurchasingDemoData.FindQuotation(number);
            if (quotation == null) return;
            using (var editor = new QuotationEditor(quotation))
            {
                if (editor.ShowDialog(this.FindForm()) == DialogResult.OK)
                    RefreshQuotationRows();
            }
        }

        private void ShowEmptyDialog(string title)
        {
            using (var dialog = new Form())
            {
                dialog.Text = title;
                dialog.ClientSize = new System.Drawing.Size(600, 400);
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;
                dialog.ShowDialog(this.FindForm());
            }
        }

        private void SetActiveButton(Button activeButton)
        {
            Button[] buttons =
            {
                btnPurchaseRequest,
                btnPurchaseOrders,
                btnSupplierQuotations,
                btnSupplier
            };

            foreach (Button button in buttons)
            {
                button.BackColor = System.Drawing.Color.FromArgb(58, 72, 82);
                button.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F, System.Drawing.FontStyle.Regular);
            }

            activeButton.BackColor = System.Drawing.Color.FromArgb(43, 53, 61);
            activeButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F, System.Drawing.FontStyle.Bold);
        }
    }

}
