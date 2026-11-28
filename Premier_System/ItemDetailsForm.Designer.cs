namespace Premier_System
{
    partial class ItemDetailsForm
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
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblPageDescription = new System.Windows.Forms.Label();
            this.pnlItemInformation = new System.Windows.Forms.Panel();
            this.lblItemName = new System.Windows.Forms.Label();
            this.lblItemCodeCaption = new System.Windows.Forms.Label();
            this.lblItemCodeValue = new System.Windows.Forms.Label();
            this.lblCategoryCaption = new System.Windows.Forms.Label();
            this.lblCategoryValue = new System.Windows.Forms.Label();
            this.lblUnitCaption = new System.Windows.Forms.Label();
            this.lblUnitValue = new System.Windows.Forms.Label();
            this.lblItemIdCaption = new System.Windows.Forms.Label();
            this.lblItemIdValue = new System.Windows.Forms.Label();
            this.lblStockTitle = new System.Windows.Forms.Label();
            this.pnlOnHand = new System.Windows.Forms.Panel();
            this.lblOnHandCaption = new System.Windows.Forms.Label();
            this.lblOnHandValue = new System.Windows.Forms.Label();
            this.pnlReserved = new System.Windows.Forms.Panel();
            this.lblReservedCaption = new System.Windows.Forms.Label();
            this.lblReservedValue = new System.Windows.Forms.Label();
            this.pnlAvailable = new System.Windows.Forms.Panel();
            this.lblAvailableCaption = new System.Windows.Forms.Label();
            this.lblAvailableValue = new System.Windows.Forms.Label();
            this.lblAvailabilityExplanation = new System.Windows.Forms.Label();
            this.pnlItemSettings = new System.Windows.Forms.Panel();
            this.lblReorderPointCaption = new System.Windows.Forms.Label();
            this.lblReorderPointValue = new System.Windows.Forms.Label();
            this.lblStatusCaption = new System.Windows.Forms.Label();
            this.lblStatusValue = new System.Windows.Forms.Label();
            this.lblStockStatusCaption = new System.Windows.Forms.Label();
            this.lblStockStatusValue = new System.Windows.Forms.Label();
            this.btnEditItem = new Premier_System.PremierButton();
            this.btnAdjustStock = new Premier_System.PremierButton();
            this.btnDeactivate = new Premier_System.PremierButton();
            this.lnkStockHistory = new System.Windows.Forms.LinkLabel();
            this.lblFrontendNotice = new System.Windows.Forms.Label();
            this.btnClose = new Premier_System.PremierButton();
            this.btnRequestReplenishment = new Premier_System.PremierButton();
            this.pnlItemInformation.SuspendLayout();
            this.pnlOnHand.SuspendLayout();
            this.pnlReserved.SuspendLayout();
            this.pnlAvailable.SuspendLayout();
            this.pnlItemSettings.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblPageTitle.Location = new System.Drawing.Point(28, 22);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(480, 38);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Item details";
            this.lblPageTitle.UseMnemonic = false;
            // 
            // lblPageDescription
            // 
            this.lblPageDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPageDescription.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblPageDescription.Location = new System.Drawing.Point(30, 66);
            this.lblPageDescription.Name = "lblPageDescription";
            this.lblPageDescription.Size = new System.Drawing.Size(570, 28);
            this.lblPageDescription.TabIndex = 1;
            this.lblPageDescription.Text = "View item information and stock quantities.";
            this.lblPageDescription.UseMnemonic = false;
            // 
            // pnlItemInformation
            // 
            this.pnlItemInformation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlItemInformation.BackColor = System.Drawing.Color.White;
            this.pnlItemInformation.Controls.Add(this.lblItemName);
            this.pnlItemInformation.Controls.Add(this.lblItemCodeCaption);
            this.pnlItemInformation.Controls.Add(this.lblItemCodeValue);
            this.pnlItemInformation.Controls.Add(this.lblCategoryCaption);
            this.pnlItemInformation.Controls.Add(this.lblCategoryValue);
            this.pnlItemInformation.Controls.Add(this.lblUnitCaption);
            this.pnlItemInformation.Controls.Add(this.lblUnitValue);
            this.pnlItemInformation.Controls.Add(this.lblItemIdCaption);
            this.pnlItemInformation.Controls.Add(this.lblItemIdValue);
            this.pnlItemInformation.Location = new System.Drawing.Point(28, 112);
            this.pnlItemInformation.Name = "pnlItemInformation";
            this.pnlItemInformation.Size = new System.Drawing.Size(604, 174);
            this.pnlItemInformation.TabIndex = 2;
            // 
            // lblItemName
            // 
            this.lblItemName.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblItemName.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblItemName.Location = new System.Drawing.Point(20, 17);
            this.lblItemName.Name = "lblItemName";
            this.lblItemName.Size = new System.Drawing.Size(550, 32);
            this.lblItemName.TabIndex = 0;
            this.lblItemName.Text = "Item name";
            this.lblItemName.UseMnemonic = false;
            // 
            // lblItemCodeCaption
            // 
            this.lblItemCodeCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblItemCodeCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblItemCodeCaption.Location = new System.Drawing.Point(20, 66);
            this.lblItemCodeCaption.Name = "lblItemCodeCaption";
            this.lblItemCodeCaption.Size = new System.Drawing.Size(160, 22);
            this.lblItemCodeCaption.TabIndex = 1;
            this.lblItemCodeCaption.Text = "Serial number / inventory code";
            this.lblItemCodeCaption.UseMnemonic = false;
            // 
            // lblItemCodeValue
            // 
            this.lblItemCodeValue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblItemCodeValue.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblItemCodeValue.Location = new System.Drawing.Point(20, 92);
            this.lblItemCodeValue.Name = "lblItemCodeValue";
            this.lblItemCodeValue.Size = new System.Drawing.Size(160, 28);
            this.lblItemCodeValue.TabIndex = 2;
            this.lblItemCodeValue.Text = "—";
            this.lblItemCodeValue.UseMnemonic = false;
            // 
            // lblCategoryCaption
            // 
            this.lblCategoryCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCategoryCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblCategoryCaption.Location = new System.Drawing.Point(220, 66);
            this.lblCategoryCaption.Name = "lblCategoryCaption";
            this.lblCategoryCaption.Size = new System.Drawing.Size(160, 22);
            this.lblCategoryCaption.TabIndex = 3;
            this.lblCategoryCaption.Text = "Category";
            this.lblCategoryCaption.UseMnemonic = false;
            // 
            // lblCategoryValue
            // 
            this.lblCategoryValue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCategoryValue.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblCategoryValue.Location = new System.Drawing.Point(220, 92);
            this.lblCategoryValue.Name = "lblCategoryValue";
            this.lblCategoryValue.Size = new System.Drawing.Size(160, 28);
            this.lblCategoryValue.TabIndex = 4;
            this.lblCategoryValue.Text = "—";
            this.lblCategoryValue.UseMnemonic = false;
            // 
            // lblUnitCaption
            // 
            this.lblUnitCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUnitCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblUnitCaption.Location = new System.Drawing.Point(420, 66);
            this.lblUnitCaption.Name = "lblUnitCaption";
            this.lblUnitCaption.Size = new System.Drawing.Size(160, 22);
            this.lblUnitCaption.TabIndex = 5;
            this.lblUnitCaption.Text = "Unit";
            this.lblUnitCaption.UseMnemonic = false;
            // 
            // lblUnitValue
            // 
            this.lblUnitValue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblUnitValue.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblUnitValue.Location = new System.Drawing.Point(420, 92);
            this.lblUnitValue.Name = "lblUnitValue";
            this.lblUnitValue.Size = new System.Drawing.Size(160, 28);
            this.lblUnitValue.TabIndex = 6;
            this.lblUnitValue.Text = "—";
            this.lblUnitValue.UseMnemonic = false;
            // 
            // lblItemIdCaption
            // 
            this.lblItemIdCaption.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblItemIdCaption.Location = new System.Drawing.Point(20, 138);
            this.lblItemIdCaption.Name = "lblItemIdCaption";
            this.lblItemIdCaption.Size = new System.Drawing.Size(80, 25);
            this.lblItemIdCaption.TabIndex = 7;
            this.lblItemIdCaption.Text = "Item ID:";
            // 
            // lblItemIdValue
            // 
            this.lblItemIdValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblItemIdValue.Location = new System.Drawing.Point(106, 138);
            this.lblItemIdValue.Name = "lblItemIdValue";
            this.lblItemIdValue.Size = new System.Drawing.Size(450, 25);
            this.lblItemIdValue.TabIndex = 8;
            this.lblItemIdValue.Text = "—";
            // 
            // lblStockTitle
            // 
            this.lblStockTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblStockTitle.ForeColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.lblStockTitle.Location = new System.Drawing.Point(30, 306);
            this.lblStockTitle.Name = "lblStockTitle";
            this.lblStockTitle.Size = new System.Drawing.Size(570, 28);
            this.lblStockTitle.TabIndex = 3;
            this.lblStockTitle.Text = "Stock overview";
            this.lblStockTitle.UseMnemonic = false;
            // 
            // pnlOnHand
            // 
            this.pnlOnHand.BackColor = System.Drawing.Color.White;
            this.pnlOnHand.Controls.Add(this.lblOnHandCaption);
            this.pnlOnHand.Controls.Add(this.lblOnHandValue);
            this.pnlOnHand.Location = new System.Drawing.Point(28, 345);
            this.pnlOnHand.Name = "pnlOnHand";
            this.pnlOnHand.Size = new System.Drawing.Size(192, 112);
            this.pnlOnHand.TabIndex = 4;
            // 
            // lblOnHandCaption
            // 
            this.lblOnHandCaption.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblOnHandCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblOnHandCaption.Location = new System.Drawing.Point(16, 14);
            this.lblOnHandCaption.Name = "lblOnHandCaption";
            this.lblOnHandCaption.Size = new System.Drawing.Size(160, 24);
            this.lblOnHandCaption.TabIndex = 0;
            this.lblOnHandCaption.Text = "On hand";
            this.lblOnHandCaption.UseMnemonic = false;
            // 
            // lblOnHandValue
            // 
            this.lblOnHandValue.Font = new System.Drawing.Font("Segoe UI", 25F, System.Drawing.FontStyle.Bold);
            this.lblOnHandValue.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblOnHandValue.Location = new System.Drawing.Point(16, 46);
            this.lblOnHandValue.Name = "lblOnHandValue";
            this.lblOnHandValue.Size = new System.Drawing.Size(160, 45);
            this.lblOnHandValue.TabIndex = 1;
            this.lblOnHandValue.Text = "—";
            this.lblOnHandValue.UseMnemonic = false;
            // 
            // pnlReserved
            // 
            this.pnlReserved.BackColor = System.Drawing.Color.White;
            this.pnlReserved.Controls.Add(this.lblReservedCaption);
            this.pnlReserved.Controls.Add(this.lblReservedValue);
            this.pnlReserved.Location = new System.Drawing.Point(234, 345);
            this.pnlReserved.Name = "pnlReserved";
            this.pnlReserved.Size = new System.Drawing.Size(192, 112);
            this.pnlReserved.TabIndex = 5;
            // 
            // lblReservedCaption
            // 
            this.lblReservedCaption.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblReservedCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblReservedCaption.Location = new System.Drawing.Point(16, 14);
            this.lblReservedCaption.Name = "lblReservedCaption";
            this.lblReservedCaption.Size = new System.Drawing.Size(160, 24);
            this.lblReservedCaption.TabIndex = 0;
            this.lblReservedCaption.Text = "Reserved";
            this.lblReservedCaption.UseMnemonic = false;
            // 
            // lblReservedValue
            // 
            this.lblReservedValue.Font = new System.Drawing.Font("Segoe UI", 25F, System.Drawing.FontStyle.Bold);
            this.lblReservedValue.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblReservedValue.Location = new System.Drawing.Point(16, 46);
            this.lblReservedValue.Name = "lblReservedValue";
            this.lblReservedValue.Size = new System.Drawing.Size(160, 45);
            this.lblReservedValue.TabIndex = 1;
            this.lblReservedValue.Text = "—";
            this.lblReservedValue.UseMnemonic = false;
            // 
            // pnlAvailable
            // 
            this.pnlAvailable.BackColor = System.Drawing.Color.White;
            this.pnlAvailable.Controls.Add(this.lblAvailableCaption);
            this.pnlAvailable.Controls.Add(this.lblAvailableValue);
            this.pnlAvailable.Location = new System.Drawing.Point(440, 345);
            this.pnlAvailable.Name = "pnlAvailable";
            this.pnlAvailable.Size = new System.Drawing.Size(192, 112);
            this.pnlAvailable.TabIndex = 6;
            // 
            // lblAvailableCaption
            // 
            this.lblAvailableCaption.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAvailableCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblAvailableCaption.Location = new System.Drawing.Point(16, 14);
            this.lblAvailableCaption.Name = "lblAvailableCaption";
            this.lblAvailableCaption.Size = new System.Drawing.Size(160, 24);
            this.lblAvailableCaption.TabIndex = 0;
            this.lblAvailableCaption.Text = "Available";
            this.lblAvailableCaption.UseMnemonic = false;
            // 
            // lblAvailableValue
            // 
            this.lblAvailableValue.Font = new System.Drawing.Font("Segoe UI", 25F, System.Drawing.FontStyle.Bold);
            this.lblAvailableValue.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblAvailableValue.Location = new System.Drawing.Point(16, 46);
            this.lblAvailableValue.Name = "lblAvailableValue";
            this.lblAvailableValue.Size = new System.Drawing.Size(160, 45);
            this.lblAvailableValue.TabIndex = 1;
            this.lblAvailableValue.Text = "—";
            this.lblAvailableValue.UseMnemonic = false;
            // 
            // lblAvailabilityExplanation
            // 
            this.lblAvailabilityExplanation.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAvailabilityExplanation.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblAvailabilityExplanation.Location = new System.Drawing.Point(30, 469);
            this.lblAvailabilityExplanation.Name = "lblAvailabilityExplanation";
            this.lblAvailabilityExplanation.Size = new System.Drawing.Size(600, 25);
            this.lblAvailabilityExplanation.TabIndex = 7;
            this.lblAvailabilityExplanation.Text = "Available = on hand − reserved";
            this.lblAvailabilityExplanation.UseMnemonic = false;
            // 
            // pnlItemSettings
            // 
            this.pnlItemSettings.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlItemSettings.BackColor = System.Drawing.Color.White;
            this.pnlItemSettings.Controls.Add(this.lblReorderPointCaption);
            this.pnlItemSettings.Controls.Add(this.lblReorderPointValue);
            this.pnlItemSettings.Controls.Add(this.lblStatusCaption);
            this.pnlItemSettings.Controls.Add(this.lblStatusValue);
            this.pnlItemSettings.Controls.Add(this.lblStockStatusCaption);
            this.pnlItemSettings.Controls.Add(this.lblStockStatusValue);
            this.pnlItemSettings.Location = new System.Drawing.Point(28, 510);
            this.pnlItemSettings.Name = "pnlItemSettings";
            this.pnlItemSettings.Size = new System.Drawing.Size(604, 114);
            this.pnlItemSettings.TabIndex = 8;
            // 
            // lblReorderPointCaption
            // 
            this.lblReorderPointCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReorderPointCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblReorderPointCaption.Location = new System.Drawing.Point(20, 14);
            this.lblReorderPointCaption.Name = "lblReorderPointCaption";
            this.lblReorderPointCaption.Size = new System.Drawing.Size(250, 22);
            this.lblReorderPointCaption.TabIndex = 0;
            this.lblReorderPointCaption.Text = "Reorder point";
            this.lblReorderPointCaption.UseMnemonic = false;
            // 
            // lblReorderPointValue
            // 
            this.lblReorderPointValue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblReorderPointValue.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblReorderPointValue.Location = new System.Drawing.Point(20, 42);
            this.lblReorderPointValue.Name = "lblReorderPointValue";
            this.lblReorderPointValue.Size = new System.Drawing.Size(250, 26);
            this.lblReorderPointValue.TabIndex = 1;
            this.lblReorderPointValue.Text = "—";
            this.lblReorderPointValue.UseMnemonic = false;
            // 
            // lblStatusCaption
            // 
            this.lblStatusCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatusCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblStatusCaption.Location = new System.Drawing.Point(320, 14);
            this.lblStatusCaption.Name = "lblStatusCaption";
            this.lblStatusCaption.Size = new System.Drawing.Size(250, 22);
            this.lblStatusCaption.TabIndex = 2;
            this.lblStatusCaption.Text = "Item status";
            this.lblStatusCaption.UseMnemonic = false;
            // 
            // lblStatusValue
            // 
            this.lblStatusValue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblStatusValue.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblStatusValue.Location = new System.Drawing.Point(320, 42);
            this.lblStatusValue.Name = "lblStatusValue";
            this.lblStatusValue.Size = new System.Drawing.Size(250, 26);
            this.lblStatusValue.TabIndex = 3;
            this.lblStatusValue.Text = "—";
            this.lblStatusValue.UseMnemonic = false;
            // 
            // lblStockStatusCaption
            // 
            this.lblStockStatusCaption.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStockStatusCaption.Location = new System.Drawing.Point(20, 78);
            this.lblStockStatusCaption.Name = "lblStockStatusCaption";
            this.lblStockStatusCaption.Size = new System.Drawing.Size(120, 25);
            this.lblStockStatusCaption.TabIndex = 4;
            this.lblStockStatusCaption.Text = "Stock status:";
            // 
            // lblStockStatusValue
            // 
            this.lblStockStatusValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStockStatusValue.Location = new System.Drawing.Point(150, 78);
            this.lblStockStatusValue.Name = "lblStockStatusValue";
            this.lblStockStatusValue.Size = new System.Drawing.Size(420, 25);
            this.lblStockStatusValue.TabIndex = 5;
            this.lblStockStatusValue.Text = "—";
            // 
            // btnEditItem
            // 
            this.btnEditItem.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnEditItem.Enabled = false;
            this.btnEditItem.FlatAppearance.BorderSize = 0;
            this.btnEditItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditItem.ForeColor = System.Drawing.Color.White;
            this.btnEditItem.Location = new System.Drawing.Point(28, 648);
            this.btnEditItem.Name = "btnEditItem";
            this.btnEditItem.Size = new System.Drawing.Size(160, 42);
            this.btnEditItem.TabIndex = 9;
            this.btnEditItem.Text = "Edit Item";
            this.btnEditItem.UseVisualStyleBackColor = false;
            // 
            // btnAdjustStock
            // 
            this.btnAdjustStock.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnAdjustStock.Enabled = false;
            this.btnAdjustStock.FlatAppearance.BorderSize = 0;
            this.btnAdjustStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdjustStock.ForeColor = System.Drawing.Color.White;
            this.btnAdjustStock.Location = new System.Drawing.Point(204, 648);
            this.btnAdjustStock.Name = "btnAdjustStock";
            this.btnAdjustStock.Size = new System.Drawing.Size(192, 42);
            this.btnAdjustStock.TabIndex = 10;
            this.btnAdjustStock.Text = "Adjust Stock";
            this.btnAdjustStock.UseVisualStyleBackColor = false;
            // 
            // btnDeactivate
            // 
            this.btnDeactivate.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
            this.btnDeactivate.Enabled = false;
            this.btnDeactivate.FlatAppearance.BorderSize = 0;
            this.btnDeactivate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeactivate.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnDeactivate.Location = new System.Drawing.Point(412, 648);
            this.btnDeactivate.Name = "btnDeactivate";
            this.btnDeactivate.Size = new System.Drawing.Size(220, 42);
            this.btnDeactivate.TabIndex = 11;
            this.btnDeactivate.Text = "Deactivate";
            this.btnDeactivate.UseVisualStyleBackColor = false;
            // 
            // lnkStockHistory
            // 
            this.lnkStockHistory.Enabled = false;
            this.lnkStockHistory.LinkColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.lnkStockHistory.Location = new System.Drawing.Point(28, 754);
            this.lnkStockHistory.Name = "lnkStockHistory";
            this.lnkStockHistory.Size = new System.Drawing.Size(280, 28);
            this.lnkStockHistory.TabIndex = 12;
            this.lnkStockHistory.TabStop = true;
            this.lnkStockHistory.Text = "View stock history →";
            // 
            // lblFrontendNotice
            // 
            this.lblFrontendNotice.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFrontendNotice.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblFrontendNotice.Location = new System.Drawing.Point(30, 794);
            this.lblFrontendNotice.Name = "lblFrontendNotice";
            this.lblFrontendNotice.Size = new System.Drawing.Size(600, 36);
            this.lblFrontendNotice.TabIndex = 13;
            this.lblFrontendNotice.Text = "No item loaded. Item actions will be connected in the next step.";
            this.lblFrontendNotice.UseMnemonic = false;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Location = new System.Drawing.Point(512, 850);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(120, 38);
            this.btnClose.TabIndex = 14;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnRequestReplenishment
            // 
            this.btnRequestReplenishment.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnRequestReplenishment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRequestReplenishment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRequestReplenishment.ForeColor = System.Drawing.Color.White;
            this.btnRequestReplenishment.Location = new System.Drawing.Point(28, 702);
            this.btnRequestReplenishment.Name = "btnRequestReplenishment";
            this.btnRequestReplenishment.Size = new System.Drawing.Size(604, 40);
            this.btnRequestReplenishment.TabIndex = 15;
            this.btnRequestReplenishment.Text = "Request Replenishment";
            this.btnRequestReplenishment.UseVisualStyleBackColor = false;
            this.btnRequestReplenishment.Click += new System.EventHandler(this.btnRequestReplenishment_Click);
            // 
            // ItemDetailsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(660, 910);
            this.Controls.Add(this.lblPageTitle);
            this.Controls.Add(this.lblPageDescription);
            this.Controls.Add(this.pnlItemInformation);
            this.Controls.Add(this.lblStockTitle);
            this.Controls.Add(this.pnlOnHand);
            this.Controls.Add(this.pnlReserved);
            this.Controls.Add(this.pnlAvailable);
            this.Controls.Add(this.lblAvailabilityExplanation);
            this.Controls.Add(this.pnlItemSettings);
            this.Controls.Add(this.btnEditItem);
            this.Controls.Add(this.btnAdjustStock);
            this.Controls.Add(this.btnDeactivate);
            this.Controls.Add(this.lnkStockHistory);
            this.Controls.Add(this.lblFrontendNotice);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnRequestReplenishment);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ItemDetailsForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Item Details";
            this.pnlItemInformation.ResumeLayout(false);
            this.pnlOnHand.ResumeLayout(false);
            this.pnlReserved.ResumeLayout(false);
            this.pnlAvailable.ResumeLayout(false);
            this.pnlItemSettings.ResumeLayout(false);
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
this.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.btnEditItem.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnEditItem.ForeColor = System.Drawing.Color.White;
this.btnEditItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnEditItem.UseVisualStyleBackColor = false;
this.btnEditItem.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnEditItem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnEditItem.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnAdjustStock.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnAdjustStock.ForeColor = System.Drawing.Color.White;
this.btnAdjustStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnAdjustStock.UseVisualStyleBackColor = false;
this.btnAdjustStock.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnAdjustStock.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnAdjustStock.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnDeactivate.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.btnDeactivate.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.btnDeactivate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnDeactivate.UseVisualStyleBackColor = false;
this.btnDeactivate.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnDeactivate.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnDeactivate.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnClose.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.btnClose.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnClose.UseVisualStyleBackColor = false;
this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnRequestReplenishment.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnRequestReplenishment.ForeColor = System.Drawing.Color.White;
this.btnRequestReplenishment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnRequestReplenishment.UseVisualStyleBackColor = false;
this.btnRequestReplenishment.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnRequestReplenishment.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnRequestReplenishment.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
                        this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblPageDescription.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.pnlItemInformation.BackColor = System.Drawing.Color.White;
            this.lblItemName.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblItemCodeCaption.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblItemCodeValue.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblCategoryCaption.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblCategoryValue.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblUnitCaption.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblUnitValue.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblItemIdCaption.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblItemIdValue.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblStockTitle.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblStockTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.pnlOnHand.BackColor = System.Drawing.Color.White;
            this.lblOnHandCaption.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblOnHandValue.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.pnlReserved.BackColor = System.Drawing.Color.White;
            this.lblReservedCaption.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblReservedValue.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.pnlAvailable.BackColor = System.Drawing.Color.White;
            this.lblAvailableCaption.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblAvailableValue.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblAvailabilityExplanation.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.pnlItemSettings.BackColor = System.Drawing.Color.White;
            this.lblReorderPointCaption.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblReorderPointValue.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblStatusCaption.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblStatusValue.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblStockStatusCaption.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblStockStatusValue.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblFrontendNotice.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblFrontendNotice.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFrontendNotice.ForeColor = System.Drawing.Color.FromArgb(88, 101, 121);
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);

            this.btnEditItem.Click += new System.EventHandler(this.EditItem_Click);
this.btnAdjustStock.Click += new System.EventHandler(this.AdjustStock_Click);
this.btnDeactivate.Click += new System.EventHandler(this.DeactivateItem_Click);
this.lnkStockHistory.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.StockHistory_LinkClicked);
this.ResumeLayout(false);

        }
        #endregion
        private System.Windows.Forms.Label lblItemIdCaption;
        private System.Windows.Forms.Label lblItemIdValue;
        private System.Windows.Forms.Label lblStockStatusCaption;
        private System.Windows.Forms.Label lblStockStatusValue;
        private System.Windows.Forms.Button btnRequestReplenishment;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageDescription;
        private System.Windows.Forms.Panel pnlItemInformation;
        private System.Windows.Forms.Label lblItemName;
        private System.Windows.Forms.Label lblItemCodeCaption;
        private System.Windows.Forms.Label lblItemCodeValue;
        private System.Windows.Forms.Label lblCategoryCaption;
        private System.Windows.Forms.Label lblCategoryValue;
        private System.Windows.Forms.Label lblUnitCaption;
        private System.Windows.Forms.Label lblUnitValue;
        private System.Windows.Forms.Label lblStockTitle;
        private System.Windows.Forms.Panel pnlOnHand;
        private System.Windows.Forms.Label lblOnHandCaption;
        private System.Windows.Forms.Label lblOnHandValue;
        private System.Windows.Forms.Panel pnlReserved;
        private System.Windows.Forms.Label lblReservedCaption;
        private System.Windows.Forms.Label lblReservedValue;
        private System.Windows.Forms.Panel pnlAvailable;
        private System.Windows.Forms.Label lblAvailableCaption;
        private System.Windows.Forms.Label lblAvailableValue;
        private System.Windows.Forms.Label lblAvailabilityExplanation;
        private System.Windows.Forms.Panel pnlItemSettings;
        private System.Windows.Forms.Label lblReorderPointCaption;
        private System.Windows.Forms.Label lblReorderPointValue;
        private System.Windows.Forms.Label lblStatusCaption;
        private System.Windows.Forms.Label lblStatusValue;
        private System.Windows.Forms.Button btnEditItem;
        private System.Windows.Forms.Button btnAdjustStock;
        private System.Windows.Forms.Button btnDeactivate;
        private System.Windows.Forms.LinkLabel lnkStockHistory;
        private System.Windows.Forms.Label lblFrontendNotice;
        private System.Windows.Forms.Button btnClose;
    }
}
