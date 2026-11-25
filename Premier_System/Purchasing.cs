using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class PurchasingControl : UserControl
    {
        private readonly PurchaseRequestRepository purchaseRequestRepository = new PurchaseRequestRepository();
        private readonly PurchaseOrderRepository purchaseOrderRepository = new PurchaseOrderRepository();
        private readonly SupplierRepository supplierRepository = new SupplierRepository();
        private readonly SupplierQuotationRepository supplierQuotationRepository = new SupplierQuotationRepository();

        public PurchasingControl()
        {
            InitializeComponent();
            PremierTheme.EnableRowHover(dgvRecords);
            PremierTheme.Apply(this);
            foreach (var button in new[]
            {
                btnPurchaseRequest, btnPurchaseOrders, btnSupplierQuotations,
                btnSupplier, btnAddRecord
            })
            {
                button.Resize += (sender, e) => SetRoundedRegion(button);
                SetRoundedRegion(button);
            }
            dgvRecords.Resize += dgvRecords_Resize;
            dgvRecords.RowsAdded += dgvRecords_RowsAdded;
            dgvRecords.RowsRemoved += dgvRecords_RowsRemoved;
            dgvRecords.CellDoubleClick += dgvRecords_CellDoubleClick;
            ShowPurchaseRequests();
        }

        private static void SetRoundedRegion(Control control)
        {
            if (control.Width < 2 || control.Height < 2) return;
            const int diameter = 12;
            using (var path = new GraphicsPath())
            {
                var bounds = new Rectangle(0, 0, control.Width, control.Height);
                path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
                path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
                path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
                path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();
                var oldRegion = control.Region;
                control.Region = new Region(path);
                if (oldRegion != null) oldRegion.Dispose();
            }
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
                    try
                    {
                        var approvedRequisitions = purchaseRequestRepository.GetEligibleRequisitions();
                        if (approvedRequisitions.Count == 0)
                        {
                            MessageBox.Show(this, "There are no approved requisitions ready for a purchase request.",
                                "No approved requisitions", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            break;
                        }
                        using (var requestForm = new PurchaseRequestForm(approvedRequisitions))
                            if (requestForm.ShowDialog(this.FindForm()) == DialogResult.OK) ShowPurchaseRequests();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(this, "Could not load approved requisitions or create the purchase request.\n\n" + ex.Message,
                            "Purchase request", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    break;
                case "Purchase Orders":
                    try
                    {
                        using (var purchaseForm = new PurchaseOrderForm())
                            if (purchaseForm.ShowDialog(this.FindForm()) == DialogResult.OK) ShowPurchaseOrders();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(this, "Could not load approved purchase requests for a purchase order.\n\n" + ex.Message,
                            "Purchase order", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    break;
                case "Supplier Quotations":
                    try
                    {
                        using (var quotationForm = new SupplierQuotationForm())
                            if (quotationForm.ShowDialog(this.FindForm()) == DialogResult.OK) RefreshQuotationRows();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(this, "Could not load purchase requests or suppliers for a quotation.\n\n" + ex.Message,
                            "Supplier quotation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    break;
                case "Suppliers":
                    using (var SuppliersForm = new SupplierForm())
                    {
                        if (SuppliersForm.ShowDialog(this.FindForm()) == DialogResult.OK) ShowSuppliers();
                    }

                    break;
            }
        }

        private void btnPurchaseOrders_Click(object sender, EventArgs e)
        {
            ShowPurchaseOrders();
            SetActiveButton(btnPurchaseOrders);
        }

        private void ShowPurchaseOrders()
        {
            ShowSection("Purchase Orders", "Purchase orders linked to approved purchase requests. Double-click a row to view and edit details.",
                "+ Purchase Order", "PO #", "PR #", "Supplier", "Order Date", "Total Amount", "Status");
            try
            {
                foreach (System.Data.DataRow order in purchaseOrderRepository.GetPurchaseOrders().Rows)
                {
                    var rowIndex = dgvRecords.Rows.Add(order["po_number"], order["pr_number"], order["supplier_name"],
                        Convert.ToDateTime(order["po_date"]).ToShortDateString(),
                        Convert.ToDecimal(order["total_amount"]).ToString("C2"), order["status"]);
                    dgvRecords.Rows[rowIndex].Tag = Convert.ToInt32(order["purchase_order_id"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not load purchase orders from the database.\n\n" + ex.Message,
                    "Purchase order", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            ResizePurchasingRows();
        }

        private void btnSupplierQuotations_Click(object sender, EventArgs e)
        {
            ShowSection(
                "Supplier Quotations",
                "Compare supplier quotations linked to purchase requests.",
                "+ Supplier Quotation",
                "Quotation #", "Linked PR #", "Supplier", "Quote Date", "Valid Until", "Total Amount", "Status");
            RefreshQuotationRows();
            SetActiveButton(btnSupplierQuotations);
        }

        private void btnSupplier_Click(object sender, EventArgs e)
        {
            ShowSuppliers();
            SetActiveButton(btnSupplier);
        }

        private void ShowSuppliers()
        {
            ShowSection("Suppliers", "Supplier records from the purchasing database. Double-click a row to view and edit details.", "+ Supplier",
                "Supplier ID", "Code", "Supplier Name", "Contact", "Phone", "Email", "Status");
            try
            {
                foreach (System.Data.DataRow supplier in supplierRepository.GetSuppliers().Rows)
                    dgvRecords.Rows.Add(supplier["supplier_id"], supplier["supplier_code"], supplier["supplier_name"],
                        supplier["contact_person"] == DBNull.Value ? "" : supplier["contact_person"],
                        supplier["phone"] == DBNull.Value ? "" : supplier["phone"],
                        supplier["email"] == DBNull.Value ? "" : supplier["email"],
                        Convert.ToBoolean(supplier["is_active"]) ? "Active" : "Inactive");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not load suppliers from the database.\n\n" + ex.Message,
                    "Suppliers", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            ResizePurchasingRows();
        }

        private void dgvRecords_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var section = Convert.ToString(btnAddRecord.Tag);
            var tag = dgvRecords.Rows[e.RowIndex].Tag;

            if (section == "Suppliers")
            {
                if (dgvRecords.Columns.Contains("Supplier ID") && dgvRecords.Rows[e.RowIndex].Cells["Supplier ID"].Value != null)
                {
                    if (int.TryParse(dgvRecords.Rows[e.RowIndex].Cells["Supplier ID"].Value.ToString(), out int supplierId))
                    {
                        using (var suppliersForm = new SupplierForm(supplierId))
                        {
                            if (suppliersForm.ShowDialog(this.FindForm()) == DialogResult.OK)
                            {
                                ShowSuppliers();
                            }
                        }
                    }
                }
            }
            else if (section == "Purchase Requests")
            {
                if (tag != null && int.TryParse(tag.ToString(), out int prId))
                {
                    using (var requestForm = new PurchaseRequestForm(prId))
                    {
                        if (requestForm.ShowDialog(this.FindForm()) == DialogResult.OK)
                        {
                            ShowPurchaseRequests();
                        }
                    }
                }
            }
            else if (section == "Supplier Quotations")
            {
                int quotationId;
                if (tag == null || !int.TryParse(tag.ToString(), out quotationId)) return;
                try
                {
                    using (var details = new InventoryRecordDetailsForm(BusinessDocumentKind.Quotation, quotationId))
                        details.ShowDialog(FindForm());
                }
                catch (Exception ex) { MessageBox.Show(this, ex.Message, "Quotation unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            }
            else if (section == "Purchase Orders")
            {
                if (tag != null && int.TryParse(tag.ToString(), out int poId))
                {
                    using (var orderForm = new PurchaseOrderForm(poId))
                    {
                        if (orderForm.ShowDialog(this.FindForm()) == DialogResult.OK)
                        {
                            ShowPurchaseOrders();
                        }
                    }
                }
            }
        }

        private void ShowPurchaseRequests()
        {
            ShowSection("Purchase Requests", "Requisition shortages and inventory replenishment requests appear here. Double-click a pending request to enter prices and review it.",
                "+ Purchase Request", "PR #", "Source Reference", "Requested By", "Request Date", "Total Amount", "Status");
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            try
            {
                foreach (System.Data.DataRow request in purchaseRequestRepository.GetPurchaseRequests().Rows)
                {
                    var rowIndex = dgvRecords.Rows.Add(request["pr_number"], PurchaseRequestRepository.GetSourceReference(request), request["requested_by_name"],
                        Convert.ToDateTime(request["request_date"]).ToShortDateString(),
                        Convert.ToDecimal(request["total_amount"]).ToString("C2"), request["approval_status"]);
                    dgvRecords.Rows[rowIndex].Tag = Convert.ToInt32(request["purchase_request_id"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not load purchase requests from the database.\n\n" + ex.Message,
                    "Purchase request", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            ResizePurchasingRows();
            SetActiveButton(btnPurchaseRequest);
        }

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
            foreach (DataGridViewRow row in dgvRecords.Rows)
                row.Height = 36;
        }

        private void RefreshQuotationRows()
        {
            if (Convert.ToString(btnAddRecord.Tag) != "Supplier Quotations") return;
            dgvRecords.Rows.Clear();
            try
            {
                foreach (System.Data.DataRow quotation in supplierQuotationRepository.GetQuotations().Rows)
                {
                    int index = dgvRecords.Rows.Add(quotation["quotation_number"], quotation["pr_number"], quotation["supplier_name"],
                        Convert.ToDateTime(quotation["quotation_date"]).ToShortDateString(),
                        Convert.ToDateTime(quotation["valid_until"]).ToShortDateString(),
                        Convert.ToDecimal(quotation["total_amount"]).ToString("C2"), quotation["status"]);
                    dgvRecords.Rows[index].Tag = Convert.ToInt32(quotation["quotation_id"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not load supplier quotations from the database.\n\n" + ex.Message,
                    "Supplier quotations", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            ResizePurchasingRows();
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
                PremierTheme.ApplyPalette(dialog);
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
                button.BackColor = PremierTheme.HoverAccent;
                button.ForeColor = PremierTheme.Ink;
                button.FlatAppearance.MouseOverBackColor = PremierTheme.SteelAccent;
                button.FlatAppearance.MouseDownBackColor = PremierTheme.ActiveAccent;
                button.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F, System.Drawing.FontStyle.Regular);
            }

            activeButton.BackColor = PremierTheme.ActiveAccent;
            activeButton.ForeColor = PremierTheme.Ink;
            activeButton.FlatAppearance.MouseOverBackColor = PremierTheme.ActiveAccent;
            activeButton.FlatAppearance.MouseDownBackColor = PremierTheme.ActiveAccent;
            activeButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F, System.Drawing.FontStyle.Bold);
        }
    }

}
