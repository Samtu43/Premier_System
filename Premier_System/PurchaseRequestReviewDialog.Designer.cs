namespace Premier_System
{
    partial class PurchaseRequestReviewDialog
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox budgetStatus;
        private System.Windows.Forms.ComboBox approvalStatus;
        private System.Windows.Forms.NumericUpDown estimatedUnitPrice;
        private System.Windows.Forms.NumericUpDown quantity;
        private System.Windows.Forms.TextBox subtotal;
        private System.Windows.Forms.TextBox totalAmountField;
        private System.Windows.Forms.TextBox txtForRf;
        private System.Windows.Forms.TextBox txtRequestedBy;
        private System.Windows.Forms.TextBox txtRequestDate;
        private System.Windows.Forms.Label title, requestSection, requisitionRefLabel, itemSection, itemLabel;
        private System.Windows.Forms.Label quantityLabel, unitPriceLabel, subtotalLabel, totalLabel, reviewSection;
        private System.Windows.Forms.Label budgetLabel, approvalLabel, remarksLabel, prLabel;
        private System.Windows.Forms.TextBox remarks, requisitionRef, prNumber, item;
        private System.Windows.Forms.Button cancelButton, saveButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.budgetStatus = new System.Windows.Forms.ComboBox();
            this.approvalStatus = new System.Windows.Forms.ComboBox();
            this.estimatedUnitPrice = new System.Windows.Forms.NumericUpDown();
            this.quantity = new System.Windows.Forms.NumericUpDown();
            this.subtotal = new System.Windows.Forms.TextBox();
            this.totalAmountField = new System.Windows.Forms.TextBox();
            this.txtForRf = new System.Windows.Forms.TextBox();
            this.txtRequestedBy = new System.Windows.Forms.TextBox();
            this.txtRequestDate = new System.Windows.Forms.TextBox();
            this.title = new System.Windows.Forms.Label();
            this.requestSection = new System.Windows.Forms.Label();
            this.requisitionRefLabel = new System.Windows.Forms.Label();
            this.itemSection = new System.Windows.Forms.Label();
            this.itemLabel = new System.Windows.Forms.Label();
            this.quantityLabel = new System.Windows.Forms.Label();
            this.unitPriceLabel = new System.Windows.Forms.Label();
            this.subtotalLabel = new System.Windows.Forms.Label();
            this.totalLabel = new System.Windows.Forms.Label();
            this.reviewSection = new System.Windows.Forms.Label();
            this.budgetLabel = new System.Windows.Forms.Label();
            this.approvalLabel = new System.Windows.Forms.Label();
            this.remarksLabel = new System.Windows.Forms.Label();
            this.remarks = new System.Windows.Forms.TextBox();
            this.cancelButton = new Premier_System.PremierButton();
            this.saveButton = new Premier_System.PremierButton();
            ((System.ComponentModel.ISupportInitialize)(this.estimatedUnitPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.quantity)).BeginInit();
            this.SuspendLayout();
            // Form
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(720, 660);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Review Purchase Request";
            // Title and section headings
            title.AutoSize = true; title.Location = new System.Drawing.Point(24, 20);
            title.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            title.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            requestSection.AutoSize = true; requestSection.Location = new System.Drawing.Point(24, 70);
            requestSection.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold); requestSection.Text = "REQUEST INFORMATION";
            itemSection.AutoSize = true; itemSection.Location = new System.Drawing.Point(24, 264);
            itemSection.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold); itemSection.Text = "ITEM DETAILS";
            reviewSection.AutoSize = true; reviewSection.Location = new System.Drawing.Point(24, 458);
            reviewSection.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold); reviewSection.Text = "REVIEW";
            // Request fields
            ConfigureReadOnlyField(this.txtForRf, "FOR RF", 257, 100, 205);
            ConfigureReadOnlyField(this.txtRequestedBy, "REQUESTED BY", 24, 182, 320);
            ConfigureReadOnlyField(this.txtRequestDate, "REQUEST DATE", 370, 182, 325);
            requisitionRefLabel.AutoSize = true; requisitionRefLabel.Location = new System.Drawing.Point(490, 100);
            requisitionRefLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); requisitionRefLabel.Text = "REQUISITION REF";
            this.requisitionRef = new System.Windows.Forms.TextBox();
            requisitionRef.Location = new System.Drawing.Point(490, 126); requisitionRef.Size = new System.Drawing.Size(205, 27);
            requisitionRef.ReadOnly = true; requisitionRef.BackColor = System.Drawing.Color.White;
            this.prLabel = new System.Windows.Forms.Label(); prLabel.AutoSize = true; prLabel.Location = new System.Drawing.Point(24, 100);
            prLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); prLabel.Text = "PR NO";
            this.prNumber = new System.Windows.Forms.TextBox(); prNumber.Location = new System.Drawing.Point(24, 126);
            prNumber.Size = new System.Drawing.Size(205, 27); prNumber.ReadOnly = true;
            prNumber.BackColor = System.Drawing.Color.White;
            // Item details
            itemLabel.AutoSize = true; itemLabel.Location = new System.Drawing.Point(24, 294);
            itemLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); itemLabel.Text = "ITEM";
            this.item = new System.Windows.Forms.TextBox(); item.Location = new System.Drawing.Point(24, 320);
            item.Size = new System.Drawing.Size(205, 27); item.ReadOnly = true; item.BackColor = System.Drawing.Color.White;
            quantityLabel.AutoSize = true; quantityLabel.Location = new System.Drawing.Point(257, 294);
            quantityLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); quantityLabel.Text = "QTY";
            this.quantity.Location = new System.Drawing.Point(257, 320); this.quantity.Size = new System.Drawing.Size(100, 27);
            this.quantity.Minimum = 1; this.quantity.Maximum = 1000000; this.quantity.Value = 1;
            this.quantity.ValueChanged += new System.EventHandler(this.Amount_ValueChanged);
            unitPriceLabel.AutoSize = true; unitPriceLabel.Location = new System.Drawing.Point(385, 294);
            unitPriceLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); unitPriceLabel.Text = "ESTIMATED UNIT PRICE";
            this.estimatedUnitPrice.DecimalPlaces = 2; this.estimatedUnitPrice.Maximum = 100000000;
            this.estimatedUnitPrice.ThousandsSeparator = true; this.estimatedUnitPrice.Location = new System.Drawing.Point(385, 320);
            this.estimatedUnitPrice.Size = new System.Drawing.Size(310, 27);
            this.estimatedUnitPrice.ValueChanged += new System.EventHandler(this.Amount_ValueChanged);
            subtotalLabel.AutoSize = true; subtotalLabel.Location = new System.Drawing.Point(24, 376);
            subtotalLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); subtotalLabel.Text = "SUBTOTAL";
            this.subtotal.Location = new System.Drawing.Point(24, 402); this.subtotal.Size = new System.Drawing.Size(320, 27);
            this.subtotal.ReadOnly = true; this.subtotal.BackColor = System.Drawing.Color.White;
            totalLabel.AutoSize = true; totalLabel.Location = new System.Drawing.Point(370, 376);
            totalLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); totalLabel.Text = "TOTAL AMOUNT";
            this.totalAmountField.Location = new System.Drawing.Point(370, 402); this.totalAmountField.Size = new System.Drawing.Size(325, 27);
            this.totalAmountField.ReadOnly = true; this.totalAmountField.BackColor = System.Drawing.Color.White;
            // Review controls
            budgetLabel.AutoSize = true; budgetLabel.Location = new System.Drawing.Point(24, 488);
            budgetLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); budgetLabel.Text = "BUDGET STATUS";
            ConfigureChoice(this.budgetStatus, new[] { "Pending", "Within Budget", "Over Budget" }, 24, 514, 320);
            approvalLabel.AutoSize = true; approvalLabel.Location = new System.Drawing.Point(370, 488);
            approvalLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); approvalLabel.Text = "APPROVAL";
            ConfigureChoice(this.approvalStatus, new[] { "Pending", "Approved", "Returned" }, 370, 514, 325);
            remarksLabel.AutoSize = true; remarksLabel.Location = new System.Drawing.Point(24, 552);
            remarksLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); remarksLabel.Text = "REMARKS";
            remarks.Location = new System.Drawing.Point(24, 578); remarks.Size = new System.Drawing.Size(671, 38);
            remarks.Multiline = true; remarks.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            cancelButton.Text = "Cancel"; cancelButton.Location = new System.Drawing.Point(475, 620);
            cancelButton.Size = new System.Drawing.Size(100, 28); cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            cancelButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cancelButton.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
            cancelButton.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            cancelButton.UseVisualStyleBackColor = false;
            saveButton.Text = "Save"; saveButton.Location = new System.Drawing.Point(595, 620);
            saveButton.Size = new System.Drawing.Size(100, 28); saveButton.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            saveButton.ForeColor = System.Drawing.Color.White;
            saveButton.UseVisualStyleBackColor = false;
            saveButton.Click += new System.EventHandler(this.saveButton_Click);
            this.Controls.AddRange(new System.Windows.Forms.Control[] { title, requestSection, itemSection, reviewSection,
                prLabel, prNumber, requisitionRefLabel, requisitionRef, itemLabel, item, quantityLabel, this.quantity,
                unitPriceLabel, this.estimatedUnitPrice, subtotalLabel, this.subtotal, totalLabel, this.totalAmountField,
                budgetLabel, this.budgetStatus, approvalLabel, this.approvalStatus, remarksLabel, remarks, cancelButton, saveButton,
                this.txtForRf, this.txtRequestedBy, this.txtRequestDate });
            this.CancelButton = cancelButton; this.AcceptButton = saveButton;
            ((System.ComponentModel.ISupportInitialize)(this.estimatedUnitPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.quantity)).EndInit();
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
this.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.cancelButton.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.cancelButton.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.cancelButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.cancelButton.UseVisualStyleBackColor = false;
this.cancelButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.cancelButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.cancelButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.saveButton.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.saveButton.ForeColor = System.Drawing.Color.White;
this.saveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.saveButton.UseVisualStyleBackColor = false;
this.saveButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.saveButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.saveButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.budgetStatus.BackColor = System.Drawing.Color.White;
this.budgetStatus.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.approvalStatus.BackColor = System.Drawing.Color.White;
this.approvalStatus.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.estimatedUnitPrice.BackColor = System.Drawing.Color.White;
this.estimatedUnitPrice.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.quantity.BackColor = System.Drawing.Color.White;
this.quantity.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.subtotal.BackColor = System.Drawing.Color.White;
this.subtotal.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.totalAmountField.BackColor = System.Drawing.Color.White;
this.totalAmountField.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.txtForRf.BackColor = System.Drawing.Color.White;
this.txtForRf.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.txtRequestedBy.BackColor = System.Drawing.Color.White;
this.txtRequestedBy.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.txtRequestDate.BackColor = System.Drawing.Color.White;
this.txtRequestDate.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.remarks.BackColor = System.Drawing.Color.White;
this.remarks.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.requisitionRef.BackColor = System.Drawing.Color.White;
this.requisitionRef.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.prNumber.BackColor = System.Drawing.Color.White;
this.prNumber.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.item.BackColor = System.Drawing.Color.White;
this.item.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
                        this.subtotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.totalAmountField.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtForRf.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRequestedBy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRequestDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.title.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.title.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.requestSection.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.requisitionRefLabel.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.itemSection.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.itemLabel.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.quantityLabel.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.unitPriceLabel.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.subtotalLabel.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.totalLabel.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.reviewSection.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.budgetLabel.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.approvalLabel.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.remarksLabel.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.remarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.requisitionRef.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.prLabel.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.prNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.item.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);

            this.ResumeLayout(false); this.PerformLayout();
        }

        private void ConfigureReadOnlyField(System.Windows.Forms.TextBox field, string label, int x, int y, int width)
        {
            var caption = new System.Windows.Forms.Label(); caption.AutoSize = true;
            caption.Location = new System.Drawing.Point(x, y);
            caption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); caption.Text = label;
            field.Location = new System.Drawing.Point(x, y + 26); field.Size = new System.Drawing.Size(width, 27);
            field.ReadOnly = true; field.BackColor = System.Drawing.Color.White;
            this.Controls.Add(caption);
        }

        private void ConfigureChoice(System.Windows.Forms.ComboBox combo, string[] options, int x, int y, int width)
        {
            combo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            combo.Items.AddRange(options); combo.Location = new System.Drawing.Point(x, y);
            combo.Size = new System.Drawing.Size(width, 27);
        }
    }
}
