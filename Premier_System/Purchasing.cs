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
                "PO Number", "Supplier", "Order Date", "Status");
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

        private readonly List<string> readyRequisitionIds = new List<string> { "RF-2026-014" };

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

    internal sealed class PurchaseRequestReviewDialog : Form
    {
        private readonly ComboBox budgetStatus = new ComboBox();
        private readonly ComboBox approvalStatus = new ComboBox();
        private readonly NumericUpDown estimatedUnitPrice = new NumericUpDown();
        private readonly NumericUpDown quantity = new NumericUpDown();
        private readonly TextBox subtotal = new TextBox();
        private readonly TextBox totalAmountField = new TextBox();

        public string BudgetStatus { get { return Convert.ToString(budgetStatus.SelectedItem); } }
        public string ApprovalStatus { get { return Convert.ToString(approvalStatus.SelectedItem); } }

        public PurchaseRequestReviewDialog(string forRf, string preparedBy, string requestDate,
            string totalAmount, string budget, string approval)
        {
            Text = "Review Purchase Request";
            ClientSize = new Size(720, 660);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(246, 248, 249);
            Font = new Font("Segoe UI", 9F);

            var title = new Label { Text = "Purchase Request Details", AutoSize = true,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Color.FromArgb(43, 53, 61),
                Location = new Point(24, 20) };
            Controls.Add(title);

            AddLabel("REQUEST INFORMATION", 24, 70, true);
            AddReadOnlyField("PR NO", "PR-2026-001", 24, 100, 205);
            AddReadOnlyField("FOR RF", forRf, 257, 100, 205);
            AddReadOnlyField("REQUISITION REF", "REQ-2026-014", 490, 100, 205);
            AddReadOnlyField("REQUESTED BY", preparedBy, 24, 182, 320);
            AddReadOnlyField("REQUEST DATE", requestDate, 370, 182, 325);

            AddLabel("ITEM DETAILS", 24, 264, true);
            AddReadOnlyField("ITEM", "Laptop computer", 24, 294, 205);
            AddLabel("QTY", 257, 294);
            quantity.Minimum = 1;
            quantity.Maximum = 1000000;
            quantity.Value = 2;
            quantity.Location = new Point(257, 320);
            quantity.Size = new Size(100, 27);
            Controls.Add(quantity);
            AddLabel("ESTIMATED UNIT PRICE", 385, 294);
            estimatedUnitPrice.DecimalPlaces = 2;
            estimatedUnitPrice.Maximum = 100000000;
            estimatedUnitPrice.ThousandsSeparator = true;
            estimatedUnitPrice.Value = 6250;
            estimatedUnitPrice.Location = new Point(385, 320);
            estimatedUnitPrice.Size = new Size(310, 27);
            Controls.Add(estimatedUnitPrice);
            AddReadOnlyField("SUBTOTAL", "", 24, 376, 320);
            AddReadOnlyField("TOTAL AMOUNT", "", 370, 376, 325);
            subtotal = FindLastTextBox(24, 402);
            totalAmountField = FindLastTextBox(370, 402);
            estimatedUnitPrice.ValueChanged += (s, e) => UpdateAmounts();
            quantity.ValueChanged += (s, e) => UpdateAmounts();
            UpdateAmounts();

            AddLabel("REVIEW", 24, 458, true);
            AddLabel("BUDGET STATUS", 24, 488);
            ConfigureChoice(budgetStatus, new[] { "Pending", "Within Budget", "Over Budget" }, budget, 24, 514, 320);
            AddLabel("APPROVAL", 370, 488);
            ConfigureChoice(approvalStatus, new[] { "Pending", "Approved", "Returned" }, approval, 370, 514, 325);
            AddLabel("REMARKS", 24, 552);
            var remarks = new TextBox { Location = new Point(24, 578), Size = new Size(671, 38),
                Multiline = true, ScrollBars = ScrollBars.Vertical };
            Controls.Add(remarks);

            var cancel = new Button { Text = "Cancel", Location = new Point(475, 620), Size = new Size(100, 28),
                DialogResult = DialogResult.Cancel, FlatStyle = FlatStyle.Flat };
            var save = new Button { Text = "Save", Location = new Point(595, 620), Size = new Size(100, 28),
                BackColor = Color.FromArgb(43, 53, 61), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            save.Click += (s, e) => { DialogResult = DialogResult.OK; Close(); };
            Controls.Add(cancel);
            Controls.Add(save);
            CancelButton = cancel;
            AcceptButton = save;
        }

        private void AddReadOnlyField(string label, string value, int x, int y, int width)
        {
            AddLabel(label, x, y);
            var field = new TextBox { Text = value, Location = new Point(x, y + 26), Size = new Size(width, 27),
                ReadOnly = true, BackColor = Color.FromArgb(245, 247, 248) };
            Controls.Add(field);
        }

        private void AddLabel(string text, int x, int y, bool section = false)
        {
            Controls.Add(new Label { Text = text, AutoSize = true, Location = new Point(x, y),
                Font = new Font("Segoe UI", section ? 10F : 9F, FontStyle.Bold),
                ForeColor = section ? Color.FromArgb(43, 53, 61) : Color.FromArgb(83, 94, 102) });
        }

        private void ConfigureChoice(ComboBox combo, string[] options, string selected, int x, int y, int width)
        {
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.Items.AddRange(options);
            combo.Location = new Point(x, y);
            combo.Size = new Size(width, 27);
            var index = combo.Items.IndexOf(selected);
            combo.SelectedIndex = index >= 0 ? index : 0;
            Controls.Add(combo);
        }

        private TextBox FindLastTextBox(int x, int y)
        {
            return Controls.OfType<TextBox>().Last(control => control.Location == new Point(x, y));
        }

        private void UpdateAmounts()
        {
            var amount = estimatedUnitPrice.Value * quantity.Value;
            subtotal.Text = amount.ToString("C2");
            totalAmountField.Text = amount.ToString("C2");
        }
    }
}
