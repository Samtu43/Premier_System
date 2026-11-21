namespace Premier_System
{
    partial class AddItemForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblItemName = new System.Windows.Forms.Label();
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cboCategory = new System.Windows.Forms.ComboBox();
            this.lnkNewCategory = new System.Windows.Forms.LinkLabel();
            this.lblUnitOfMeasure = new System.Windows.Forms.Label();
            this.cboUnitOfMeasure = new System.Windows.Forms.ComboBox();
            this.lblReorderPoint = new System.Windows.Forms.Label();
            this.numReorderPoint = new System.Windows.Forms.NumericUpDown();
            this.lblReorderHint = new System.Windows.Forms.Label();
            this.lblStockNotice = new System.Windows.Forms.Label();
            this.lblRequiredFields = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSaveItem = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numReorderPoint)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(28, 24);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(480, 38);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Add item";
            this.lblTitle.UseMnemonic = false;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(116)))), ((int)(((byte)(125)))));
            this.lblSubtitle.Location = new System.Drawing.Point(30, 70);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(480, 26);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Create an inventory item.";
            this.lblSubtitle.UseMnemonic = false;
            // 
            // 
            // 
            // 
            // 
            // 
            // 
            // lblItemName
            // 
            this.lblItemName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblItemName.Location = new System.Drawing.Point(30, 123);
            this.lblItemName.Name = "lblItemName";
            this.lblItemName.Size = new System.Drawing.Size(480, 24);
            this.lblItemName.TabIndex = 4;
            this.lblItemName.Text = "Item name *";
            this.lblItemName.UseMnemonic = false;
            // 
            // txtItemName
            // 
            this.txtItemName.Location = new System.Drawing.Point(30, 153);
            this.txtItemName.MaxLength = 150;
            this.txtItemName.Name = "txtItemName";
            this.txtItemName.Size = new System.Drawing.Size(480, 25);
            this.txtItemName.TabIndex = 1;
            // 
            // lblCategory
            // 
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCategory.Location = new System.Drawing.Point(30, 212);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(232, 24);
            this.lblCategory.TabIndex = 5;
            this.lblCategory.Text = "Category *";
            this.lblCategory.UseMnemonic = false;
            // 
            // cboCategory
            // 
            this.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategory.Location = new System.Drawing.Point(30, 242);
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.Size = new System.Drawing.Size(232, 25);
            this.cboCategory.TabIndex = 2;
            // 
            // lblUnitOfMeasure
            // 
            this.lblUnitOfMeasure.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblUnitOfMeasure.Location = new System.Drawing.Point(278, 212);
            this.lblUnitOfMeasure.Name = "lblUnitOfMeasure";
            this.lblUnitOfMeasure.Size = new System.Drawing.Size(232, 24);
            this.lblUnitOfMeasure.TabIndex = 6;
            this.lblUnitOfMeasure.Text = "Unit of measure *";
            this.lblUnitOfMeasure.UseMnemonic = false;
            // 
            // cboUnitOfMeasure
            // 
            this.cboUnitOfMeasure.Location = new System.Drawing.Point(278, 242);
            this.cboUnitOfMeasure.MaxLength = 20;
            this.cboUnitOfMeasure.Name = "cboUnitOfMeasure";
            this.cboUnitOfMeasure.Size = new System.Drawing.Size(232, 25);
            this.cboUnitOfMeasure.TabIndex = 3;
            // 
            // lnkNewCategory
            this.lnkNewCategory.AutoSize = true;
            this.lnkNewCategory.Location = new System.Drawing.Point(30, 273);
            this.lnkNewCategory.Name = "lnkNewCategory";
            this.lnkNewCategory.Size = new System.Drawing.Size(112, 20);
            this.lnkNewCategory.Text = "+ New Category";
            this.lnkNewCategory.LinkColor = System.Drawing.Color.FromArgb(43, 83, 125);
            this.lnkNewCategory.ActiveLinkColor = System.Drawing.Color.FromArgb(0, 112, 192);
            this.lnkNewCategory.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lnkNewCategory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lnkNewCategory.TabIndex = 12;
            this.lnkNewCategory.AccessibleName = "Create a new item category";
            // lblReorderPoint
            // 
            this.lblReorderPoint.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblReorderPoint.Location = new System.Drawing.Point(30, 455);
            this.lblReorderPoint.Name = "lblReorderPoint";
            this.lblReorderPoint.Size = new System.Drawing.Size(480, 24);
            this.lblReorderPoint.TabIndex = 7;
            this.lblReorderPoint.Text = "Reorder point";
            this.lblReorderPoint.UseMnemonic = false;
            // 
            // numReorderPoint
            // 
            this.numReorderPoint.Location = new System.Drawing.Point(30, 485);
            this.numReorderPoint.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.numReorderPoint.Name = "numReorderPoint";
            this.numReorderPoint.Size = new System.Drawing.Size(232, 25);
            this.numReorderPoint.TabIndex = 4;
            // 
            // lblReorderHint
            // 
            this.lblReorderHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReorderHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(116)))), ((int)(((byte)(125)))));
            this.lblReorderHint.Location = new System.Drawing.Point(30, 523);
            this.lblReorderHint.Name = "lblReorderHint";
            this.lblReorderHint.Size = new System.Drawing.Size(480, 24);
            this.lblReorderHint.TabIndex = 8;
            this.lblReorderHint.Text = "Stock threshold used to identify low-stock items.";
            this.lblReorderHint.UseMnemonic = false;
            // 
            // lblStockNotice
            // 
            this.lblStockNotice.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStockNotice.Location = new System.Drawing.Point(30, 576);
            this.lblStockNotice.Name = "lblStockNotice";
            this.lblStockNotice.Size = new System.Drawing.Size(480, 48);
            this.lblStockNotice.TabIndex = 9;
            this.lblStockNotice.Text = "New items start as active with zero stock.\r\nReceive items separately to increase " +
    "stock.";
            this.lblStockNotice.UseMnemonic = false;
            // 
            // lblRequiredFields
            // 
            this.lblRequiredFields.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRequiredFields.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(116)))), ((int)(((byte)(125)))));
            this.lblRequiredFields.Location = new System.Drawing.Point(30, 649);
            this.lblRequiredFields.Name = "lblRequiredFields";
            this.lblRequiredFields.Size = new System.Drawing.Size(200, 24);
            this.lblRequiredFields.TabIndex = 10;
            this.lblRequiredFields.Text = "* Required fields";
            this.lblRequiredFields.UseMnemonic = false;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Location = new System.Drawing.Point(254, 695);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(120, 42);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnSaveItem
            // 
            this.btnSaveItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(53)))), ((int)(((byte)(61)))));
            this.btnSaveItem.Enabled = false;
            this.btnSaveItem.FlatAppearance.BorderSize = 0;
            this.btnSaveItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveItem.ForeColor = System.Drawing.Color.White;
            this.btnSaveItem.Location = new System.Drawing.Point(390, 695);
            this.btnSaveItem.Name = "btnSaveItem";
            this.btnSaveItem.Size = new System.Drawing.Size(120, 42);
            this.btnSaveItem.TabIndex = 6;
            this.btnSaveItem.Text = "Save Item";
            this.btnSaveItem.UseVisualStyleBackColor = false;
            // 
            // AddItemForm
            // 
            this.pnlNewCategory = new System.Windows.Forms.Panel();
            this.pnlNewCategory.Name = "pnlNewCategory";
            this.pnlNewCategory.Location = new System.Drawing.Point(30, 301);
            this.pnlNewCategory.Size = new System.Drawing.Size(480, 138);
            this.pnlNewCategory.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlNewCategory);
            this.lblNewCategoryName = new System.Windows.Forms.Label();
            this.lblNewCategoryName.Name = "lblNewCategoryName";
            this.lblNewCategoryName.Location = new System.Drawing.Point(14, 10);
            this.lblNewCategoryName.Size = new System.Drawing.Size(450, 24);
            this.lblNewCategoryName.Text = "New category name *";
            this.pnlNewCategory.Controls.Add(this.lblNewCategoryName);
            this.txtNewCategoryName = new System.Windows.Forms.TextBox();
            this.txtNewCategoryName.Name = "txtNewCategoryName";
            this.txtNewCategoryName.Location = new System.Drawing.Point(14, 39);
            this.txtNewCategoryName.Size = new System.Drawing.Size(450, 25);
            this.txtNewCategoryName.MaxLength = 100;
            this.txtNewCategoryName.AccessibleName = "New category name";
            this.pnlNewCategory.Controls.Add(this.txtNewCategoryName);
            this.btnCancelNewCategory = new System.Windows.Forms.Button();
            this.btnCancelNewCategory.Name = "btnCancelNewCategory";
            this.btnCancelNewCategory.Location = new System.Drawing.Point(190, 81);
            this.btnCancelNewCategory.Size = new System.Drawing.Size(110, 34);
            this.btnCancelNewCategory.Text = "Cancel";
            this.btnCancelNewCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelNewCategory.BackColor = System.Drawing.Color.White;
            this.pnlNewCategory.Controls.Add(this.btnCancelNewCategory);
            this.btnSaveCategory = new System.Windows.Forms.Button();
            this.btnSaveCategory.Name = "btnSaveCategory";
            this.btnSaveCategory.Location = new System.Drawing.Point(310, 81);
            this.btnSaveCategory.Size = new System.Drawing.Size(154, 34);
            this.btnSaveCategory.Text = "Save Category";
            this.btnSaveCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveCategory.BackColor = System.Drawing.Color.FromArgb(43, 53, 61);
            this.btnSaveCategory.ForeColor = System.Drawing.Color.White;
            this.btnSaveCategory.Enabled = false;
            this.pnlNewCategory.Controls.Add(this.btnSaveCategory);
            this.lnkNewCategory.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkNewCategory_LinkClicked);
            this.btnCancelNewCategory.Click += new System.EventHandler(this.btnCancelNewCategory_Click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(540, 764);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblItemName);
            this.Controls.Add(this.txtItemName);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.cboCategory);
            this.Controls.Add(this.lnkNewCategory);
            this.Controls.Add(this.lblUnitOfMeasure);
            this.Controls.Add(this.cboUnitOfMeasure);
            this.Controls.Add(this.lblReorderPoint);
            this.Controls.Add(this.numReorderPoint);
            this.Controls.Add(this.lblReorderHint);
            this.Controls.Add(this.lblStockNotice);
            this.Controls.Add(this.lblRequiredFields);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSaveItem);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(53)))), ((int)(((byte)(61)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddItemForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add Item";
            this.Load += new System.EventHandler(this.AddItemForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numReorderPoint)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion
        private System.Windows.Forms.Panel pnlNewCategory;
        private System.Windows.Forms.Label lblNewCategoryName;
        private System.Windows.Forms.TextBox txtNewCategoryName;
        private System.Windows.Forms.Button btnCancelNewCategory;
        private System.Windows.Forms.Button btnSaveCategory;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblItemName;
        private System.Windows.Forms.TextBox txtItemName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.LinkLabel lnkNewCategory;
        private System.Windows.Forms.Label lblUnitOfMeasure;
        private System.Windows.Forms.ComboBox cboUnitOfMeasure;
        private System.Windows.Forms.Label lblReorderPoint;
        private System.Windows.Forms.NumericUpDown numReorderPoint;
        private System.Windows.Forms.Label lblReorderHint;
        private System.Windows.Forms.Label lblStockNotice;
        private System.Windows.Forms.Label lblRequiredFields;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSaveItem;
    }
}
