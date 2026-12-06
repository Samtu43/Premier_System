using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class PurchasingControl : UserControl
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private readonly PurchaseRequestRepository purchaseRequestRepository = new PurchaseRequestRepository();
        private readonly PurchaseOrderRepository purchaseOrderRepository = new PurchaseOrderRepository();
        private readonly SupplierRepository supplierRepository = new SupplierRepository();
        private readonly SupplierQuotationRepository supplierQuotationRepository = new SupplierQuotationRepository();

        public PurchasingControl()
        {
            InitializeComponent();
            LayoutPurchaseListFilters();
            PremierTheme.EnableRowHover(dgvRecords);
            PremierTheme.Apply(this);
            pnlSearchBox.BackColor = Color.White;
            txtSearchRecords.BackColor = Color.White;
            pnlStatusFilter.BackColor = Color.FromArgb(243, 245, 249);
            cboStatusFilter.BackColor = Color.FromArgb(243, 245, 249);
            txtSearchRecords.TextChanged += PurchaseListFilter_Changed;
            cboStatusFilter.SelectedIndexChanged += PurchaseListFilter_Changed;
            txtSearchRecords.HandleCreated += (sender, e) =>
                SetSearchCue("Search PR #, Ref #, Requester...");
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
            dgvRecords.CellContentClick += dgvRecords_CellActionClick;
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
                        if (supplierRepository.GetSuppliers(activeOnly: true).Rows.Count == 0)
                        {
                            MessageBox.Show(this, "No active suppliers are available. Add or activate a supplier before creating a purchase order.",
                                "No suppliers", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            break;
                        }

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
            ShowSection("Purchase Orders", "Purchase orders linked to approved purchase requests. Use the edit button to view and edit details.",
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
            ApplyPurchaseListFilters();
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
            ShowSection("Suppliers", "Supplier records from the purchasing database. Use the edit button to view and edit details.", "+ Supplier",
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

        private void dgvRecords_CellActionClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgvRecords.Columns[e.ColumnIndex].Name != "EditAction") return;
            dgvRecords_CellDoubleClick(sender, e);
        }

        private void ShowPurchaseRequests()
        {
            ShowSection("Purchase Requests", "Requisition shortages and inventory replenishment requests appear here. Use the edit button to enter prices and review a request.",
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
            ApplyPurchaseListFilters();
            SetActiveButton(btnPurchaseRequest);
        }

        private void PurchaseListFilter_Changed(object sender, EventArgs e)
        {
            ApplyPurchaseListFilters();
        }

        private void ApplyPurchaseListFilters()
        {
            var section = Convert.ToString(btnAddRecord.Tag);
            bool isPurchaseRequests = section == "Purchase Requests";
            bool isPurchaseOrders = section == "Purchase Orders";
            if ((!isPurchaseRequests && !isPurchaseOrders) || !dgvRecords.Columns.Contains("Status")) return;

            var query = txtSearchRecords.Text.Trim();
            var selectedStatus = Convert.ToString(cboStatusFilter.SelectedItem);
            string[] searchColumns = isPurchaseRequests
                ? new[] { "PR #", "Source Reference", "Requested By" }
                : new[] { "PO #", "PR #", "Supplier" };
            if (dgvRecords.CurrentCell != null) dgvRecords.CurrentCell = null;
            foreach (DataGridViewRow row in dgvRecords.Rows)
            {
                bool matchesSearch = String.IsNullOrEmpty(query) || searchColumns.Any(column =>
                    dgvRecords.Columns.Contains(column) &&
                    Convert.ToString(row.Cells[column].Value).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0);
                bool matchesStatus = String.IsNullOrEmpty(selectedStatus) || selectedStatus == "Status: All" ||
                    String.Equals(Convert.ToString(row.Cells["Status"].Value), selectedStatus, StringComparison.OrdinalIgnoreCase);
                row.Visible = matchesSearch && matchesStatus;
            }
        }

        private void SetSearchCue(string cue)
        {
            if (txtSearchRecords.IsHandleCreated)
                SendMessage(txtSearchRecords.Handle, 0x1501, IntPtr.Zero, cue);
        }

        private void pnlWorkspace_SizeChanged(object sender, EventArgs e)
        {
            LayoutPurchaseListFilters();
        }

        private void LayoutPurchaseListFilters()
        {
            if (pnlWorkspace == null || pnlSearchBox == null || pnlStatusFilter == null ||
                txtSearchRecords == null || cboStatusFilter == null) return;

            int width = pnlWorkspace.ClientSize.Width;
            const int margin = 16;
            const int gap = 8;
            int statusWidth = Math.Min(112, Math.Max(96, width / 12));
            int searchWidth = Math.Max(190, Math.Min(290, width / 4));
            bool compact = width < 760;
            int top = compact ? 96 : 40;
            int right = width - margin;

            pnlSearchBox.SetBounds(right - statusWidth - gap - searchWidth, top, searchWidth, 32);
            pnlStatusFilter.SetBounds(right - statusWidth, top, statusWidth, 32);
            txtSearchRecords.SetBounds(27, 5, searchWidth - 34, 22);
            cboStatusFilter.SetBounds(3, 2, statusWidth - 6, 28);
            pnlWorkspace.Padding = new Padding(16, compact ? 132 : 112, 16, 16);
        }

        private void pnlSearchBox_Paint(object sender, PaintEventArgs e)
        {
            var panel = sender as Panel;
            if (panel == null || panel.Width < 2 || panel.Height < 2) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var bounds = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
            using (var path = CreateRoundedPath(bounds, 10))
            using (var fill = new SolidBrush(Color.White))
            using (var border = new Pen(Color.FromArgb(218, 224, 233)))
            using (var icon = new Pen(Color.FromArgb(135, 145, 160), 1.5F))
            {
                e.Graphics.FillPath(fill, path);
                e.Graphics.DrawPath(border, path);
                e.Graphics.DrawEllipse(icon, 10, 9, 9, 9);
                e.Graphics.DrawLine(icon, 17, 17, 21, 21);
            }
        }

        private void pnlStatusFilter_Paint(object sender, PaintEventArgs e)
        {
            var panel = sender as Panel;
            if (panel == null || panel.Width < 2 || panel.Height < 2) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var bounds = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
            using (var path = CreateRoundedPath(bounds, 10))
            using (var fill = new SolidBrush(Color.FromArgb(243, 245, 249)))
            using (var border = new Pen(Color.FromArgb(218, 224, 233)))
            {
                e.Graphics.FillPath(fill, path);
                e.Graphics.DrawPath(border, path);
            }
        }

        private static GraphicsPath CreateRoundedPath(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void ShowSection(string title, string description, string addButtonText, params string[] columns)
        {
            lblSectionTitle.Text = title;
            lblSectionDescription.Text = description;
            btnAddRecord.Text = addButtonText;
            btnAddRecord.Tag = title;
            bool isPurchaseRequestSection = title == "Purchase Requests";
            bool isPurchaseOrderSection = title == "Purchase Orders";
            bool showListFilters = isPurchaseRequestSection || isPurchaseOrderSection;
            btnAddRecord.Visible = true;
            pnlSearchBox.Visible = showListFilters;
            pnlStatusFilter.Visible = showListFilters;
            txtSearchRecords.Visible = showListFilters;
            cboStatusFilter.Visible = showListFilters;
            SetSearchCue(isPurchaseRequestSection
                ? "Search PR #, Ref #, Requester..."
                : "Search PO #, PR #, Supplier...");
            dgvRecords.Visible = true;
            dgvRecords.Rows.Clear();
            dgvRecords.Columns.Clear();

            foreach (string column in columns)
            {
                int columnIndex = dgvRecords.Columns.Add(column, column);
                if (showListFilters) dgvRecords.Columns[columnIndex].HeaderText = column.ToUpperInvariant();
            }
            if (title == "Purchase Requests" || title == "Purchase Orders" || title == "Suppliers")
            {
                var editColumn = GridActionIcon.CreateEditColumn();
                editColumn.HeaderText = "";
                editColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dgvRecords.Columns.Add(editColumn);
                dgvRecords.Columns["EditAction"].DisplayIndex = 0;
            }
            if (showListFilters)
            {
                cboStatusFilter.Items.Clear();
                cboStatusFilter.Items.Add("Status: All");
                cboStatusFilter.Items.AddRange(isPurchaseRequestSection
                    ? new object[] { "Pending", "Approved", "Returned" }
                    : new object[] { "Open", "Partially Delivered", "Completed", "Cancelled" });
                cboStatusFilter.SelectedIndex = 0;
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


