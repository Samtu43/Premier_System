namespace Premier_System
{
    partial class QuotationEditor
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.GroupBox detailsGroupBox;
        private System.Windows.Forms.Label quotationNumberLabel;
        private System.Windows.Forms.Label purchaseRequestLabel;
        private System.Windows.Forms.Label supplierLabel;
        private System.Windows.Forms.Label quoteDateLabel;
        private System.Windows.Forms.Label validUntilLabel;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.TextBox numberTextBox;
        private System.Windows.Forms.TextBox purchaseRequestTextBox;
        private System.Windows.Forms.TextBox supplierTextBox;
        private System.Windows.Forms.TextBox quoteDateTextBox;
        private System.Windows.Forms.DateTimePicker validUntilPicker;
        private System.Windows.Forms.ComboBox statusComboBox;
        private System.Windows.Forms.Label itemsLabel;
        private System.Windows.Forms.DataGridView itemsGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn prDetailIdColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn itemNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn requestedQuantityColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn quotedQuantityColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn quotedUnitPriceColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn subtotalColumn;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.Button saveButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.titleLabel = new System.Windows.Forms.Label();
            this.detailsGroupBox = new System.Windows.Forms.GroupBox();
            this.quotationNumberLabel = new System.Windows.Forms.Label();
            this.purchaseRequestLabel = new System.Windows.Forms.Label();
            this.supplierLabel = new System.Windows.Forms.Label();
            this.quoteDateLabel = new System.Windows.Forms.Label();
            this.validUntilLabel = new System.Windows.Forms.Label();
            this.statusLabel = new System.Windows.Forms.Label();
            this.numberTextBox = new System.Windows.Forms.TextBox();
            this.purchaseRequestTextBox = new System.Windows.Forms.TextBox();
            this.supplierTextBox = new System.Windows.Forms.TextBox();
            this.quoteDateTextBox = new System.Windows.Forms.TextBox();
            this.validUntilPicker = new System.Windows.Forms.DateTimePicker();
            this.statusComboBox = new System.Windows.Forms.ComboBox();
            this.itemsLabel = new System.Windows.Forms.Label();
            this.itemsGrid = new System.Windows.Forms.DataGridView();
            this.prDetailIdColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.itemNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.requestedQuantityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quotedQuantityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quotedUnitPriceColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.subtotalColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cancelButton = new Premier_System.PremierButton();
            this.saveButton = new Premier_System.PremierButton();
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
            this.Text = "Quotation Editor";
            // Title
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.titleLabel.Location = new System.Drawing.Point(28, 20);
            this.titleLabel.Text = "Quotation Editor";
            // Details group
            this.detailsGroupBox.BackColor = System.Drawing.Color.White;
            this.detailsGroupBox.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.detailsGroupBox.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.detailsGroupBox.Location = new System.Drawing.Point(28, 76);
            this.detailsGroupBox.Size = new System.Drawing.Size(924, 210);
            this.detailsGroupBox.Text = "Quotation Details";
            // Labels and fields
            this.quotationNumberLabel.AutoSize = true;
            this.quotationNumberLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.quotationNumberLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.quotationNumberLabel.Location = new System.Drawing.Point(20, 34);
            this.quotationNumberLabel.Text = "Quotation #";
            this.purchaseRequestLabel.AutoSize = true;
            this.purchaseRequestLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.purchaseRequestLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.purchaseRequestLabel.Location = new System.Drawing.Point(250, 34);
            this.purchaseRequestLabel.Text = "Linked PR #";
            this.supplierLabel.AutoSize = true;
            this.supplierLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.supplierLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.supplierLabel.Location = new System.Drawing.Point(480, 34);
            this.supplierLabel.Text = "Supplier";
            this.quoteDateLabel.AutoSize = true;
            this.quoteDateLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.quoteDateLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.quoteDateLabel.Location = new System.Drawing.Point(20, 112);
            this.quoteDateLabel.Text = "Quote Date";
            this.validUntilLabel.AutoSize = true;
            this.validUntilLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.validUntilLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.validUntilLabel.Location = new System.Drawing.Point(250, 112);
            this.validUntilLabel.Text = "Valid Until";
            this.statusLabel.AutoSize = true;
            this.statusLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.statusLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.statusLabel.Location = new System.Drawing.Point(480, 112);
            this.statusLabel.Text = "Status";
            this.numberTextBox.ReadOnly = true;
            this.numberTextBox.BackColor = System.Drawing.Color.White;
            this.numberTextBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numberTextBox.Location = new System.Drawing.Point(20, 60);
            this.numberTextBox.Size = new System.Drawing.Size(200, 27);
            this.purchaseRequestTextBox.ReadOnly = true;
            this.purchaseRequestTextBox.BackColor = System.Drawing.Color.White;
            this.purchaseRequestTextBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.purchaseRequestTextBox.Location = new System.Drawing.Point(250, 60);
            this.purchaseRequestTextBox.Size = new System.Drawing.Size(200, 27);
            this.supplierTextBox.ReadOnly = true;
            this.supplierTextBox.BackColor = System.Drawing.Color.White;
            this.supplierTextBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.supplierTextBox.Location = new System.Drawing.Point(480, 60);
            this.supplierTextBox.Size = new System.Drawing.Size(410, 27);
            this.quoteDateTextBox.ReadOnly = true;
            this.quoteDateTextBox.BackColor = System.Drawing.Color.White;
            this.quoteDateTextBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.quoteDateTextBox.Location = new System.Drawing.Point(20, 138);
            this.quoteDateTextBox.Size = new System.Drawing.Size(200, 27);
            this.validUntilPicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.validUntilPicker.Location = new System.Drawing.Point(250, 138);
            this.validUntilPicker.Size = new System.Drawing.Size(200, 27);
            this.statusComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.statusComboBox.Items.AddRange(new object[] { "Pending", "Received", "Awarded", "Rejected", "Expired" });
            this.statusComboBox.Location = new System.Drawing.Point(480, 138);
            this.statusComboBox.Size = new System.Drawing.Size(410, 27);
            this.detailsGroupBox.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.quotationNumberLabel, this.purchaseRequestLabel, this.supplierLabel,
                this.quoteDateLabel, this.validUntilLabel, this.statusLabel,
                this.numberTextBox, this.purchaseRequestTextBox, this.supplierTextBox,
                this.quoteDateTextBox, this.validUntilPicker, this.statusComboBox });
            // Items
            this.itemsLabel.AutoSize = true;
            this.itemsLabel.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.itemsLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.itemsLabel.Location = new System.Drawing.Point(28, 304);
            this.itemsLabel.Text = "Quotation Items";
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
            this.itemsGrid.Location = new System.Drawing.Point(28, 338);
            this.itemsGrid.Size = new System.Drawing.Size(924, 285);
            this.prDetailIdColumn.HeaderText = "PRDETAIL_ID";
            this.prDetailIdColumn.Name = "PrDetailId";
            this.prDetailIdColumn.ReadOnly = true;
            this.itemNameColumn.HeaderText = "ITEM NAME";
            this.itemNameColumn.Name = "ItemName";
            this.itemNameColumn.ReadOnly = true;
            this.requestedQuantityColumn.HeaderText = "PR QUANTITY";
            this.requestedQuantityColumn.Name = "RequestedQuantity";
            this.requestedQuantityColumn.ReadOnly = true;
            this.requestedQuantityColumn.Visible = false;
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
            this.saveButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.saveButton.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.saveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.saveButton.ForeColor = System.Drawing.Color.White;
            this.saveButton.Location = new System.Drawing.Point(832, 660);
            this.saveButton.Size = new System.Drawing.Size(120, 38);
            this.saveButton.Text = "Save";
            this.saveButton.Click += new System.EventHandler(this.Save);
            this.CancelButton = this.cancelButton;
            this.AcceptButton = this.saveButton;
            // Add controls
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.detailsGroupBox);
            this.Controls.Add(this.itemsLabel);
            this.Controls.Add(this.itemsGrid);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.saveButton);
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
this.saveButton.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.saveButton.ForeColor = System.Drawing.Color.White;
this.saveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.saveButton.UseVisualStyleBackColor = false;
this.saveButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.saveButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.saveButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.numberTextBox.BackColor = System.Drawing.Color.White;
this.numberTextBox.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.purchaseRequestTextBox.BackColor = System.Drawing.Color.White;
this.purchaseRequestTextBox.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.supplierTextBox.BackColor = System.Drawing.Color.White;
this.supplierTextBox.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.quoteDateTextBox.BackColor = System.Drawing.Color.White;
this.quoteDateTextBox.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.validUntilPicker.BackColor = System.Drawing.Color.White;
this.validUntilPicker.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.statusComboBox.BackColor = System.Drawing.Color.White;
this.statusComboBox.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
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
            this.detailsGroupBox.BackColor = System.Drawing.Color.White;
            this.quotationNumberLabel.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.purchaseRequestLabel.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.supplierLabel.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.quoteDateLabel.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.validUntilLabel.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.statusLabel.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.numberTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.purchaseRequestTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.supplierTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.quoteDateTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.itemsLabel.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.itemsGrid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.itemsGrid.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.itemsGrid.RowTemplate.Height = 34;
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

    }
}
