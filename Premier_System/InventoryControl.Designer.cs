namespace Premier_System
{
    partial class InventoryControl
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblInventoryTitle = new System.Windows.Forms.Label();
            this.lblTotalItemsTitle = new System.Windows.Forms.Label();
            this.lblLowStockTitle = new System.Windows.Forms.Label();
            this.lblOutOfStockTitle = new System.Windows.Forms.Label();
            this.lblTotalItems = new System.Windows.Forms.Label();
            this.lblLowStock = new System.Windows.Forms.Label();
            this.lblOutOfStock = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.btnItemsTab = new System.Windows.Forms.Button();
            this.btnStockCheckTab = new System.Windows.Forms.Button();
            this.btnIssuanceTab = new System.Windows.Forms.Button();
            this.btnStockLedgerTab = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSectionTitle = new System.Windows.Forms.Label();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.lblSelectedItem = new System.Windows.Forms.Label();
            this.btnEditItem = new System.Windows.Forms.Button();
            this.btnDeactivateItem = new System.Windows.Forms.Button();
            this.btnAdjustStock = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            this.SuspendLayout();
            // 
            // lblInventoryTitle
            // 
            this.lblInventoryTitle.AutoSize = true;
            this.lblInventoryTitle.Location = new System.Drawing.Point(27, 24);
            this.lblInventoryTitle.Name = "lblInventoryTitle";
            this.lblInventoryTitle.Size = new System.Drawing.Size(150, 13);
            this.lblInventoryTitle.TabIndex = 0;
            this.lblInventoryTitle.Text = "INVENTORY MANAGEMENT";
            this.lblInventoryTitle.Click += new System.EventHandler(this.lblInventoryTitle_Click);
            // 
            // lblTotalItemsTitle
            // 
            this.lblTotalItemsTitle.AutoSize = true;
            this.lblTotalItemsTitle.Location = new System.Drawing.Point(91, 101);
            this.lblTotalItemsTitle.Name = "lblTotalItemsTitle";
            this.lblTotalItemsTitle.Size = new System.Drawing.Size(78, 13);
            this.lblTotalItemsTitle.TabIndex = 1;
            this.lblTotalItemsTitle.Text = "TOTAL ITEMS";
            this.lblTotalItemsTitle.Click += new System.EventHandler(this.lblTotalItemsTitle_Click);
            // 
            // lblLowStockTitle
            // 
            this.lblLowStockTitle.AutoSize = true;
            this.lblLowStockTitle.Location = new System.Drawing.Point(213, 101);
            this.lblLowStockTitle.Name = "lblLowStockTitle";
            this.lblLowStockTitle.Size = new System.Drawing.Size(74, 13);
            this.lblLowStockTitle.TabIndex = 2;
            this.lblLowStockTitle.Text = "LOW STOCK ";
            this.lblLowStockTitle.Click += new System.EventHandler(this.lblLowStockTitle_Click);
            // 
            // lblOutOfStockTitle
            // 
            this.lblOutOfStockTitle.AutoSize = true;
            this.lblOutOfStockTitle.Location = new System.Drawing.Point(306, 101);
            this.lblOutOfStockTitle.Name = "lblOutOfStockTitle";
            this.lblOutOfStockTitle.Size = new System.Drawing.Size(89, 13);
            this.lblOutOfStockTitle.TabIndex = 3;
            this.lblOutOfStockTitle.Text = "OUT OF STOCK ";
            this.lblOutOfStockTitle.Click += new System.EventHandler(this.lblOutOfStockTitle_Click);
            // 
            // lblTotalItems
            // 
            this.lblTotalItems.AutoSize = true;
            this.lblTotalItems.Location = new System.Drawing.Point(106, 135);
            this.lblTotalItems.Name = "lblTotalItems";
            this.lblTotalItems.Size = new System.Drawing.Size(19, 13);
            this.lblTotalItems.TabIndex = 4;
            this.lblTotalItems.Text = "20";
            this.lblTotalItems.Click += new System.EventHandler(this.lblTotalItems_Click);
            // 
            // lblLowStock
            // 
            this.lblLowStock.AutoSize = true;
            this.lblLowStock.Location = new System.Drawing.Point(216, 135);
            this.lblLowStock.Name = "lblLowStock";
            this.lblLowStock.Size = new System.Drawing.Size(13, 13);
            this.lblLowStock.TabIndex = 5;
            this.lblLowStock.Text = "8";
            this.lblLowStock.Click += new System.EventHandler(this.lblLowStock_Click);
            // 
            // lblOutOfStock
            // 
            this.lblOutOfStock.AutoSize = true;
            this.lblOutOfStock.Location = new System.Drawing.Point(332, 135);
            this.lblOutOfStock.Name = "lblOutOfStock";
            this.lblOutOfStock.Size = new System.Drawing.Size(13, 13);
            this.lblOutOfStock.TabIndex = 6;
            this.lblOutOfStock.Text = "3";
            this.lblOutOfStock.Click += new System.EventHandler(this.lblOutOfStock_Click);
            // 
            // btnItemsTab
            // 
            this.btnItemsTab.Location = new System.Drawing.Point(49, 170);
            this.btnItemsTab.Name = "btnItemsTab";
            this.btnItemsTab.Size = new System.Drawing.Size(100, 38);
            this.btnItemsTab.TabIndex = 7;
            this.btnItemsTab.Text = "Items";
            this.btnItemsTab.UseVisualStyleBackColor = true;
            this.btnItemsTab.Click += new System.EventHandler(this.btnItemsTab_Click);
            // 
            // btnStockCheckTab
            // 
            this.btnStockCheckTab.Location = new System.Drawing.Point(155, 170);
            this.btnStockCheckTab.Name = "btnStockCheckTab";
            this.btnStockCheckTab.Size = new System.Drawing.Size(100, 38);
            this.btnStockCheckTab.TabIndex = 7;
            this.btnStockCheckTab.Text = "Stock Check";
            this.btnStockCheckTab.UseVisualStyleBackColor = true;
            this.btnStockCheckTab.Click += new System.EventHandler(this.btnStockCheckTab_Click);
            // 
            // btnIssuanceTab
            // 
            this.btnIssuanceTab.Location = new System.Drawing.Point(261, 170);
            this.btnIssuanceTab.Name = "btnIssuanceTab";
            this.btnIssuanceTab.Size = new System.Drawing.Size(100, 38);
            this.btnIssuanceTab.TabIndex = 7;
            this.btnIssuanceTab.Text = "Issuance";
            this.btnIssuanceTab.UseVisualStyleBackColor = true;
            this.btnIssuanceTab.Click += new System.EventHandler(this.btnIssuanceTab_Click);
            // 
            // btnStockLedgerTab
            // 
            this.btnStockLedgerTab.Location = new System.Drawing.Point(367, 170);
            this.btnStockLedgerTab.Name = "btnStockLedgerTab";
            this.btnStockLedgerTab.Size = new System.Drawing.Size(100, 38);
            this.btnStockLedgerTab.TabIndex = 7;
            this.btnStockLedgerTab.Text = "Stock Ledger";
            this.btnStockLedgerTab.UseVisualStyleBackColor = true;
            this.btnStockLedgerTab.Click += new System.EventHandler(this.btnStockLedgerTab_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtSearch.Location = new System.Drawing.Point(49, 244);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(312, 20);
            this.txtSearch.TabIndex = 8;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // lblSectionTitle
            // 
            this.lblSectionTitle.AutoSize = true;
            this.lblSectionTitle.Location = new System.Drawing.Point(49, 225);
            this.lblSectionTitle.Name = "lblSectionTitle";
            this.lblSectionTitle.Size = new System.Drawing.Size(113, 13);
            this.lblSectionTitle.TabIndex = 9;
            this.lblSectionTitle.Text = "ITEM MANAGEMENT";
            this.lblSectionTitle.Click += new System.EventHandler(this.lblSectionTitle_Click);
            // 
            // btnAddItem
            // 
            this.btnAddItem.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnAddItem.Location = new System.Drawing.Point(367, 244);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(75, 23);
            this.btnAddItem.TabIndex = 10;
            this.btnAddItem.Text = "Add Item";
            this.btnAddItem.UseVisualStyleBackColor = true;
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            // 
            // dgvItems
            // 
            this.dgvItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItems.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvItems.Location = new System.Drawing.Point(52, 288);
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.Size = new System.Drawing.Size(415, 187);
            this.dgvItems.TabIndex = 11;
            this.dgvItems.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvItems_CellContentClick);
            // 
            // lblSelectedItem
            // 
            this.lblSelectedItem.AutoSize = true;
            this.lblSelectedItem.Location = new System.Drawing.Point(52, 499);
            this.lblSelectedItem.Name = "lblSelectedItem";
            this.lblSelectedItem.Size = new System.Drawing.Size(110, 13);
            this.lblSelectedItem.TabIndex = 12;
            this.lblSelectedItem.Text = "  Selected Item: None";
            this.lblSelectedItem.Click += new System.EventHandler(this.lblSelectedItem_Click);
            // 
            // btnEditItem
            // 
            this.btnEditItem.Location = new System.Drawing.Point(64, 547);
            this.btnEditItem.Name = "btnEditItem";
            this.btnEditItem.Size = new System.Drawing.Size(75, 23);
            this.btnEditItem.TabIndex = 13;
            this.btnEditItem.Text = "Edit Item";
            this.btnEditItem.UseVisualStyleBackColor = true;
            this.btnEditItem.Click += new System.EventHandler(this.btnEditItem_Click);
            // 
            // btnDeactivateItem
            // 
            this.btnDeactivateItem.Location = new System.Drawing.Point(165, 547);
            this.btnDeactivateItem.Name = "btnDeactivateItem";
            this.btnDeactivateItem.Size = new System.Drawing.Size(75, 23);
            this.btnDeactivateItem.TabIndex = 14;
            this.btnDeactivateItem.Text = "Deactivate Item";
            this.btnDeactivateItem.UseVisualStyleBackColor = true;
            this.btnDeactivateItem.Click += new System.EventHandler(this.btnDeactivateItem_Click);
            // 
            // btnAdjustStock
            // 
            this.btnAdjustStock.Location = new System.Drawing.Point(261, 546);
            this.btnAdjustStock.Name = "btnAdjustStock";
            this.btnAdjustStock.Size = new System.Drawing.Size(75, 23);
            this.btnAdjustStock.TabIndex = 15;
            this.btnAdjustStock.Text = "Adjust Stock";
            this.btnAdjustStock.UseVisualStyleBackColor = true;
            this.btnAdjustStock.Click += new System.EventHandler(this.btnAdjustStock_Click);
            // 
            // InventoryControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(710, 679);
            this.Controls.Add(this.btnAdjustStock);
            this.Controls.Add(this.btnDeactivateItem);
            this.Controls.Add(this.btnEditItem);
            this.Controls.Add(this.lblSelectedItem);
            this.Controls.Add(this.dgvItems);
            this.Controls.Add(this.btnAddItem);
            this.Controls.Add(this.lblSectionTitle);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnStockLedgerTab);
            this.Controls.Add(this.btnIssuanceTab);
            this.Controls.Add(this.btnStockCheckTab);
            this.Controls.Add(this.btnItemsTab);
            this.Controls.Add(this.lblOutOfStock);
            this.Controls.Add(this.lblLowStock);
            this.Controls.Add(this.lblTotalItems);
            this.Controls.Add(this.lblOutOfStockTitle);
            this.Controls.Add(this.lblLowStockTitle);
            this.Controls.Add(this.lblTotalItemsTitle);
            this.Controls.Add(this.lblInventoryTitle);
            this.Name = "InventoryControl";
            this.Text = "InventoryControl";
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblInventoryTitle;
        private System.Windows.Forms.Label lblTotalItemsTitle;
        private System.Windows.Forms.Label lblLowStockTitle;
        private System.Windows.Forms.Label lblOutOfStockTitle;
        private System.Windows.Forms.Label lblTotalItems;
        private System.Windows.Forms.Label lblLowStock;
        private System.Windows.Forms.Label lblOutOfStock;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Button btnItemsTab;
        private System.Windows.Forms.Button btnStockCheckTab;
        private System.Windows.Forms.Button btnIssuanceTab;
        private System.Windows.Forms.Button btnStockLedgerTab;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSectionTitle;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.Label lblSelectedItem;
        private System.Windows.Forms.Button btnEditItem;
        private System.Windows.Forms.Button btnDeactivateItem;
        private System.Windows.Forms.Button btnAdjustStock;
    }
}
