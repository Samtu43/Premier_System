using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class PurchaseOrderForm : Form
    {
        private readonly PurchaseOrderRepository repository = new PurchaseOrderRepository();
        private readonly int purchaseOrderId;
        private ComboBox cboPurchaseRequest;
        private DataGridView dgvRequestLines;
        private Button btnCreateOrder;

        public PurchaseOrderForm()
            : this(0)
        {
        }

        public PurchaseOrderForm(int purchaseOrderId)
        {
            this.purchaseOrderId = purchaseOrderId;
            InitializeComponent();
            PremierTheme.Apply(this);
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
            {
                ConfigureDatabaseControls();
                PremierTheme.ApplyPalette(this);
                return;
            }

            if (this.purchaseOrderId > 0)
            {
                ConfigureViewEditMode();
            }
            else
            {
                ConfigureCreationMode();
            }
            PremierTheme.ApplyPalette(this);
        }

        private void PrintOrder(object sender, EventArgs e)
        {
            BusinessDocumentPrinting.Preview(this, BusinessDocumentKind.PurchaseOrder, purchaseOrderId);
        }

        private void ConfigureCreationMode()
        {
            ConfigureDatabaseControls();
            txtPoNumber.Clear();
            txtPurchaseOrderId.Clear();
            txtApprovedBy.Text = UserSession.Current == null ? String.Empty : UserSession.Current.UserId.ToString();
            txtTotalAmount.Text = 0m.ToString("C2", CultureInfo.CurrentCulture);
            dtpPoDate.Value = DateTime.Today;
            cboPurchaseRequest.Items.AddRange(repository.GetAvailablePurchaseRequests().ToArray());
            if (cboPurchaseRequest.Items.Count > 0) cboPurchaseRequest.SelectedIndex = 0;
            else
            {
                MessageBox.Show(this, "There are no approved purchase requests available for a purchase order.",
                    "No approved purchase requests", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnCreateOrder.Enabled = false;
            }
        }

        private void ConfigureViewEditMode()
        {
            Text = "Purchase Order Details";
            lblTitle.Text = "Purchase Order Details";
            lblSubtitle.Text = "Review purchase order, items, and delivery schedule.";
            lblPurchaseRequestId.Text = "Purchase Request";
            lblSupplierId.Text = "Supplier";
            lblApprovedBy.Text = "Approved By";
            lblDetailsHint.Text = "Items and accepted quantities for this purchase order.";
            btnClose.Text = "Close";

            var order = repository.GetPurchaseOrder(purchaseOrderId);
            if (order == null)
            {
                MessageBox.Show(this, "Purchase order was not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            btnPrint.Visible = UserSession.CanPurchase;
            txtPoNumber.Text = Convert.ToString(order["po_number"]);
            txtPurchaseOrderId.Text = Convert.ToString(order["purchase_order_id"]);
            txtPurchaseRequestId.Text = Convert.ToString(order["pr_number"]);
            txtPurchaseRequestId.Visible = true;
            txtApprovedBy.Text = Convert.ToString(order["approved_by_name"]);
            dtpPoDate.Value = Convert.ToDateTime(order["po_date"]);
            dtpPoDate.Enabled = false;

            cboSupplierQuotation.Items.Clear();
            cboSupplierQuotation.Items.Add(Convert.ToString(order["supplier_name"]));
            cboSupplierQuotation.SelectedIndex = 0;
            cboSupplierQuotation.Enabled = false;

            if (order["expected_delivery_date"] != DBNull.Value)
            {
                dtpExpectedDeliveryDate.Checked = true;
                dtpExpectedDeliveryDate.Value = Convert.ToDateTime(order["expected_delivery_date"]);
            }
            else
            {
                dtpExpectedDeliveryDate.Checked = false;
            }

            var status = Convert.ToString(order["status"]);
            lblSubtitle.Text = "Status: " + status + " | Order Date: " + Convert.ToDateTime(order["po_date"]).ToShortDateString();

            foreach (Control control in pnlDetails.Controls) control.Visible = false;
            dgvRequestLines = new DataGridView
            {
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                Dock = DockStyle.Fill,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgvRequestLines.Columns.Add("Item", "Item");
            dgvRequestLines.Columns.Add("Quantity", "Ordered Qty");
            dgvRequestLines.Columns.Add("UnitPrice", "Unit Price");
            dgvRequestLines.Columns.Add("Subtotal", "Subtotal");
            dgvRequestLines.Columns.Add("Accepted", "Accepted Qty");
            PremierTheme.ApplyPalette(dgvRequestLines);
            pnlDetails.Controls.Add(dgvRequestLines);
            dgvRequestLines.BringToFront();

            var details = repository.GetPurchaseOrderDetails(purchaseOrderId);
            decimal total = 0m;
            foreach (DataRow row in details.Rows)
            {
                var qty = Convert.ToInt32(row["quantity_ordered"]);
                var price = Convert.ToDecimal(row["unit_price"]);
                var subtotal = Convert.ToDecimal(row["subtotal"]);
                var accepted = Convert.ToInt32(row["quantity_accepted_to_date"]);
                dgvRequestLines.Rows.Add(row["item_name"], qty,
                    price.ToString("C2", CultureInfo.CurrentCulture),
                    subtotal.ToString("C2", CultureInfo.CurrentCulture),
                    accepted);
                total += subtotal;
            }
            txtTotalAmount.Text = total.ToString("C2", CultureInfo.CurrentCulture);

            var isOpen = string.Equals(status, "Open", StringComparison.OrdinalIgnoreCase);
            dtpExpectedDeliveryDate.Enabled = isOpen;

            if (isOpen)
            {
                var btnSaveChanges = new PremierButton
                {
                    BackColor = PremierTheme.DarkAccent,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Color.White,
                    Location = new Point(690, 690),
                    Size = new Size(130, 38),
                    Text = "Save Changes",
                    UseVisualStyleBackColor = false
                };
                btnSaveChanges.FlatAppearance.BorderSize = 0;
                btnSaveChanges.Click += (s, e) =>
                {
                    try
                    {
                        DateTime? expectedDate = dtpExpectedDeliveryDate.Checked
                            ? (DateTime?)dtpExpectedDeliveryDate.Value.Date
                            : null;
                        repository.UpdateExpectedDeliveryDate(purchaseOrderId, expectedDate);
                        MessageBox.Show(this, "Purchase order updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(this, "Could not update the purchase order.\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };
                Controls.Add(btnSaveChanges);
                btnSaveChanges.BringToFront();

                var btnCancelOrder = new PremierButton
                {
                    BackColor = PremierTheme.Accent,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Color.White,
                    Location = new Point(550, 690),
                    Size = new Size(130, 38),
                    Text = "Cancel PO",
                    UseVisualStyleBackColor = false
                };
                btnCancelOrder.FlatAppearance.BorderSize = 0;
                btnCancelOrder.Click += (s, e) =>
                {
                    if (MessageBox.Show(this, "Are you sure you want to cancel this purchase order?", "Confirm Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        try
                        {
                            repository.CancelPurchaseOrder(purchaseOrderId);
                            MessageBox.Show(this, "Purchase order cancelled.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            DialogResult = DialogResult.OK;
                            Close();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(this, "Could not cancel the purchase order.\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                };
                Controls.Add(btnCancelOrder);
                btnCancelOrder.BringToFront();
            }

            if (isOpen || string.Equals(status, "Cancelled", StringComparison.OrdinalIgnoreCase))
            {
                var btnDelete = new PremierButton
                {
                    BackColor = PremierTheme.HoverAccent,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Color.White,
                    Location = new Point(isOpen ? 410 : 690, 690),
                    Size = new Size(130, 38),
                    Text = "Delete PO",
                    UseVisualStyleBackColor = false
                };
                btnDelete.FlatAppearance.BorderSize = 0;
                btnDelete.Click += (s, e) =>
                {
                    if (MessageBox.Show(this, "Are you sure you want to permanently delete this purchase order?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        try
                        {
                            repository.DeletePurchaseOrder(purchaseOrderId);
                            MessageBox.Show(this, "Purchase order deleted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            DialogResult = DialogResult.OK;
                            Close();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(this, "Could not delete the purchase order.\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                };
                Controls.Add(btnDelete);
                btnDelete.BringToFront();
            }
        }

        private void ConfigureDatabaseControls()
        {
            Text = "Create Purchase Order";
            lblTitle.Text = "Create Purchase Order";
            lblSubtitle.Text = "Select an approved purchase request and supplier to create its purchase order.";
            lblPurchaseRequestId.Text = "Approved Purchase Request";
            lblSupplierId.Text = "Supplier / Quotation";
            lblApprovedBy.Text = "Created By (User ID)";
            lblDetailsHint.Text = "The approved request lines and quantities will be copied into this purchase order.";
            btnClose.Text = "Cancel";

            txtPurchaseRequestId.Visible = false;
            cboPurchaseRequest = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = PremierTheme.Surface,
                ForeColor = PremierTheme.Ink,
                Font = new Font("Segoe UI", 10F),
                Location = txtPurchaseRequestId.Location,
                Size = txtPurchaseRequestId.Size,
                Anchor = txtPurchaseRequestId.Anchor
            };
            pnlSummary.Controls.Add(cboPurchaseRequest);
            cboPurchaseRequest.BringToFront();
            cboPurchaseRequest.SelectedIndexChanged += PurchaseRequest_SelectedIndexChanged;
            cboSupplierQuotation.SelectedIndexChanged += OrderSource_SelectedIndexChanged;

            foreach (Control control in pnlDetails.Controls) control.Visible = false;
            dgvRequestLines = new DataGridView
            {
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                Dock = DockStyle.Fill,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgvRequestLines.Columns.Add("Item", "Item");
            dgvRequestLines.Columns.Add("Quantity", "Quantity");
            dgvRequestLines.Columns.Add("UnitPrice", "Unit Price");
            dgvRequestLines.Columns.Add("Subtotal", "Subtotal");
            PremierTheme.ApplyPalette(dgvRequestLines);
            pnlDetails.Controls.Add(dgvRequestLines);
            dgvRequestLines.BringToFront();

            btnCreateOrder = new PremierButton
            {
                BackColor = PremierTheme.DarkAccent,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(690, 690),
                Size = new Size(130, 38),
                Text = "Create Order",
                UseVisualStyleBackColor = false
            };
            btnCreateOrder.FlatAppearance.BorderSize = 0;
            btnCreateOrder.Click += CreateOrder_Click;
            Controls.Add(btnCreateOrder);
            btnCreateOrder.BringToFront();
        }

        private void PurchaseRequest_SelectedIndexChanged(object sender, EventArgs e)
        {
            var request = cboPurchaseRequest.SelectedItem as ApprovedPurchaseRequest;
            txtPurchaseRequestId.Text = request == null ? String.Empty : request.Id.ToString();
            cboSupplierQuotation.Items.Clear();
            dgvRequestLines.Rows.Clear();
            txtTotalAmount.Text = 0m.ToString("C2", CultureInfo.CurrentCulture);
            if (request == null) return;

            try
            {
                cboSupplierQuotation.Items.AddRange(repository.GetOrderSources(request.Id).ToArray());
                if (cboSupplierQuotation.Items.Count > 0) cboSupplierQuotation.SelectedIndex = 0;
                else
                {
                    LoadLines(repository.GetRequestLines(request.Id));
                    MessageBox.Show(this, "No active suppliers are available. Add a supplier before creating the purchase order.",
                        "No suppliers", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not load the purchase request details or suppliers.\n\n" + ex.Message,
                    "Purchase order", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OrderSource_SelectedIndexChanged(object sender, EventArgs e)
        {
            var request = cboPurchaseRequest.SelectedItem as ApprovedPurchaseRequest;
            var source = cboSupplierQuotation.SelectedItem as PurchaseOrderSource;
            if (request == null || source == null) return;
            try
            {
                var lines = source.QuotationId.HasValue
                    ? repository.GetQuotationLines(source.QuotationId.Value)
                    : repository.GetRequestLines(request.Id);
                LoadLines(lines, source.QuotationId.HasValue);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not load the selected supplier or quotation lines.\n\n" + ex.Message,
                    "Purchase order", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadLines(DataTable lines, bool quotation = false)
        {
            dgvRequestLines.Rows.Clear();
            decimal total = 0m;
            foreach (DataRow line in lines.Rows)
            {
                var quantity = Convert.ToInt32(line[quotation ? "quoted_quantity" : "quantity"]);
                var unitPrice = Convert.ToDecimal(line[quotation ? "quoted_unit_price" : "estimated_unit_price"]);
                var subtotal = quantity * unitPrice;
                dgvRequestLines.Rows.Add(line["item_name"], quantity,
                    unitPrice.ToString("C2", CultureInfo.CurrentCulture), subtotal.ToString("C2", CultureInfo.CurrentCulture));
                total += subtotal;
            }
            txtTotalAmount.Text = total.ToString("C2", CultureInfo.CurrentCulture);
        }

        private void CreateOrder_Click(object sender, EventArgs e)
        {
            var request = cboPurchaseRequest.SelectedItem as ApprovedPurchaseRequest;
            var source = cboSupplierQuotation.SelectedItem as PurchaseOrderSource;
            if (request == null || source == null)
            {
                MessageBox.Show(this, "Select an approved purchase request and a supplier or quotation.",
                    "Missing details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DateTime? expectedDate = dtpExpectedDeliveryDate.Checked
                    ? (DateTime?)dtpExpectedDeliveryDate.Value.Date
                    : null;
                var result = repository.CreatePurchaseOrder(request.Id, source, expectedDate);
                if (result.Rows.Count == 0) throw new InvalidOperationException("The database did not return the new purchase order.");
                txtPurchaseOrderId.Text = Convert.ToString(result.Rows[0]["purchase_order_id"]);
                txtPoNumber.Text = Convert.ToString(result.Rows[0]["po_number"]);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not create the purchase order. Confirm the purchase request is approved, has no active order, and its requisition is For Procurement.\n\n" + ex.Message,
                    "Purchase order", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DetailValueChanged(object sender, EventArgs e)
        {
            decimal unitPrice;
            decimal.TryParse(txtUnitPrice.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out unitPrice);
            decimal subtotal = nudQuantityOrdered.Value * unitPrice;
            txtSubtotal.Text = subtotal.ToString("N2", CultureInfo.CurrentCulture);
            txtTotalAmount.Text = subtotal.ToString("C2", CultureInfo.CurrentCulture);
        }
    }
}
