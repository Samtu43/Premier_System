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
            this.lblItemCode = new System.Windows.Forms.Label();
            this.txtItemCode = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cboCategory = new System.Windows.Forms.ComboBox();
            this.lblUnitOfMeasure = new System.Windows.Forms.Label();
            this.cboUnitOfMeasure = new System.Windows.Forms.ComboBox();
            this.lblReorderPoint = new System.Windows.Forms.Label();
            this.numReorderPoint = new System.Windows.Forms.NumericUpDown();
            this.lblReorderHint = new System.Windows.Forms.Label();
            this.lblStockNotice = new System.Windows.Forms.Label();
            this.lblRequiredFields = new System.Windows.Forms.Label();
            this.btnCancel = new Premier_System.PremierButton();
            this.btnSaveItem = new Premier_System.PremierButton();
            ((System.ComponentModel.ISupportInitialize)(this.numReorderPoint)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(35)))), ((int)(((byte)(56)))));
            this.lblTitle.Location = new System.Drawing.Point(28, 24);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(480, 38);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Add item";
            this.lblTitle.UseMnemonic = false;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(101)))), ((int)(((byte)(121)))));
            this.lblSubtitle.Location = new System.Drawing.Point(30, 70);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(480, 26);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Create an inventory item.";
            this.lblSubtitle.UseMnemonic = false;
            // 
            // lblItemName
            // 
            this.lblItemName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblItemName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(35)))), ((int)(((byte)(56)))));
            this.lblItemName.Location = new System.Drawing.Point(30, 123);
            this.lblItemName.Name = "lblItemName";
            this.lblItemName.Size = new System.Drawing.Size(480, 24);
            this.lblItemName.TabIndex = 4;
            this.lblItemName.Text = "Item name *";
            this.lblItemName.UseMnemonic = false;
            // 
            // txtItemName
            // 
            this.txtItemName.BackColor = System.Drawing.Color.White;
            this.txtItemName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtItemName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtItemName.Location = new System.Drawing.Point(30, 153);
            this.txtItemName.MaxLength = 150;
            this.txtItemName.Name = "txtItemName";
            this.txtItemName.Size = new System.Drawing.Size(480, 25);
            this.txtItemName.TabIndex = 1;
            this.txtItemName.TextChanged += new System.EventHandler(this.txtItemName_TextChanged);
            // 
            // lblItemCode
            // 
            this.lblItemCode.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblItemCode.Location = new System.Drawing.Point(30, 190);
            this.lblItemCode.Name = "lblItemCode";
            this.lblItemCode.Size = new System.Drawing.Size(480, 24);
            this.lblItemCode.TabIndex = 2;
            this.lblItemCode.Text = "Item code";
            this.lblItemCode.UseMnemonic = false;
            // 
            // txtItemCode
            // 
            this.txtItemCode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.txtItemCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtItemCode.Enabled = false;
            this.txtItemCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtItemCode.Location = new System.Drawing.Point(30, 220);
            this.txtItemCode.MaxLength = 30;
            this.txtItemCode.Name = "txtItemCode";
            this.txtItemCode.ReadOnly = true;
            this.txtItemCode.Size = new System.Drawing.Size(480, 25);
            this.txtItemCode.TabIndex = 2;
            this.txtItemCode.TabStop = false;
            // 
            // lblCategory
            // 
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(35)))), ((int)(((byte)(56)))));
            this.lblCategory.Location = new System.Drawing.Point(30, 270);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(232, 24);
            this.lblCategory.TabIndex = 3;
            this.lblCategory.Text = "Category *";
            this.lblCategory.UseMnemonic = false;
            // 
            // cboCategory
            // 
            this.cboCategory.BackColor = System.Drawing.Color.White;
            this.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.cboCategory.Location = new System.Drawing.Point(30, 300);
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.Size = new System.Drawing.Size(232, 25);
            this.cboCategory.TabIndex = 4;
            // 
            // lblUnitOfMeasure
            // 
            this.lblUnitOfMeasure.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblUnitOfMeasure.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(35)))), ((int)(((byte)(56)))));
            this.lblUnitOfMeasure.Location = new System.Drawing.Point(278, 270);
            this.lblUnitOfMeasure.Name = "lblUnitOfMeasure";
            this.lblUnitOfMeasure.Size = new System.Drawing.Size(232, 24);
            this.lblUnitOfMeasure.TabIndex = 5;
            this.lblUnitOfMeasure.Text = "Unit of measure *";
            this.lblUnitOfMeasure.UseMnemonic = false;
            // 
            // cboUnitOfMeasure
            // 
            this.cboUnitOfMeasure.BackColor = System.Drawing.Color.White;
            this.cboUnitOfMeasure.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.cboUnitOfMeasure.Location = new System.Drawing.Point(278, 300);
            this.cboUnitOfMeasure.MaxLength = 20;
            this.cboUnitOfMeasure.Name = "cboUnitOfMeasure";
            this.cboUnitOfMeasure.Size = new System.Drawing.Size(232, 25);
            this.cboUnitOfMeasure.TabIndex = 6;
            // 
            // lblReorderPoint
            // 
            this.lblReorderPoint.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblReorderPoint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(35)))), ((int)(((byte)(56)))));
            this.lblReorderPoint.Location = new System.Drawing.Point(30, 359);
            this.lblReorderPoint.Name = "lblReorderPoint";
            this.lblReorderPoint.Size = new System.Drawing.Size(480, 24);
            this.lblReorderPoint.TabIndex = 7;
            this.lblReorderPoint.Text = "Reorder point";
            this.lblReorderPoint.UseMnemonic = false;
            // 
            // numReorderPoint
            // 
            this.numReorderPoint.BackColor = System.Drawing.Color.White;
            this.numReorderPoint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.numReorderPoint.Location = new System.Drawing.Point(30, 389);
            this.numReorderPoint.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.numReorderPoint.Name = "numReorderPoint";
            this.numReorderPoint.Size = new System.Drawing.Size(232, 25);
            this.numReorderPoint.TabIndex = 8;
            this.numReorderPoint.ValueChanged += new System.EventHandler(this.numReorderPoint_Changed);
            this.numReorderPoint.TextChanged += new System.EventHandler(this.numReorderPoint_Changed);
            // 
            // lblReorderHint
            // 
            this.lblReorderHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReorderHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(101)))), ((int)(((byte)(121)))));
            this.lblReorderHint.Location = new System.Drawing.Point(30, 427);
            this.lblReorderHint.Name = "lblReorderHint";
            this.lblReorderHint.Size = new System.Drawing.Size(480, 24);
            this.lblReorderHint.TabIndex = 8;
            this.lblReorderHint.Text = "Stock threshold used to identify low-stock items.";
            this.lblReorderHint.UseMnemonic = false;
            // 
            // lblStockNotice
            // 
            this.lblStockNotice.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStockNotice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(101)))), ((int)(((byte)(121)))));
            this.lblStockNotice.Location = new System.Drawing.Point(30, 480);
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
            this.lblRequiredFields.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(35)))), ((int)(((byte)(56)))));
            this.lblRequiredFields.Location = new System.Drawing.Point(30, 553);
            this.lblRequiredFields.Name = "lblRequiredFields";
            this.lblRequiredFields.Size = new System.Drawing.Size(200, 24);
            this.lblRequiredFields.TabIndex = 10;
            this.lblRequiredFields.Text = "* Required fields";
            this.lblRequiredFields.UseMnemonic = false;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(236)))), ((int)(((byte)(249)))));
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.btnCancel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.btnCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnCancel.Location = new System.Drawing.Point(254, 591);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(120, 42);
            this.btnCancel.TabIndex = 10;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnSaveItem
            // 
            this.btnSaveItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(212)))));
            this.btnSaveItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveItem.Enabled = false;
            this.btnSaveItem.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.btnSaveItem.FlatAppearance.BorderSize = 0;
            this.btnSaveItem.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(212)))));
            this.btnSaveItem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(212)))));
            this.btnSaveItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveItem.ForeColor = System.Drawing.Color.White;
            this.btnSaveItem.Location = new System.Drawing.Point(390, 591);
            this.btnSaveItem.Name = "btnSaveItem";
            this.btnSaveItem.Size = new System.Drawing.Size(120, 42);
            this.btnSaveItem.TabIndex = 11;
            this.btnSaveItem.Text = "Save Item";
            this.btnSaveItem.UseVisualStyleBackColor = false;
            this.btnSaveItem.Click += new System.EventHandler(this.btnSaveItem_Click);
            // 
            // AddItemForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(540, 660);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblItemName);
            this.Controls.Add(this.txtItemName);
            this.Controls.Add(this.lblItemCode);
            this.Controls.Add(this.txtItemCode);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.cboCategory);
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
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddItemForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Load += new System.EventHandler(this.AddItemForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numReorderPoint)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblItemName;
        private System.Windows.Forms.TextBox txtItemName;
        private System.Windows.Forms.Label lblItemCode;
        private System.Windows.Forms.TextBox txtItemCode;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.Label lblUnitOfMeasure;
        private System.Windows.Forms.ComboBox cboUnitOfMeasure;
        private System.Windows.Forms.Label lblReorderPoint;
        private System.Windows.Forms.NumericUpDown numReorderPoint;
        private System.Windows.Forms.Label lblReorderHint;
        private System.Windows.Forms.Label lblStockNotice;
        private System.Windows.Forms.Label lblRequiredFields;
        private PremierButton btnCancel;
        private PremierButton btnSaveItem;
    }
}
