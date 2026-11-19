namespace Premier_System
{
    partial class PurchaseOrderForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlSummary;
        private System.Windows.Forms.Label lblPurchaseOrderId;
        private System.Windows.Forms.Label lblPurchaseRequestId;
        private System.Windows.Forms.Label lblSupplierId;
        private System.Windows.Forms.Label lblPoNumber;
        private System.Windows.Forms.Label lblPoDate;
        private System.Windows.Forms.Label lblExpectedDeliveryDate;
        private System.Windows.Forms.Label lblApprovedBy;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.TextBox txtPurchaseOrderId;
        private System.Windows.Forms.TextBox txtPurchaseRequestId;
        private System.Windows.Forms.ComboBox cboSupplierQuotation;
        private System.Windows.Forms.TextBox txtPoNumber;
        private System.Windows.Forms.DateTimePicker dtpPoDate;
        private System.Windows.Forms.DateTimePicker dtpExpectedDeliveryDate;
        private System.Windows.Forms.TextBox txtApprovedBy;
        private System.Windows.Forms.TextBox txtTotalAmount;
        private System.Windows.Forms.Label lblDetails;
        private System.Windows.Forms.Label lblDetailsHint;
        private System.Windows.Forms.Panel pnlDetails;
        private System.Windows.Forms.Label lblPrDetailId;
        private System.Windows.Forms.Label lblItemId;
        private System.Windows.Forms.Label lblQuantityOrdered;
        private System.Windows.Forms.Label lblUnitPrice;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.TextBox txtPrDetailId;
        private System.Windows.Forms.TextBox txtItemId;
        private System.Windows.Forms.NumericUpDown nudQuantityOrdered;
        private System.Windows.Forms.TextBox txtUnitPrice;
        private System.Windows.Forms.TextBox txtSubtotal;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlSummary = new System.Windows.Forms.Panel();
            this.lblPurchaseOrderId = new System.Windows.Forms.Label();
            this.lblPurchaseRequestId = new System.Windows.Forms.Label();
            this.lblSupplierId = new System.Windows.Forms.Label();
            this.lblPoNumber = new System.Windows.Forms.Label();
            this.lblPoDate = new System.Windows.Forms.Label();
            this.lblExpectedDeliveryDate = new System.Windows.Forms.Label();
            this.lblApprovedBy = new System.Windows.Forms.Label();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.txtPurchaseOrderId = new System.Windows.Forms.TextBox();
            this.txtPurchaseRequestId = new System.Windows.Forms.TextBox();
            this.cboSupplierQuotation = new System.Windows.Forms.ComboBox();
            this.txtPoNumber = new System.Windows.Forms.TextBox();
            this.dtpPoDate = new System.Windows.Forms.DateTimePicker();
            this.dtpExpectedDeliveryDate = new System.Windows.Forms.DateTimePicker();
            this.txtApprovedBy = new System.Windows.Forms.TextBox();
            this.txtTotalAmount = new System.Windows.Forms.TextBox();
            this.lblDetails = new System.Windows.Forms.Label();
            this.lblDetailsHint = new System.Windows.Forms.Label();
            this.pnlDetails = new System.Windows.Forms.Panel();
            this.lblPrDetailId = new System.Windows.Forms.Label();
            this.lblItemId = new System.Windows.Forms.Label();
            this.lblQuantityOrdered = new System.Windows.Forms.Label();
            this.lblUnitPrice = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.txtPrDetailId = new System.Windows.Forms.TextBox();
            this.txtItemId = new System.Windows.Forms.TextBox();
            this.nudQuantityOrdered = new System.Windows.Forms.NumericUpDown();
            this.txtUnitPrice = new System.Windows.Forms.TextBox();
            this.txtSubtotal = new System.Windows.Forms.TextBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlSummary.SuspendLayout();
            this.pnlDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantityOrdered)).BeginInit();
            this.SuspendLayout();
            // Header
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height = 94;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(43, 53, 61);
            this.lblTitle.Location = new System.Drawing.Point(28, 14);
            this.lblTitle.Text = "Purchase Order";
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(112, 122, 130);
            this.lblSubtitle.Location = new System.Drawing.Point(31, 57);
            this.lblSubtitle.Text = "Review order information and the item being purchased";
            // Order summary
            this.pnlSummary.BackColor = System.Drawing.Color.White;
            this.pnlSummary.Location = new System.Drawing.Point(28, 116);
            this.pnlSummary.Size = new System.Drawing.Size(924, 270);
            this.lblPurchaseOrderId.AutoSize = true;
            this.lblPurchaseOrderId.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPurchaseOrderId.ForeColor = System.Drawing.Color.FromArgb(83, 94, 102);
            this.lblPurchaseOrderId.Location = new System.Drawing.Point(24, 18);
            this.lblPurchaseOrderId.Text = "Purchase Order ID";
            this.lblPurchaseRequestId.AutoSize = true;
            this.lblPurchaseRequestId.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPurchaseRequestId.ForeColor = System.Drawing.Color.FromArgb(83, 94, 102);
            this.lblPurchaseRequestId.Location = new System.Drawing.Point(329, 18);
            this.lblPurchaseRequestId.Text = "Purchase Request ID";
            this.lblSupplierId.AutoSize = true;
            this.lblSupplierId.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSupplierId.ForeColor = System.Drawing.Color.FromArgb(83, 94, 102);
            this.lblSupplierId.Location = new System.Drawing.Point(634, 18);
            this.lblSupplierId.Text = "Supplier Quotation";
            this.lblPoNumber.AutoSize = true;
            this.lblPoNumber.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPoNumber.ForeColor = System.Drawing.Color.FromArgb(83, 94, 102);
            this.lblPoNumber.Location = new System.Drawing.Point(24, 91);
            this.lblPoNumber.Text = "PO Number";
            this.lblPoDate.AutoSize = true;
            this.lblPoDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPoDate.ForeColor = System.Drawing.Color.FromArgb(83, 94, 102);
            this.lblPoDate.Location = new System.Drawing.Point(329, 91);
            this.lblPoDate.Text = "PO Date";
            this.lblExpectedDeliveryDate.AutoSize = true;
            this.lblExpectedDeliveryDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblExpectedDeliveryDate.ForeColor = System.Drawing.Color.FromArgb(83, 94, 102);
            this.lblExpectedDeliveryDate.Location = new System.Drawing.Point(634, 91);
            this.lblExpectedDeliveryDate.Text = "Expected Delivery Date";
            this.lblApprovedBy.AutoSize = true;
            this.lblApprovedBy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblApprovedBy.ForeColor = System.Drawing.Color.FromArgb(83, 94, 102);
            this.lblApprovedBy.Location = new System.Drawing.Point(24, 164);
            this.lblApprovedBy.Text = "Approved By (User ID)";
            this.lblTotalAmount.AutoSize = true;
            this.lblTotalAmount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalAmount.ForeColor = System.Drawing.Color.FromArgb(83, 94, 102);
            this.lblTotalAmount.Location = new System.Drawing.Point(634, 164);
            this.lblTotalAmount.Text = "Total Amount";
            this.txtPurchaseOrderId.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPurchaseOrderId.Location = new System.Drawing.Point(24, 44);
            this.txtPurchaseOrderId.Size = new System.Drawing.Size(270, 27);
            this.txtPurchaseOrderId.ReadOnly = true;
            this.txtPurchaseOrderId.BackColor = System.Drawing.Color.FromArgb(245, 247, 248);
            this.txtPurchaseRequestId.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPurchaseRequestId.Location = new System.Drawing.Point(329, 44);
            this.txtPurchaseRequestId.Size = new System.Drawing.Size(270, 27);
            this.txtPurchaseRequestId.ReadOnly = true;
            this.txtPurchaseRequestId.BackColor = System.Drawing.Color.FromArgb(245, 247, 248);
            this.cboSupplierQuotation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSupplierQuotation.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboSupplierQuotation.Location = new System.Drawing.Point(634, 44);
            this.cboSupplierQuotation.Size = new System.Drawing.Size(266, 27);
            this.txtPoNumber.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPoNumber.Location = new System.Drawing.Point(24, 117);
            this.txtPoNumber.Size = new System.Drawing.Size(270, 27);
            this.txtPoNumber.ReadOnly = true;
            this.txtPoNumber.BackColor = System.Drawing.Color.FromArgb(245, 247, 248);
            this.dtpPoDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpPoDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpPoDate.Location = new System.Drawing.Point(329, 117);
            this.dtpPoDate.Size = new System.Drawing.Size(270, 27);
            this.dtpExpectedDeliveryDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpExpectedDeliveryDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpExpectedDeliveryDate.Location = new System.Drawing.Point(634, 117);
            this.dtpExpectedDeliveryDate.ShowCheckBox = true;
            this.dtpExpectedDeliveryDate.Checked = false;
            this.dtpExpectedDeliveryDate.Size = new System.Drawing.Size(266, 27);
            this.txtApprovedBy.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtApprovedBy.Location = new System.Drawing.Point(24, 190);
            this.txtApprovedBy.Size = new System.Drawing.Size(270, 27);
            this.txtApprovedBy.ReadOnly = true;
            this.txtApprovedBy.BackColor = System.Drawing.Color.FromArgb(245, 247, 248);
            this.txtTotalAmount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTotalAmount.Location = new System.Drawing.Point(634, 190);
            this.txtTotalAmount.Size = new System.Drawing.Size(266, 27);
            this.txtTotalAmount.ReadOnly = true;
            this.txtTotalAmount.BackColor = System.Drawing.Color.FromArgb(245, 247, 248);
            this.txtTotalAmount.Text = "0.00";
            this.pnlSummary.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblPurchaseOrderId, this.lblPurchaseRequestId, this.lblSupplierId,
                this.lblPoNumber, this.lblPoDate, this.lblExpectedDeliveryDate,
                this.lblApprovedBy, this.lblTotalAmount,
                this.txtPurchaseOrderId, this.txtPurchaseRequestId, this.cboSupplierQuotation,
                this.txtPoNumber, this.dtpPoDate, this.dtpExpectedDeliveryDate,
                this.txtApprovedBy, this.txtTotalAmount });
            // Detail fields
            this.lblDetails.AutoSize = true;
            this.lblDetails.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblDetails.ForeColor = System.Drawing.Color.FromArgb(43, 53, 61);
            this.lblDetails.Location = new System.Drawing.Point(28, 405);
            this.lblDetails.Text = "Purchase Order Detail";
            this.lblDetailsHint.AutoSize = true;
            this.lblDetailsHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailsHint.ForeColor = System.Drawing.Color.FromArgb(112, 122, 130);
            this.lblDetailsHint.Location = new System.Drawing.Point(29, 433);
            this.lblDetailsHint.Text = "Enter the PR detail and item IDs, quantity, and unit price. Subtotal calculates automatically.";
            this.pnlDetails.BackColor = System.Drawing.Color.White;
            this.pnlDetails.Location = new System.Drawing.Point(28, 463);
            this.pnlDetails.Size = new System.Drawing.Size(924, 205);
            this.lblPrDetailId.AutoSize = true;
            this.lblPrDetailId.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPrDetailId.ForeColor = System.Drawing.Color.FromArgb(83, 94, 102);
            this.lblPrDetailId.Location = new System.Drawing.Point(24, 22);
            this.lblPrDetailId.Text = "PR Detail ID";
            this.lblItemId.AutoSize = true;
            this.lblItemId.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblItemId.ForeColor = System.Drawing.Color.FromArgb(83, 94, 102);
            this.lblItemId.Location = new System.Drawing.Point(329, 22);
            this.lblItemId.Text = "Item ID";
            this.lblQuantityOrdered.AutoSize = true;
            this.lblQuantityOrdered.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblQuantityOrdered.ForeColor = System.Drawing.Color.FromArgb(83, 94, 102);
            this.lblQuantityOrdered.Location = new System.Drawing.Point(634, 22);
            this.lblQuantityOrdered.Text = "Quantity Ordered";
            this.lblUnitPrice.AutoSize = true;
            this.lblUnitPrice.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUnitPrice.ForeColor = System.Drawing.Color.FromArgb(83, 94, 102);
            this.lblUnitPrice.Location = new System.Drawing.Point(24, 102);
            this.lblUnitPrice.Text = "Unit Price";
            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSubtotal.ForeColor = System.Drawing.Color.FromArgb(83, 94, 102);
            this.lblSubtotal.Location = new System.Drawing.Point(329, 102);
            this.lblSubtotal.Text = "Subtotal";
            this.txtPrDetailId.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPrDetailId.Location = new System.Drawing.Point(24, 48);
            this.txtPrDetailId.Size = new System.Drawing.Size(270, 27);
            this.txtItemId.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtItemId.Location = new System.Drawing.Point(329, 48);
            this.txtItemId.Size = new System.Drawing.Size(270, 27);
            this.nudQuantityOrdered.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudQuantityOrdered.Location = new System.Drawing.Point(634, 48);
            this.nudQuantityOrdered.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudQuantityOrdered.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudQuantityOrdered.Size = new System.Drawing.Size(266, 27);
            this.nudQuantityOrdered.ValueChanged += new System.EventHandler(this.DetailValueChanged);
            this.txtUnitPrice.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtUnitPrice.Location = new System.Drawing.Point(24, 128);
            this.txtUnitPrice.Size = new System.Drawing.Size(270, 27);
            this.txtUnitPrice.TextChanged += new System.EventHandler(this.DetailValueChanged);
            this.txtSubtotal.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSubtotal.Location = new System.Drawing.Point(329, 128);
            this.txtSubtotal.Size = new System.Drawing.Size(270, 27);
            this.txtSubtotal.ReadOnly = true;
            this.txtSubtotal.BackColor = System.Drawing.Color.FromArgb(245, 247, 248);
            this.txtSubtotal.Text = "0.00";
            this.pnlDetails.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblPrDetailId, this.lblItemId,
                this.lblQuantityOrdered, this.lblUnitPrice, this.lblSubtotal,
                this.txtPrDetailId, this.txtItemId,
                this.nudQuantityOrdered, this.txtUnitPrice, this.txtSubtotal });
            // Footer
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(43, 53, 61);
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(832, 690);
            this.btnClose.Size = new System.Drawing.Size(120, 38);
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(246, 248, 249);
            this.ClientSize = new System.Drawing.Size(980, 750);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.pnlDetails);
            this.Controls.Add(this.lblDetailsHint);
            this.Controls.Add(this.lblDetails);
            this.Controls.Add(this.pnlSummary);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PurchaseOrderForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Purchase Order";
            this.CancelButton = this.btnClose;
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSummary.ResumeLayout(false);
            this.pnlSummary.PerformLayout();
            this.pnlDetails.ResumeLayout(false);
            this.pnlDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantityOrdered)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

    }
}
