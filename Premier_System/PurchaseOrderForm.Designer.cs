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
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.TextBox txtPurchaseOrderId;
        private System.Windows.Forms.TextBox txtPurchaseRequestId;
        private System.Windows.Forms.TextBox txtSupplierId;
        private System.Windows.Forms.TextBox txtPoNumber;
        private System.Windows.Forms.DateTimePicker dtpPoDate;
        private System.Windows.Forms.DateTimePicker dtpExpectedDeliveryDate;
        private System.Windows.Forms.TextBox txtApprovedBy;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.TextBox txtTotalAmount;
        private System.Windows.Forms.Label lblDetails;
        private System.Windows.Forms.Label lblDetailsHint;
        private System.Windows.Forms.Panel pnlDetails;
        private System.Windows.Forms.Label lblPoDetailId;
        private System.Windows.Forms.Label lblPrDetailId;
        private System.Windows.Forms.Label lblItemId;
        private System.Windows.Forms.Label lblQuantityOrdered;
        private System.Windows.Forms.Label lblUnitPrice;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.TextBox txtPoDetailId;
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
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.txtPurchaseOrderId = new System.Windows.Forms.TextBox();
            this.txtPurchaseRequestId = new System.Windows.Forms.TextBox();
            this.txtSupplierId = new System.Windows.Forms.TextBox();
            this.txtPoNumber = new System.Windows.Forms.TextBox();
            this.dtpPoDate = new System.Windows.Forms.DateTimePicker();
            this.dtpExpectedDeliveryDate = new System.Windows.Forms.DateTimePicker();
            this.txtApprovedBy = new System.Windows.Forms.TextBox();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.txtTotalAmount = new System.Windows.Forms.TextBox();
            this.lblDetails = new System.Windows.Forms.Label();
            this.lblDetailsHint = new System.Windows.Forms.Label();
            this.pnlDetails = new System.Windows.Forms.Panel();
            this.lblPoDetailId = new System.Windows.Forms.Label();
            this.lblPrDetailId = new System.Windows.Forms.Label();
            this.lblItemId = new System.Windows.Forms.Label();
            this.lblQuantityOrdered = new System.Windows.Forms.Label();
            this.lblUnitPrice = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.txtPoDetailId = new System.Windows.Forms.TextBox();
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
            AddLabel(this.lblPurchaseOrderId, "Purchase Order ID", 24, 18);
            AddLabel(this.lblPurchaseRequestId, "Purchase Request ID", 329, 18);
            AddLabel(this.lblSupplierId, "Supplier ID", 634, 18);
            AddLabel(this.lblPoNumber, "PO Number", 24, 91);
            AddLabel(this.lblPoDate, "PO Date", 329, 91);
            AddLabel(this.lblExpectedDeliveryDate, "Expected Delivery Date", 634, 91);
            AddLabel(this.lblApprovedBy, "Approved By (User ID)", 24, 164);
            AddLabel(this.lblStatus, "Status", 329, 164);
            AddLabel(this.lblTotalAmount, "Total Amount", 634, 164);
            AddReadOnlyTextBox(this.txtPurchaseOrderId, 24, 44, 270);
            AddTextBox(this.txtPurchaseRequestId, 329, 44, 270);
            AddTextBox(this.txtSupplierId, 634, 44, 266);
            AddReadOnlyTextBox(this.txtPoNumber, 24, 117, 270);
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
            AddTextBox(this.txtApprovedBy, 24, 190, 270);
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboStatus.Items.AddRange(new object[] { "Open", "Partially Delivered", "Completed", "Cancelled" });
            this.cboStatus.Location = new System.Drawing.Point(329, 190);
            this.cboStatus.Size = new System.Drawing.Size(270, 27);
            this.cboStatus.SelectedIndex = 0;
            AddReadOnlyTextBox(this.txtTotalAmount, 634, 190, 266);
            this.txtTotalAmount.Text = "0.00";
            this.pnlSummary.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblPurchaseOrderId, this.lblPurchaseRequestId, this.lblSupplierId,
                this.lblPoNumber, this.lblPoDate, this.lblExpectedDeliveryDate,
                this.lblApprovedBy, this.lblStatus, this.lblTotalAmount,
                this.txtPurchaseOrderId, this.txtPurchaseRequestId, this.txtSupplierId,
                this.txtPoNumber, this.dtpPoDate, this.dtpExpectedDeliveryDate,
                this.txtApprovedBy, this.cboStatus, this.txtTotalAmount });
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
            AddLabel(this.lblPoDetailId, "PO Detail ID", 24, 22);
            AddLabel(this.lblPrDetailId, "PR Detail ID", 329, 22);
            AddLabel(this.lblItemId, "Item ID", 634, 22);
            AddLabel(this.lblQuantityOrdered, "Quantity Ordered", 24, 102);
            AddLabel(this.lblUnitPrice, "Unit Price", 329, 102);
            AddLabel(this.lblSubtotal, "Subtotal", 634, 102);
            AddReadOnlyTextBox(this.txtPoDetailId, 24, 48, 270);
            AddTextBox(this.txtPrDetailId, 329, 48, 270);
            AddTextBox(this.txtItemId, 634, 48, 266);
            this.nudQuantityOrdered.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudQuantityOrdered.Location = new System.Drawing.Point(24, 128);
            this.nudQuantityOrdered.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudQuantityOrdered.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudQuantityOrdered.Size = new System.Drawing.Size(270, 27);
            this.nudQuantityOrdered.ValueChanged += new System.EventHandler(this.DetailValueChanged);
            AddTextBox(this.txtUnitPrice, 329, 128, 270);
            this.txtUnitPrice.TextChanged += new System.EventHandler(this.DetailValueChanged);
            AddReadOnlyTextBox(this.txtSubtotal, 634, 128, 266);
            this.txtSubtotal.Text = "0.00";
            this.pnlDetails.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblPoDetailId, this.lblPrDetailId, this.lblItemId,
                this.lblQuantityOrdered, this.lblUnitPrice, this.lblSubtotal,
                this.txtPoDetailId, this.txtPrDetailId, this.txtItemId,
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

        private void AddLabel(System.Windows.Forms.Label label, string text, int x, int y)
        {
            label.AutoSize = true;
            label.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            label.ForeColor = System.Drawing.Color.FromArgb(83, 94, 102);
            label.Location = new System.Drawing.Point(x, y);
            label.Text = text;
        }

        private void AddTextBox(System.Windows.Forms.TextBox textBox, int x, int y, int width)
        {
            textBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            textBox.Location = new System.Drawing.Point(x, y);
            textBox.Size = new System.Drawing.Size(width, 27);
        }

        private void AddReadOnlyTextBox(System.Windows.Forms.TextBox textBox, int x, int y, int width)
        {
            AddTextBox(textBox, x, y, width);
            textBox.ReadOnly = true;
            textBox.BackColor = System.Drawing.Color.FromArgb(245, 247, 248);
        }
    }
}
