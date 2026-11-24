namespace Premier_System
{
    partial class SupplierQuotationForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label quoteNumberLabel;
        private System.Windows.Forms.TextBox quotationNumberTextBox;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.GroupBox detailsGroupBox;
        private System.Windows.Forms.Label purchaseRequestLabel;
        private System.Windows.Forms.Label quoteDateLabel;
        private System.Windows.Forms.Label validUntilLabel;
        private System.Windows.Forms.Label suppliersLabel;
        private System.Windows.Forms.ComboBox purchaseRequestComboBox;
        private System.Windows.Forms.DateTimePicker quoteDatePicker;
        private System.Windows.Forms.DateTimePicker validUntilPicker;
        private System.Windows.Forms.CheckedListBox suppliersCheckedListBox;
        private System.Windows.Forms.Label itemsLabel;
        private System.Windows.Forms.DataGridView itemsGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn prDetailIdColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn itemNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn requestedQuantityColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn quotedQuantityColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn quotedUnitPriceColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn subtotalColumn;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.Button createButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.quoteNumberLabel = new System.Windows.Forms.Label();
            this.quotationNumberTextBox = new System.Windows.Forms.TextBox();
            this.titleLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.detailsGroupBox = new System.Windows.Forms.GroupBox();
            this.purchaseRequestLabel = new System.Windows.Forms.Label();
            this.quoteDateLabel = new System.Windows.Forms.Label();
            this.validUntilLabel = new System.Windows.Forms.Label();
            this.suppliersLabel = new System.Windows.Forms.Label();
            this.purchaseRequestComboBox = new System.Windows.Forms.ComboBox();
            this.quoteDatePicker = new System.Windows.Forms.DateTimePicker();
            this.validUntilPicker = new System.Windows.Forms.DateTimePicker();
            this.suppliersCheckedListBox = new System.Windows.Forms.CheckedListBox();
            this.itemsLabel = new System.Windows.Forms.Label();
            this.itemsGrid = new System.Windows.Forms.DataGridView();
            this.prDetailIdColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.itemNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.requestedQuantityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quotedQuantityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quotedUnitPriceColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.subtotalColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cancelButton = new Premier_System.PremierButton();
            this.createButton = new Premier_System.PremierButton();
            this.detailsGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.itemsGrid)).BeginInit();
            this.SuspendLayout();
            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(980, 720);
            this.MinimumSize = new System.Drawing.Size(900, 650);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Text = "Add Supplier Quotation";
            // Header labels
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.titleLabel.Location = new System.Drawing.Point(28, 20);
            this.titleLabel.Text = "Add Supplier Quotation";
            this.subtitleLabel.AutoSize = true;
            this.subtitleLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.subtitleLabel.Location = new System.Drawing.Point(31, 64);
            this.subtitleLabel.Text = "Choose an approved purchase request, suppliers, and quotation dates.";
            // Details group
            this.detailsGroupBox.BackColor = System.Drawing.Color.White;
            this.detailsGroupBox.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.detailsGroupBox.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.detailsGroupBox.Location = new System.Drawing.Point(28, 105);
            this.detailsGroupBox.Size = new System.Drawing.Size(924, 190);
            this.detailsGroupBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.detailsGroupBox.Text = "Quotation Details";
            // Detail labels
            this.purchaseRequestLabel.AutoSize = true;
            this.purchaseRequestLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.purchaseRequestLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.purchaseRequestLabel.Location = new System.Drawing.Point(20, 35);
            this.purchaseRequestLabel.Text = "Approved Purchase Request";
            this.quoteDateLabel.AutoSize = true;
            this.quoteDateLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.quoteDateLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.quoteDateLabel.Location = new System.Drawing.Point(440, 35);
            this.quoteDateLabel.Text = "Quotation Issue Date";
            this.validUntilLabel.AutoSize = true;
            this.validUntilLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.validUntilLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.validUntilLabel.Location = new System.Drawing.Point(670, 35);
            this.validUntilLabel.Text = "Valid Until";
            this.suppliersLabel.AutoSize = true;
            this.suppliersLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.suppliersLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.suppliersLabel.Location = new System.Drawing.Point(20, 105);
            this.suppliersLabel.Text = "Suppliers (select one or more)";
            // Purchase request
            this.purchaseRequestComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.purchaseRequestComboBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.purchaseRequestComboBox.Location = new System.Drawing.Point(20, 62);
            this.purchaseRequestComboBox.Size = new System.Drawing.Size(390, 27);
            this.purchaseRequestComboBox.SelectedIndexChanged += new System.EventHandler(this.PurchaseRequestComboBox_SelectedIndexChanged);
            // Dates
            this.quoteDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.quoteDatePicker.Location = new System.Drawing.Point(440, 62);
            this.quoteDatePicker.Size = new System.Drawing.Size(200, 27);
            this.validUntilPicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.validUntilPicker.Location = new System.Drawing.Point(670, 62);
            this.validUntilPicker.Size = new System.Drawing.Size(220, 27);
            // Suppliers
            this.suppliersCheckedListBox.CheckOnClick = true;
            this.suppliersCheckedListBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.suppliersCheckedListBox.Location = new System.Drawing.Point(20, 130);
            this.suppliersCheckedListBox.Size = new System.Drawing.Size(870, 48);
            this.suppliersCheckedListBox.MultiColumn = true;
            this.detailsGroupBox.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.purchaseRequestLabel, this.quoteDateLabel, this.validUntilLabel, this.suppliersLabel,
                this.purchaseRequestComboBox, this.quoteDatePicker, this.validUntilPicker, this.suppliersCheckedListBox });
            // Items grid
            this.itemsLabel.AutoSize = true;
            this.itemsLabel.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.itemsLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.itemsLabel.Location = new System.Drawing.Point(28, 312);
            this.itemsLabel.Text = "Items from the selected purchase request";
            this.itemsGrid.AllowUserToAddRows = false;
            this.itemsGrid.AllowUserToDeleteRows = false;
            this.itemsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.itemsGrid.BackgroundColor = System.Drawing.Color.White;
            this.itemsGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.itemsGrid.ColumnHeadersHeight = 36;
            this.itemsGrid.EnableHeadersVisualStyles = false;
            this.itemsGrid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(239, 246, 252);
            this.itemsGrid.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.itemsGrid.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.itemsGrid.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.itemsGrid.RowHeadersVisible = false;
            this.itemsGrid.RowTemplate.Height = 30;
            this.itemsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.itemsGrid.MultiSelect = false;
            this.itemsGrid.Location = new System.Drawing.Point(28, 345);
            this.itemsGrid.Size = new System.Drawing.Size(924, 280);
            this.prDetailIdColumn.HeaderText = "PRDETAIL_ID";
            this.prDetailIdColumn.Name = "PrDetailId";
            this.prDetailIdColumn.ReadOnly = true;
            this.itemNameColumn.HeaderText = "ITEM NAME";
            this.itemNameColumn.Name = "ItemName";
            this.itemNameColumn.ReadOnly = true;
            this.requestedQuantityColumn.HeaderText = "PR QUANTITY";
            this.requestedQuantityColumn.Name = "RequestedQuantity";
            this.requestedQuantityColumn.ReadOnly = true;
            this.quotedQuantityColumn.HeaderText = "QUOTED QUANTITY";
            this.quotedQuantityColumn.Name = "QuotedQuantity";
            this.quotedUnitPriceColumn.HeaderText = "QUOTED UNIT PRICE";
            this.quotedUnitPriceColumn.Name = "QuotedUnitPrice";
            this.subtotalColumn.HeaderText = "SUBTOTAL";
            this.subtotalColumn.Name = "Subtotal";
            this.subtotalColumn.ReadOnly = true;
            this.itemsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.prDetailIdColumn, this.itemNameColumn, this.requestedQuantityColumn,
                this.quotedQuantityColumn, this.quotedUnitPriceColumn, this.subtotalColumn });
            this.itemsGrid.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.ItemsGrid_CellEndEdit);
            // Buttons
            this.cancelButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cancelButton.Location = new System.Drawing.Point(712, 660);
            this.cancelButton.Size = new System.Drawing.Size(110, 38);
            this.cancelButton.Text = "Cancel";
            this.createButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.createButton.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.createButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.createButton.ForeColor = System.Drawing.Color.White;
            this.createButton.Location = new System.Drawing.Point(832, 660);
            this.createButton.Size = new System.Drawing.Size(120, 38);
            this.createButton.Text = "Create Quotations";
            this.createButton.Click += new System.EventHandler(this.SaveQuotations);
            this.CancelButton = this.cancelButton;
            this.AcceptButton = this.createButton;
            // Add controls
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.subtitleLabel);
            this.Controls.Add(this.detailsGroupBox);
            this.Controls.Add(this.itemsLabel);
            this.Controls.Add(this.itemsGrid);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.createButton);
            this.detailsGroupBox.ResumeLayout(false);
            this.detailsGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.itemsGrid)).EndInit();
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
this.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.cancelButton.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.cancelButton.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.cancelButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.cancelButton.UseVisualStyleBackColor = false;
this.cancelButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.cancelButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.cancelButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.createButton.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.createButton.ForeColor = System.Drawing.Color.White;
this.createButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.createButton.UseVisualStyleBackColor = false;
this.createButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.createButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.createButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.purchaseRequestComboBox.BackColor = System.Drawing.Color.White;
this.purchaseRequestComboBox.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.quoteDatePicker.BackColor = System.Drawing.Color.White;
this.quoteDatePicker.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.validUntilPicker.BackColor = System.Drawing.Color.White;
this.validUntilPicker.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.itemsGrid.EnableHeadersVisualStyles = false;
this.itemsGrid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(239, 246, 252);
this.itemsGrid.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.itemsGrid.DefaultCellStyle.BackColor = System.Drawing.Color.White;
this.itemsGrid.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.itemsGrid.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.itemsGrid.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.itemsGrid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
this.itemsGrid.GridColor = System.Drawing.Color.FromArgb(199, 224, 244);
                        this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.subtitleLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(88, 101, 121);
            this.detailsGroupBox.BackColor = System.Drawing.Color.White;
            this.purchaseRequestLabel.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.quoteDateLabel.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.validUntilLabel.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.suppliersLabel.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.itemsLabel.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.itemsGrid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.itemsGrid.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.itemsGrid.RowTemplate.Height = 34;
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);

            this.quoteNumberLabel.Name = "quoteNumberLabel";
            this.quoteNumberLabel.Text = "Supplier Quotation Number";
            this.quoteNumberLabel.SetBounds(440, 105, 300, 24);
            this.quotationNumberTextBox.Name = "quotationNumberTextBox";
            this.quotationNumberTextBox.SetBounds(440, 130, 450, 27);
            this.quotationNumberTextBox.MaxLength = 50;
            this.detailsGroupBox.Controls.Add(this.quoteNumberLabel);
            this.detailsGroupBox.Controls.Add(this.quotationNumberTextBox);
            this.suppliersCheckedListBox.Size = new System.Drawing.Size(390, 48);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

    }
}
