namespace Premier_System
{
    partial class InventoryControl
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnStockAll = new Premier_System.PremierButton();
            this.btnStockIn = new Premier_System.PremierButton();
            this.btnStockLow = new Premier_System.PremierButton();
            this.btnStockOut = new Premier_System.PremierButton();
            this.pnlActivity1 = new System.Windows.Forms.Panel();
            this.lblActivity1Title = new System.Windows.Forms.Label();
            this.lblActivity1Item = new System.Windows.Forms.Label();
            this.lblActivity1Date = new System.Windows.Forms.Label();
            this.picActivity1 = new System.Windows.Forms.PictureBox();
            this.pnlActivity2 = new System.Windows.Forms.Panel();
            this.lblActivity2Title = new System.Windows.Forms.Label();
            this.lblActivity2Item = new System.Windows.Forms.Label();
            this.lblActivity2Date = new System.Windows.Forms.Label();
            this.picActivity2 = new System.Windows.Forms.PictureBox();
            this.pnlActivity3 = new System.Windows.Forms.Panel();
            this.lblActivity3Title = new System.Windows.Forms.Label();
            this.lblActivity3Item = new System.Windows.Forms.Label();
            this.lblActivity3Date = new System.Windows.Forms.Label();
            this.picActivity3 = new System.Windows.Forms.PictureBox();
            this.pnlInventoryCanvas = new System.Windows.Forms.Panel();
            this.lblInventoryTitle = new System.Windows.Forms.Label();
            this.lblInventorySubtitle = new System.Windows.Forms.Label();
            this.lblActiveItemCount = new System.Windows.Forms.Label();
            this.pnlStockAlerts = new System.Windows.Forms.Panel();
            this.lblStockAlertsTitle = new System.Windows.Forms.Label();
            this.lblStockAlertsEmpty = new System.Windows.Forms.Label();
            this.lblStockAlertsHint = new System.Windows.Forms.Label();
            this.btnStockAlertsViewAll = new Premier_System.PremierButton();
            this.pnlStockAlert1 = new System.Windows.Forms.Panel();
            this.lblStockAlert1Accent = new System.Windows.Forms.Label();
            this.lblStockAlert1Name = new System.Windows.Forms.Label();
            this.lblStockAlert1Quantity = new System.Windows.Forms.Label();
            this.lblStockAlert1Badge = new System.Windows.Forms.Label();
            this.pnlStockAlert2 = new System.Windows.Forms.Panel();
            this.lblStockAlert2Accent = new System.Windows.Forms.Label();
            this.lblStockAlert2Name = new System.Windows.Forms.Label();
            this.lblStockAlert2Quantity = new System.Windows.Forms.Label();
            this.lblStockAlert2Badge = new System.Windows.Forms.Label();
            this.pnlStockAlert3 = new System.Windows.Forms.Panel();
            this.lblStockAlert3Accent = new System.Windows.Forms.Label();
            this.lblStockAlert3Name = new System.Windows.Forms.Label();
            this.lblStockAlert3Quantity = new System.Windows.Forms.Label();
            this.lblStockAlert3Badge = new System.Windows.Forms.Label();
            this.pnlRecentActivity = new System.Windows.Forms.Panel();
            this.lblRecentActivityTitle = new System.Windows.Forms.Label();
            this.lblRecentActivityEmpty = new System.Windows.Forms.Label();
            this.lblRecentActivityHint = new System.Windows.Forms.Label();
            this.btnRecentActivityViewAll = new Premier_System.PremierButton();
            this.pnlItemsStock = new System.Windows.Forms.Panel();
            this.lblItemsStockTitle = new System.Windows.Forms.Label();
            this.btnAddItem = new Premier_System.PremierButton();
            this.btnManageCategories = new Premier_System.PremierButton();
            this.lblSearchItems = new System.Windows.Forms.Label();
            this.txtSearchItems = new System.Windows.Forms.TextBox();
            this.cboStockFilter = new System.Windows.Forms.ComboBox();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.colItemId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOnHand = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReserved = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAvailable = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReorderPoint = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStockStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblItemsEmpty = new System.Windows.Forms.Label();
            this.lblStockExplanation = new System.Windows.Forms.Label();
            this.lblItemCount = new System.Windows.Forms.Label();
            this.btnPreviousPage = new Premier_System.PremierButton();
            this.btnNextPage = new Premier_System.PremierButton();
            this.pnlInventoryActions = new System.Windows.Forms.Panel();
            this.btnReceiveItems = new Premier_System.PremierButton();
            this.btnInventoryRecords = new Premier_System.PremierButton();
            this.pnlNeedsAttention = new System.Windows.Forms.Panel();
            this.lblNeedsAttentionTitle = new System.Windows.Forms.Label();
            this.lblNeedsAttentionEmpty = new System.Windows.Forms.Label();
            this.lblNeedsAttentionHint = new System.Windows.Forms.Label();
            this.flpInventoryRequests = new System.Windows.Forms.FlowLayoutPanel();
            this.btnInventoryRequestsViewAll = new Premier_System.PremierButton();
            this.pnlInventoryCanvas.SuspendLayout();
            this.pnlStockAlerts.SuspendLayout();
            this.pnlStockAlert1.SuspendLayout();
            this.pnlStockAlert2.SuspendLayout();
            this.pnlStockAlert3.SuspendLayout();
            this.pnlRecentActivity.SuspendLayout();
            this.pnlItemsStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            this.pnlInventoryActions.SuspendLayout();
            this.pnlNeedsAttention.SuspendLayout();
            this.lblActivity1Summary = new System.Windows.Forms.Label();
            this.lblActivity2Summary = new System.Windows.Forms.Label();
            this.lblActivity3Summary = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // pnlInventoryCanvas
            // 
            this.pnlInventoryCanvas.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlInventoryCanvas.Controls.Add(this.lblInventoryTitle);
            this.pnlInventoryCanvas.Controls.Add(this.lblInventorySubtitle);
            this.pnlInventoryCanvas.Controls.Add(this.lblActiveItemCount);
            this.pnlInventoryCanvas.Controls.Add(this.pnlStockAlerts);
            this.pnlInventoryCanvas.Controls.Add(this.pnlRecentActivity);
            this.pnlInventoryCanvas.Controls.Add(this.pnlItemsStock);
            this.pnlInventoryCanvas.Controls.Add(this.pnlInventoryActions);
            this.pnlInventoryCanvas.Controls.Add(this.pnlNeedsAttention);
            this.pnlInventoryCanvas.Location = new System.Drawing.Point(24, 22);
            this.pnlInventoryCanvas.Name = "pnlInventoryCanvas";
            this.pnlInventoryCanvas.Size = new System.Drawing.Size(1352, 818);
            this.pnlInventoryCanvas.TabIndex = 0;
            // 
            // lblInventoryTitle
            // 
            this.lblInventoryTitle.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold);
            this.lblInventoryTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblInventoryTitle.Location = new System.Drawing.Point(0, 0);
            this.lblInventoryTitle.Name = "lblInventoryTitle";
            this.lblInventoryTitle.Size = new System.Drawing.Size(500, 38);
            this.lblInventoryTitle.TabIndex = 0;
            this.lblInventoryTitle.Text = "Inventory";
            this.lblInventoryTitle.UseMnemonic = false;
            // 
            // lblInventorySubtitle
            // 
            this.lblInventorySubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblInventorySubtitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblInventorySubtitle.Location = new System.Drawing.Point(0, 45);
            this.lblInventorySubtitle.Name = "lblInventorySubtitle";
            this.lblInventorySubtitle.Size = new System.Drawing.Size(600, 28);
            this.lblInventorySubtitle.TabIndex = 1;
            this.lblInventorySubtitle.Text = "Manage stock, deliveries, and releases.";
            this.lblInventorySubtitle.UseMnemonic = false;
            // 
            // lblActiveItemCount
            // 
            this.lblActiveItemCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblActiveItemCount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblActiveItemCount.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblActiveItemCount.Location = new System.Drawing.Point(1182, 10);
            this.lblActiveItemCount.Name = "lblActiveItemCount";
            this.lblActiveItemCount.Size = new System.Drawing.Size(170, 28);
            this.lblActiveItemCount.TabIndex = 2;
            this.lblActiveItemCount.Text = "Active items: —";
            this.lblActiveItemCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblActiveItemCount.UseMnemonic = false;
            // 
            // pnlStockAlerts
            // 
            this.pnlStockAlerts.BackColor = System.Drawing.Color.White;
            this.pnlStockAlerts.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlStockAlerts.Controls.Add(this.lblStockAlertsTitle);
            this.pnlStockAlerts.Controls.Add(this.lblStockAlertsEmpty);
            this.pnlStockAlerts.Controls.Add(this.lblStockAlertsHint);
            this.pnlStockAlerts.Controls.Add(this.btnStockAlertsViewAll);
            this.pnlStockAlerts.Controls.Add(this.pnlStockAlert1);
            this.pnlStockAlerts.Controls.Add(this.pnlStockAlert2);
            this.pnlStockAlerts.Controls.Add(this.pnlStockAlert3);
            this.pnlStockAlerts.Location = new System.Drawing.Point(0, 92);
            this.pnlStockAlerts.Name = "pnlStockAlerts";
            this.pnlStockAlerts.Size = new System.Drawing.Size(668, 190);
            this.pnlStockAlerts.TabIndex = 3;
            // 
            // lblStockAlertsTitle
            // 
            this.lblStockAlertsTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblStockAlertsTitle.ForeColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.lblStockAlertsTitle.Location = new System.Drawing.Point(20, 18);
            this.lblStockAlertsTitle.Name = "lblStockAlertsTitle";
            this.lblStockAlertsTitle.Size = new System.Drawing.Size(230, 30);
            this.lblStockAlertsTitle.TabIndex = 0;
            this.lblStockAlertsTitle.Text = "Stock alerts";
            this.lblStockAlertsTitle.UseMnemonic = false;
            // 
            // lblStockAlertsEmpty
            // 
            this.lblStockAlertsEmpty.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStockAlertsEmpty.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblStockAlertsEmpty.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblStockAlertsEmpty.Location = new System.Drawing.Point(20, 70);
            this.lblStockAlertsEmpty.Name = "lblStockAlertsEmpty";
            this.lblStockAlertsEmpty.Size = new System.Drawing.Size(626, 68);
            this.lblStockAlertsEmpty.TabIndex = 1;
            this.lblStockAlertsEmpty.Text = "No stock alerts to display";
            this.lblStockAlertsEmpty.UseMnemonic = false;
            this.lblStockAlertsEmpty.Visible = false;
            // 
            // lblStockAlertsHint
            // 
            this.lblStockAlertsHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStockAlertsHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStockAlertsHint.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblStockAlertsHint.Location = new System.Drawing.Point(20, 160);
            this.lblStockAlertsHint.Name = "lblStockAlertsHint";
            this.lblStockAlertsHint.Size = new System.Drawing.Size(626, 24);
            this.lblStockAlertsHint.TabIndex = 2;
            this.lblStockAlertsHint.Text = "Low-stock and out-of-stock items will appear here.";
            this.lblStockAlertsHint.UseMnemonic = false;
            // 
            // btnStockAlertsViewAll
            // 
            this.btnStockAlertsViewAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnStockAlertsViewAll.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
            this.btnStockAlertsViewAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStockAlertsViewAll.FlatAppearance.BorderSize = 0;
            this.btnStockAlertsViewAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStockAlertsViewAll.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnStockAlertsViewAll.Location = new System.Drawing.Point(566, 15);
            this.btnStockAlertsViewAll.Name = "btnStockAlertsViewAll";
            this.btnStockAlertsViewAll.Size = new System.Drawing.Size(82, 38);
            this.btnStockAlertsViewAll.TabIndex = 3;
            this.btnStockAlertsViewAll.Text = "View all";
            this.btnStockAlertsViewAll.UseVisualStyleBackColor = false;
            this.btnStockAlertsViewAll.Click += new System.EventHandler(this.btnStockAlertsViewAll_Click);
            this.btnStockAlertsViewAll.Resize += new System.EventHandler(this.ActionButton_Resize);
            // 
            // pnlStockAlert1
            // 
            this.pnlStockAlert1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlStockAlert1.BackColor = System.Drawing.Color.FromArgb(239, 246, 252);
            this.pnlStockAlert1.Controls.Add(this.lblStockAlert1Accent);
            this.pnlStockAlert1.Controls.Add(this.lblStockAlert1Name);
            this.pnlStockAlert1.Controls.Add(this.lblStockAlert1Quantity);
            this.pnlStockAlert1.Controls.Add(this.lblStockAlert1Badge);
            this.pnlStockAlert1.Location = new System.Drawing.Point(20, 54);
            this.pnlStockAlert1.Name = "pnlStockAlert1";
            this.pnlStockAlert1.Size = new System.Drawing.Size(626, 30);
            this.pnlStockAlert1.TabIndex = 4;
            // 
            // lblStockAlert1Accent
            // 
            this.lblStockAlert1Accent.AutoEllipsis = true;
            this.lblStockAlert1Accent.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStockAlert1Accent.Location = new System.Drawing.Point(0, 0);
            this.lblStockAlert1Accent.Name = "lblStockAlert1Accent";
            this.lblStockAlert1Accent.Size = new System.Drawing.Size(4, 30);
            this.lblStockAlert1Accent.TabIndex = 0;
            this.lblStockAlert1Accent.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStockAlert1Accent.UseMnemonic = false;
            // 
            // lblStockAlert1Name
            // 
            this.lblStockAlert1Name.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStockAlert1Name.AutoEllipsis = true;
            this.lblStockAlert1Name.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStockAlert1Name.Location = new System.Drawing.Point(14, 0);
            this.lblStockAlert1Name.Name = "lblStockAlert1Name";
            this.lblStockAlert1Name.Size = new System.Drawing.Size(340, 30);
            this.lblStockAlert1Name.TabIndex = 1;
            this.lblStockAlert1Name.Text = "Item name";
            this.lblStockAlert1Name.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStockAlert1Name.UseMnemonic = false;
            // 
            // lblStockAlert1Quantity
            // 
            this.lblStockAlert1Quantity.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStockAlert1Quantity.AutoEllipsis = true;
            this.lblStockAlert1Quantity.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStockAlert1Quantity.Location = new System.Drawing.Point(360, 0);
            this.lblStockAlert1Quantity.Name = "lblStockAlert1Quantity";
            this.lblStockAlert1Quantity.Size = new System.Drawing.Size(136, 30);
            this.lblStockAlert1Quantity.TabIndex = 2;
            this.lblStockAlert1Quantity.Text = "— available";
            this.lblStockAlert1Quantity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStockAlert1Quantity.UseMnemonic = false;
            // 
            // lblStockAlert1Badge
            // 
            this.lblStockAlert1Badge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStockAlert1Badge.AutoEllipsis = true;
            this.lblStockAlert1Badge.BackColor = System.Drawing.Color.FromArgb(239, 246, 252);
            this.lblStockAlert1Badge.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStockAlert1Badge.Location = new System.Drawing.Point(502, 0);
            this.lblStockAlert1Badge.Name = "lblStockAlert1Badge";
            this.lblStockAlert1Badge.Size = new System.Drawing.Size(118, 30);
            this.lblStockAlert1Badge.TabIndex = 3;
            this.lblStockAlert1Badge.Text = "Stock status";
            this.lblStockAlert1Badge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblStockAlert1Badge.UseMnemonic = false;
            // 
            // pnlStockAlert2
            // 
            this.pnlStockAlert2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlStockAlert2.BackColor = System.Drawing.Color.FromArgb(239, 246, 252);
            this.pnlStockAlert2.Controls.Add(this.lblStockAlert2Accent);
            this.pnlStockAlert2.Controls.Add(this.lblStockAlert2Name);
            this.pnlStockAlert2.Controls.Add(this.lblStockAlert2Quantity);
            this.pnlStockAlert2.Controls.Add(this.lblStockAlert2Badge);
            this.pnlStockAlert2.Location = new System.Drawing.Point(20, 88);
            this.pnlStockAlert2.Name = "pnlStockAlert2";
            this.pnlStockAlert2.Size = new System.Drawing.Size(626, 30);
            this.pnlStockAlert2.TabIndex = 5;
            // 
            // lblStockAlert2Accent
            // 
            this.lblStockAlert2Accent.AutoEllipsis = true;
            this.lblStockAlert2Accent.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStockAlert2Accent.Location = new System.Drawing.Point(0, 0);
            this.lblStockAlert2Accent.Name = "lblStockAlert2Accent";
            this.lblStockAlert2Accent.Size = new System.Drawing.Size(4, 30);
            this.lblStockAlert2Accent.TabIndex = 0;
            this.lblStockAlert2Accent.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStockAlert2Accent.UseMnemonic = false;
            // 
            // lblStockAlert2Name
            // 
            this.lblStockAlert2Name.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStockAlert2Name.AutoEllipsis = true;
            this.lblStockAlert2Name.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStockAlert2Name.Location = new System.Drawing.Point(14, 0);
            this.lblStockAlert2Name.Name = "lblStockAlert2Name";
            this.lblStockAlert2Name.Size = new System.Drawing.Size(340, 30);
            this.lblStockAlert2Name.TabIndex = 1;
            this.lblStockAlert2Name.Text = "Item name";
            this.lblStockAlert2Name.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStockAlert2Name.UseMnemonic = false;
            // 
            // lblStockAlert2Quantity
            // 
            this.lblStockAlert2Quantity.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStockAlert2Quantity.AutoEllipsis = true;
            this.lblStockAlert2Quantity.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStockAlert2Quantity.Location = new System.Drawing.Point(360, 0);
            this.lblStockAlert2Quantity.Name = "lblStockAlert2Quantity";
            this.lblStockAlert2Quantity.Size = new System.Drawing.Size(136, 30);
            this.lblStockAlert2Quantity.TabIndex = 2;
            this.lblStockAlert2Quantity.Text = "— available";
            this.lblStockAlert2Quantity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStockAlert2Quantity.UseMnemonic = false;
            // 
            // lblStockAlert2Badge
            // 
            this.lblStockAlert2Badge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStockAlert2Badge.AutoEllipsis = true;
            this.lblStockAlert2Badge.BackColor = System.Drawing.Color.FromArgb(239, 246, 252);
            this.lblStockAlert2Badge.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStockAlert2Badge.Location = new System.Drawing.Point(502, 0);
            this.lblStockAlert2Badge.Name = "lblStockAlert2Badge";
            this.lblStockAlert2Badge.Size = new System.Drawing.Size(118, 30);
            this.lblStockAlert2Badge.TabIndex = 3;
            this.lblStockAlert2Badge.Text = "Stock status";
            this.lblStockAlert2Badge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblStockAlert2Badge.UseMnemonic = false;
            // 
            // pnlStockAlert3
            // 
            this.pnlStockAlert3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlStockAlert3.BackColor = System.Drawing.Color.FromArgb(239, 246, 252);
            this.pnlStockAlert3.Controls.Add(this.lblStockAlert3Accent);
            this.pnlStockAlert3.Controls.Add(this.lblStockAlert3Name);
            this.pnlStockAlert3.Controls.Add(this.lblStockAlert3Quantity);
            this.pnlStockAlert3.Controls.Add(this.lblStockAlert3Badge);
            this.pnlStockAlert3.Location = new System.Drawing.Point(20, 122);
            this.pnlStockAlert3.Name = "pnlStockAlert3";
            this.pnlStockAlert3.Size = new System.Drawing.Size(626, 30);
            this.pnlStockAlert3.TabIndex = 6;
            // 
            // lblStockAlert3Accent
            // 
            this.lblStockAlert3Accent.AutoEllipsis = true;
            this.lblStockAlert3Accent.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStockAlert3Accent.Location = new System.Drawing.Point(0, 0);
            this.lblStockAlert3Accent.Name = "lblStockAlert3Accent";
            this.lblStockAlert3Accent.Size = new System.Drawing.Size(4, 30);
            this.lblStockAlert3Accent.TabIndex = 0;
            this.lblStockAlert3Accent.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStockAlert3Accent.UseMnemonic = false;
            // 
            // lblStockAlert3Name
            // 
            this.lblStockAlert3Name.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStockAlert3Name.AutoEllipsis = true;
            this.lblStockAlert3Name.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStockAlert3Name.Location = new System.Drawing.Point(14, 0);
            this.lblStockAlert3Name.Name = "lblStockAlert3Name";
            this.lblStockAlert3Name.Size = new System.Drawing.Size(340, 30);
            this.lblStockAlert3Name.TabIndex = 1;
            this.lblStockAlert3Name.Text = "Item name";
            this.lblStockAlert3Name.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStockAlert3Name.UseMnemonic = false;
            // 
            // lblStockAlert3Quantity
            // 
            this.lblStockAlert3Quantity.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStockAlert3Quantity.AutoEllipsis = true;
            this.lblStockAlert3Quantity.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStockAlert3Quantity.Location = new System.Drawing.Point(360, 0);
            this.lblStockAlert3Quantity.Name = "lblStockAlert3Quantity";
            this.lblStockAlert3Quantity.Size = new System.Drawing.Size(136, 30);
            this.lblStockAlert3Quantity.TabIndex = 2;
            this.lblStockAlert3Quantity.Text = "— available";
            this.lblStockAlert3Quantity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStockAlert3Quantity.UseMnemonic = false;
            // 
            // lblStockAlert3Badge
            // 
            this.lblStockAlert3Badge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStockAlert3Badge.AutoEllipsis = true;
            this.lblStockAlert3Badge.BackColor = System.Drawing.Color.FromArgb(239, 246, 252);
            this.lblStockAlert3Badge.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStockAlert3Badge.Location = new System.Drawing.Point(502, 0);
            this.lblStockAlert3Badge.Name = "lblStockAlert3Badge";
            this.lblStockAlert3Badge.Size = new System.Drawing.Size(118, 30);
            this.lblStockAlert3Badge.TabIndex = 3;
            this.lblStockAlert3Badge.Text = "Stock status";
            this.lblStockAlert3Badge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblStockAlert3Badge.UseMnemonic = false;
            // 
            // pnlRecentActivity
            // 
            this.pnlRecentActivity.BackColor = System.Drawing.Color.White;
            this.pnlRecentActivity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRecentActivity.Controls.Add(this.lblRecentActivityTitle);
            this.pnlRecentActivity.Controls.Add(this.lblRecentActivityEmpty);
            this.pnlRecentActivity.Controls.Add(this.lblRecentActivityHint);
            this.pnlRecentActivity.Controls.Add(this.btnRecentActivityViewAll);
            this.pnlRecentActivity.Location = new System.Drawing.Point(684, 92);
            this.pnlRecentActivity.Name = "pnlRecentActivity";
            this.pnlRecentActivity.Size = new System.Drawing.Size(668, 190);
            this.pnlRecentActivity.TabIndex = 4;
            this.pnlRecentActivity.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlRecentActivity_Paint);
            // 
            // lblRecentActivityTitle
            // 
            this.lblRecentActivityTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRecentActivityTitle.ForeColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.lblRecentActivityTitle.Location = new System.Drawing.Point(20, 18);
            this.lblRecentActivityTitle.Name = "lblRecentActivityTitle";
            this.lblRecentActivityTitle.Size = new System.Drawing.Size(230, 30);
            this.lblRecentActivityTitle.TabIndex = 0;
            this.lblRecentActivityTitle.Text = "Recent activity";
            this.lblRecentActivityTitle.UseMnemonic = false;
            this.lblRecentActivityTitle.Click += new System.EventHandler(this.lblRecentActivityTitle_Click);
            // 
            // lblRecentActivityEmpty
            // 
            this.lblRecentActivityEmpty.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblRecentActivityEmpty.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblRecentActivityEmpty.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblRecentActivityEmpty.Location = new System.Drawing.Point(20, 70);
            this.lblRecentActivityEmpty.Name = "lblRecentActivityEmpty";
            this.lblRecentActivityEmpty.Size = new System.Drawing.Size(628, 28);
            this.lblRecentActivityEmpty.TabIndex = 1;
            this.lblRecentActivityEmpty.Text = "No recent activity";
            this.lblRecentActivityEmpty.UseMnemonic = false;
            this.lblRecentActivityEmpty.Click += new System.EventHandler(this.lblRecentActivityEmpty_Click);
            // 
            // lblRecentActivityHint
            // 
            this.lblRecentActivityHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblRecentActivityHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRecentActivityHint.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblRecentActivityHint.Location = new System.Drawing.Point(20, 104);
            this.lblRecentActivityHint.Name = "lblRecentActivityHint";
            this.lblRecentActivityHint.Size = new System.Drawing.Size(628, 58);
            this.lblRecentActivityHint.TabIndex = 2;
            this.lblRecentActivityHint.Text = "Receipts, releases, and adjustments will appear here.";
            this.lblRecentActivityHint.UseMnemonic = false;
            this.lblRecentActivityHint.Click += new System.EventHandler(this.lblRecentActivityHint_Click);
            // 
            // btnRecentActivityViewAll
            // 
            this.btnRecentActivityViewAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRecentActivityViewAll.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
            this.btnRecentActivityViewAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRecentActivityViewAll.FlatAppearance.BorderSize = 0;
            this.btnRecentActivityViewAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecentActivityViewAll.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnRecentActivityViewAll.Location = new System.Drawing.Point(566, 15);
            this.btnRecentActivityViewAll.Name = "btnRecentActivityViewAll";
            this.btnRecentActivityViewAll.Size = new System.Drawing.Size(82, 38);
            this.btnRecentActivityViewAll.TabIndex = 3;
            this.btnRecentActivityViewAll.Text = "View all";
            this.btnRecentActivityViewAll.UseVisualStyleBackColor = false;
            this.btnRecentActivityViewAll.Click += new System.EventHandler(this.btnRecentActivityViewAll_Click);
            this.btnRecentActivityViewAll.Resize += new System.EventHandler(this.ActionButton_Resize);
            // 
            // pnlItemsStock
            // 
            this.pnlItemsStock.BackColor = System.Drawing.Color.White;
            this.pnlItemsStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlItemsStock.Controls.Add(this.lblItemsStockTitle);
            this.pnlItemsStock.Controls.Add(this.btnAddItem);
            this.pnlItemsStock.Controls.Add(this.btnManageCategories);
            this.pnlItemsStock.Controls.Add(this.lblSearchItems);
            this.pnlItemsStock.Controls.Add(this.txtSearchItems);
            this.pnlItemsStock.Controls.Add(this.cboStockFilter);
            this.pnlItemsStock.Controls.Add(this.dgvItems);
            this.pnlItemsStock.Controls.Add(this.lblItemsEmpty);
            this.pnlItemsStock.Controls.Add(this.lblStockExplanation);
            this.pnlItemsStock.Controls.Add(this.lblItemCount);
            this.pnlItemsStock.Controls.Add(this.btnPreviousPage);
            this.pnlItemsStock.Controls.Add(this.btnNextPage);
            this.pnlItemsStock.Location = new System.Drawing.Point(0, 302);
            this.pnlItemsStock.Name = "pnlItemsStock";
            this.pnlItemsStock.Size = new System.Drawing.Size(920, 516);
            this.pnlItemsStock.TabIndex = 5;
            // 
            // lblItemsStockTitle
            // 
            this.lblItemsStockTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblItemsStockTitle.ForeColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.lblItemsStockTitle.Location = new System.Drawing.Point(20, 18);
            this.lblItemsStockTitle.Name = "lblItemsStockTitle";
            this.lblItemsStockTitle.Size = new System.Drawing.Size(230, 30);
            this.lblItemsStockTitle.TabIndex = 0;
            this.lblItemsStockTitle.Text = "Items & stock";
            this.lblItemsStockTitle.UseMnemonic = false;
            // 
            // btnAddItem
            // 
            this.btnAddItem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddItem.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnAddItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddItem.FlatAppearance.BorderSize = 0;
            this.btnAddItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddItem.ForeColor = System.Drawing.Color.White;
            this.btnAddItem.Location = new System.Drawing.Point(782, 15);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(118, 38);
            this.btnAddItem.TabIndex = 1;
            this.btnAddItem.Text = "+ Add Item";
            this.btnAddItem.UseVisualStyleBackColor = false;
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            this.btnAddItem.Resize += new System.EventHandler(this.ActionButton_Resize);
            // 
            // btnManageCategories
            // 
            this.btnManageCategories.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnManageCategories.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(53)))), ((int)(((byte)(61)))));
            this.btnManageCategories.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnManageCategories.FlatAppearance.BorderSize = 0;
            this.btnManageCategories.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageCategories.ForeColor = System.Drawing.Color.White;
            this.btnManageCategories.Location = new System.Drawing.Point(588, 15);
            this.btnManageCategories.Name = "btnManageCategories";
            this.btnManageCategories.Size = new System.Drawing.Size(182, 38);
            this.btnManageCategories.TabIndex = 2;
            this.btnManageCategories.Text = "Manage Categories";
            this.btnManageCategories.UseVisualStyleBackColor = false;
            this.btnManageCategories.Click += new System.EventHandler(this.btnManageCategories_Click);
            this.btnManageCategories.Resize += new System.EventHandler(this.ActionButton_Resize);
            // 
            // lblSearchItems
            // 
            this.lblSearchItems.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSearchItems.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblSearchItems.Location = new System.Drawing.Point(20, 65);
            this.lblSearchItems.Name = "lblSearchItems";
            this.lblSearchItems.Size = new System.Drawing.Size(180, 22);
            this.lblSearchItems.TabIndex = 2;
            this.lblSearchItems.Text = "Search items";
            this.lblSearchItems.UseMnemonic = false;
            // 
            // txtSearchItems
            // 
            this.txtSearchItems.AccessibleName = "Search by item code or name";
            this.txtSearchItems.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearchItems.Location = new System.Drawing.Point(20, 90);
            this.txtSearchItems.Name = "txtSearchItems";
            this.txtSearchItems.Size = new System.Drawing.Size(710, 25);
            this.txtSearchItems.TabIndex = 3;
            // 
            // cboStockFilter
            // 
            this.cboStockFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboStockFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStockFilter.Items.AddRange(new object[] {
            "All stock statuses",
            "In stock",
            "Low stock",
            "Out of stock"});
            this.cboStockFilter.Location = new System.Drawing.Point(750, 90);
            this.cboStockFilter.Name = "cboStockFilter";
            this.cboStockFilter.Size = new System.Drawing.Size(150, 25);
            this.cboStockFilter.TabIndex = 4;
            // 
            // dgvItems
            // 
            this.dgvItems.AllowUserToAddRows = false;
            this.dgvItems.AllowUserToDeleteRows = false;
            this.dgvItems.AllowUserToResizeRows = false;
            this.dgvItems.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvItems.BackgroundColor = System.Drawing.Color.White;
            this.dgvItems.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(239, 246, 252);
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.dgvItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvItems.ColumnHeadersHeight = 38;
            this.dgvItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colItemId,
            this.colItemCode,
            this.colItem,
            this.colCategory,
            this.colUnit,
            this.colOnHand,
            this.colReserved,
            this.colAvailable,
            this.colReorderPoint,
            this.colStockStatus});
            this.dgvItems.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dgvItems.EnableHeadersVisualStyles = false;
            this.dgvItems.Location = new System.Drawing.Point(20, 139);
            this.dgvItems.MultiSelect = false;
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.ReadOnly = true;
            this.dgvItems.RowHeadersVisible = false;
            this.dgvItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvItems.Size = new System.Drawing.Size(880, 281);
            this.dgvItems.TabIndex = 5;
            this.dgvItems.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvItems_CellClick);
            this.dgvItems.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvItems_CellFormatting);
            // 
            // colItemId
            // 
            this.colItemId.FillWeight = 55F;
            this.colItemId.HeaderText = "ID";
            this.colItemId.MinimumWidth = 55;
            this.colItemId.Name = "colItemId";
            this.colItemId.ReadOnly = true;
            this.colItemId.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colItemCode
            // 
            this.colItemCode.FillWeight = 120F;
            this.colItemCode.HeaderText = "Code";
            this.colItemCode.MinimumWidth = 120;
            this.colItemCode.Name = "colItemCode";
            this.colItemCode.ReadOnly = true;
            this.colItemCode.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colItem
            // 
            this.colItem.FillWeight = 200F;
            this.colItem.HeaderText = "Item";
            this.colItem.MinimumWidth = 200;
            this.colItem.Name = "colItem";
            this.colItem.ReadOnly = true;
            this.colItem.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colCategory
            // 
            this.colCategory.FillWeight = 120F;
            this.colCategory.HeaderText = "Category";
            this.colCategory.MinimumWidth = 120;
            this.colCategory.Name = "colCategory";
            this.colCategory.ReadOnly = true;
            this.colCategory.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colUnit
            // 
            this.colUnit.FillWeight = 65F;
            this.colUnit.HeaderText = "Unit";
            this.colUnit.MinimumWidth = 65;
            this.colUnit.Name = "colUnit";
            this.colUnit.ReadOnly = true;
            this.colUnit.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colOnHand
            // 
            this.colOnHand.HeaderText = "On hand";
            this.colOnHand.MinimumWidth = 85;
            this.colOnHand.Name = "colOnHand";
            this.colOnHand.ReadOnly = true;
            this.colOnHand.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colReserved
            // 
            this.colReserved.HeaderText = "Reserved";
            this.colReserved.MinimumWidth = 85;
            this.colReserved.Name = "colReserved";
            this.colReserved.ReadOnly = true;
            this.colReserved.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colAvailable
            // 
            this.colAvailable.HeaderText = "Available";
            this.colAvailable.MinimumWidth = 85;
            this.colAvailable.Name = "colAvailable";
            this.colAvailable.ReadOnly = true;
            this.colAvailable.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colReorderPoint
            // 
            this.colReorderPoint.FillWeight = 110F;
            this.colReorderPoint.HeaderText = "Reorder point";
            this.colReorderPoint.MinimumWidth = 110;
            this.colReorderPoint.Name = "colReorderPoint";
            this.colReorderPoint.ReadOnly = true;
            this.colReorderPoint.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colStockStatus
            // 
            this.colStockStatus.FillWeight = 135F;
            this.colStockStatus.HeaderText = "Stock status";
            this.colStockStatus.MinimumWidth = 135;
            this.colStockStatus.Name = "colStockStatus";
            this.colStockStatus.ReadOnly = true;
            this.colStockStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // lblItemsEmpty
            // 
            this.lblItemsEmpty.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblItemsEmpty.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblItemsEmpty.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblItemsEmpty.Location = new System.Drawing.Point(25, 204);
            this.lblItemsEmpty.Name = "lblItemsEmpty";
            this.lblItemsEmpty.Size = new System.Drawing.Size(870, 75);
            this.lblItemsEmpty.TabIndex = 6;
            this.lblItemsEmpty.Text = "No items to display\nItem records will appear here when connected.";
            this.lblItemsEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblItemsEmpty.UseMnemonic = false;
            // 
            // lblStockExplanation
            // 
            this.lblStockExplanation.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblStockExplanation.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStockExplanation.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblStockExplanation.Location = new System.Drawing.Point(20, 434);
            this.lblStockExplanation.Name = "lblStockExplanation";
            this.lblStockExplanation.Size = new System.Drawing.Size(360, 24);
            this.lblStockExplanation.TabIndex = 7;
            this.lblStockExplanation.Text = "Available = on hand − reserved";
            this.lblStockExplanation.UseMnemonic = false;
            // 
            // lblItemCount
            // 
            this.lblItemCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblItemCount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblItemCount.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblItemCount.Location = new System.Drawing.Point(20, 472);
            this.lblItemCount.Name = "lblItemCount";
            this.lblItemCount.Size = new System.Drawing.Size(130, 28);
            this.lblItemCount.TabIndex = 8;
            this.lblItemCount.Text = "0 items";
            this.lblItemCount.UseMnemonic = false;
            // 
            // btnPreviousPage
            // 
            this.btnPreviousPage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPreviousPage.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
            this.btnPreviousPage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPreviousPage.Enabled = false;
            this.btnPreviousPage.FlatAppearance.BorderSize = 0;
            this.btnPreviousPage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPreviousPage.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnPreviousPage.Location = new System.Drawing.Point(730, 468);
            this.btnPreviousPage.Name = "btnPreviousPage";
            this.btnPreviousPage.Size = new System.Drawing.Size(90, 38);
            this.btnPreviousPage.TabIndex = 9;
            this.btnPreviousPage.Text = "Previous";
            this.btnPreviousPage.UseVisualStyleBackColor = false;
            this.btnPreviousPage.Resize += new System.EventHandler(this.ActionButton_Resize);
            // 
            // btnNextPage
            // 
            this.btnNextPage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNextPage.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
            this.btnNextPage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNextPage.Enabled = false;
            this.btnNextPage.FlatAppearance.BorderSize = 0;
            this.btnNextPage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNextPage.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnNextPage.Location = new System.Drawing.Point(830, 468);
            this.btnNextPage.Name = "btnNextPage";
            this.btnNextPage.Size = new System.Drawing.Size(70, 38);
            this.btnNextPage.TabIndex = 10;
            this.btnNextPage.Text = "Next";
            this.btnNextPage.UseVisualStyleBackColor = false;
            this.btnNextPage.Resize += new System.EventHandler(this.ActionButton_Resize);
            // 
            // pnlInventoryActions
            // 
            this.pnlInventoryActions.BackColor = System.Drawing.Color.White;
            this.pnlInventoryActions.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlInventoryActions.Controls.Add(this.btnReceiveItems);
            this.pnlInventoryActions.Controls.Add(this.btnInventoryRecords);
            this.pnlInventoryActions.Location = new System.Drawing.Point(936, 302);
            this.pnlInventoryActions.Name = "pnlInventoryActions";
            this.pnlInventoryActions.Size = new System.Drawing.Size(416, 82);
            this.pnlInventoryActions.TabIndex = 6;
            // 
            // btnReceiveItems
            // 
            this.btnReceiveItems.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnReceiveItems.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReceiveItems.FlatAppearance.BorderSize = 0;
            this.btnReceiveItems.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReceiveItems.ForeColor = System.Drawing.Color.White;
            this.btnReceiveItems.Location = new System.Drawing.Point(14, 18);
            this.btnReceiveItems.Name = "btnReceiveItems";
            this.btnReceiveItems.Size = new System.Drawing.Size(160, 38);
            this.btnReceiveItems.TabIndex = 0;
            this.btnReceiveItems.Text = "Receive";
            this.btnReceiveItems.UseVisualStyleBackColor = false;
            this.btnReceiveItems.Resize += new System.EventHandler(this.ActionButton_Resize);
            // 
            // btnInventoryRecords
            // 
            this.btnInventoryRecords.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
            this.btnInventoryRecords.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInventoryRecords.FlatAppearance.BorderSize = 0;
            this.btnInventoryRecords.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInventoryRecords.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnInventoryRecords.Location = new System.Drawing.Point(188, 18);
            this.btnInventoryRecords.Name = "btnInventoryRecords";
            this.btnInventoryRecords.Size = new System.Drawing.Size(154, 38);
            this.btnInventoryRecords.TabIndex = 2;
            this.btnInventoryRecords.Text = "Inventory Records";
            this.btnInventoryRecords.UseVisualStyleBackColor = false;
            this.btnInventoryRecords.Resize += new System.EventHandler(this.ActionButton_Resize);
            // 
            // pnlNeedsAttention
            // 
            this.pnlNeedsAttention.BackColor = System.Drawing.Color.White;
            this.pnlNeedsAttention.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlNeedsAttention.Controls.Add(this.lblNeedsAttentionTitle);
            this.pnlNeedsAttention.Controls.Add(this.lblNeedsAttentionEmpty);
            this.pnlNeedsAttention.Controls.Add(this.lblNeedsAttentionHint);
            this.pnlNeedsAttention.Controls.Add(this.flpInventoryRequests);
            this.pnlNeedsAttention.Controls.Add(this.btnInventoryRequestsViewAll);
            this.pnlNeedsAttention.Location = new System.Drawing.Point(936, 400);
            this.pnlNeedsAttention.Name = "pnlNeedsAttention";
            this.pnlNeedsAttention.Size = new System.Drawing.Size(416, 418);
            this.pnlNeedsAttention.TabIndex = 7;
            // 
            // lblNeedsAttentionTitle
            // 
            this.lblNeedsAttentionTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblNeedsAttentionTitle.ForeColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.lblNeedsAttentionTitle.Location = new System.Drawing.Point(20, 18);
            this.lblNeedsAttentionTitle.Name = "lblNeedsAttentionTitle";
            this.lblNeedsAttentionTitle.Size = new System.Drawing.Size(252, 30);
            this.lblNeedsAttentionTitle.TabIndex = 0;
            this.lblNeedsAttentionTitle.Text = "Inventory Requests";
            this.lblNeedsAttentionTitle.UseMnemonic = false;
            // 
            // lblNeedsAttentionEmpty
            // 
            this.lblNeedsAttentionEmpty.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNeedsAttentionEmpty.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblNeedsAttentionEmpty.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblNeedsAttentionEmpty.Location = new System.Drawing.Point(20, 70);
            this.lblNeedsAttentionEmpty.Name = "lblNeedsAttentionEmpty";
            this.lblNeedsAttentionEmpty.Size = new System.Drawing.Size(376, 28);
            this.lblNeedsAttentionEmpty.TabIndex = 1;
            this.lblNeedsAttentionEmpty.Text = "No active inventory requests";
            this.lblNeedsAttentionEmpty.UseMnemonic = false;
            // 
            // lblNeedsAttentionHint
            // 
            this.lblNeedsAttentionHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNeedsAttentionHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNeedsAttentionHint.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblNeedsAttentionHint.Location = new System.Drawing.Point(20, 104);
            this.lblNeedsAttentionHint.Name = "lblNeedsAttentionHint";
            this.lblNeedsAttentionHint.Size = new System.Drawing.Size(376, 58);
            this.lblNeedsAttentionHint.TabIndex = 2;
            this.lblNeedsAttentionHint.Text = "Approved requests, releases, and procurement progress appear here.";
            this.lblNeedsAttentionHint.UseMnemonic = false;
            this.lblNeedsAttentionHint.Click += new System.EventHandler(this.InventoryRequest_Click);
            // 
            // flpInventoryRequests
            // 
            this.flpInventoryRequests.AccessibleName = "Inventory requests needing attention";
            this.flpInventoryRequests.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpInventoryRequests.AutoScroll = true;
            this.flpInventoryRequests.BackColor = System.Drawing.Color.White;
            this.flpInventoryRequests.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpInventoryRequests.Location = new System.Drawing.Point(20, 62);
            this.flpInventoryRequests.Name = "flpInventoryRequests";
            this.flpInventoryRequests.Size = new System.Drawing.Size(374, 334);
            this.flpInventoryRequests.TabIndex = 3;
            this.flpInventoryRequests.WrapContents = false;
            // 
            // btnInventoryRequestsViewAll
            // 
            this.btnInventoryRequestsViewAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnInventoryRequestsViewAll.BackColor = System.Drawing.Color.White;
            this.btnInventoryRequestsViewAll.FlatAppearance.BorderSize = 0;
            this.btnInventoryRequestsViewAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInventoryRequestsViewAll.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(83)))), ((int)(((byte)(125)))));
            this.btnInventoryRequestsViewAll.Location = new System.Drawing.Point(308, 15);
            this.btnInventoryRequestsViewAll.Name = "btnInventoryRequestsViewAll";
            this.btnInventoryRequestsViewAll.Size = new System.Drawing.Size(86, 34);
            this.btnInventoryRequestsViewAll.TabIndex = 4;
            this.btnInventoryRequestsViewAll.Text = "View all";
            this.btnInventoryRequestsViewAll.UseVisualStyleBackColor = false;
            this.btnInventoryRequestsViewAll.Click += new System.EventHandler(this.btnInventoryRequestsViewAll_Click);
            // 
            // InventoryControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.Controls.Add(this.pnlInventoryCanvas);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.Name = "InventoryControl";
            this.Size = new System.Drawing.Size(1400, 864);
            this.Resize += new System.EventHandler(this.InventoryControl_Resize);
            this.pnlInventoryCanvas.ResumeLayout(false);
            this.pnlStockAlerts.ResumeLayout(false);
            this.pnlStockAlert1.ResumeLayout(false);
            this.pnlStockAlert2.ResumeLayout(false);
            this.pnlStockAlert3.ResumeLayout(false);
            this.pnlRecentActivity.ResumeLayout(false);
            this.pnlItemsStock.ResumeLayout(false);
            this.pnlItemsStock.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            this.pnlInventoryActions.ResumeLayout(false);
            this.pnlNeedsAttention.ResumeLayout(false);
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
this.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.btnStockAlertsViewAll.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.btnStockAlertsViewAll.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.btnStockAlertsViewAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnStockAlertsViewAll.UseVisualStyleBackColor = false;
this.btnStockAlertsViewAll.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnStockAlertsViewAll.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnStockAlertsViewAll.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnRecentActivityViewAll.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.btnRecentActivityViewAll.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.btnRecentActivityViewAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnRecentActivityViewAll.UseVisualStyleBackColor = false;
this.btnRecentActivityViewAll.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnRecentActivityViewAll.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnRecentActivityViewAll.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnAddItem.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnAddItem.ForeColor = System.Drawing.Color.White;
this.btnAddItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnAddItem.UseVisualStyleBackColor = false;
this.btnAddItem.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnAddItem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnAddItem.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnManageCategories.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnManageCategories.ForeColor = System.Drawing.Color.White;
this.btnManageCategories.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnManageCategories.UseVisualStyleBackColor = false;
this.btnManageCategories.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnManageCategories.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnManageCategories.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnPreviousPage.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.btnPreviousPage.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.btnPreviousPage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnPreviousPage.UseVisualStyleBackColor = false;
this.btnPreviousPage.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnPreviousPage.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnPreviousPage.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnNextPage.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.btnNextPage.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.btnNextPage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnNextPage.UseVisualStyleBackColor = false;
this.btnNextPage.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnNextPage.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnNextPage.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnReceiveItems.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnReceiveItems.ForeColor = System.Drawing.Color.White;
this.btnReceiveItems.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnReceiveItems.UseVisualStyleBackColor = false;
this.btnReceiveItems.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnReceiveItems.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnReceiveItems.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnInventoryRecords.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.btnInventoryRecords.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.btnInventoryRecords.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnInventoryRecords.UseVisualStyleBackColor = false;
this.btnInventoryRecords.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnInventoryRecords.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnInventoryRecords.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnInventoryRequestsViewAll.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.btnInventoryRequestsViewAll.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.btnInventoryRequestsViewAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnInventoryRequestsViewAll.UseVisualStyleBackColor = false;
this.btnInventoryRequestsViewAll.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnInventoryRequestsViewAll.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnInventoryRequestsViewAll.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.txtSearchItems.BackColor = System.Drawing.Color.White;
this.txtSearchItems.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.cboStockFilter.BackColor = System.Drawing.Color.White;
this.cboStockFilter.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.dgvItems.EnableHeadersVisualStyles = false;
this.dgvItems.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(239, 246, 252);
this.dgvItems.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.dgvItems.DefaultCellStyle.BackColor = System.Drawing.Color.White;
this.dgvItems.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.dgvItems.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.dgvItems.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.dgvItems.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
this.dgvItems.GridColor = System.Drawing.Color.FromArgb(199, 224, 244);
            this.btnStockAll.Name = "btnStockAll";
            this.btnStockAll.SetBounds(20, 62, 100, 54);
            this.btnStockAll.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnStockAll.Text = "All items\r\n0";
            this.btnStockAll.Tag = "All items";
            this.btnStockAll.Click += new System.EventHandler(this.StockFilter_Click);
            this.pnlItemsStock.Controls.Add(this.btnStockAll);
            this.btnStockIn.Name = "btnStockIn";
            this.btnStockIn.SetBounds(128, 62, 100, 54);
            this.btnStockIn.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnStockIn.Text = "In stock\r\n0";
            this.btnStockIn.Tag = "In stock";
            this.btnStockIn.Click += new System.EventHandler(this.StockFilter_Click);
            this.pnlItemsStock.Controls.Add(this.btnStockIn);
            this.btnStockLow.Name = "btnStockLow";
            this.btnStockLow.SetBounds(236, 62, 100, 54);
            this.btnStockLow.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnStockLow.Text = "Low stock\r\n0";
            this.btnStockLow.Tag = "Low stock";
            this.btnStockLow.Click += new System.EventHandler(this.StockFilter_Click);
            this.pnlItemsStock.Controls.Add(this.btnStockLow);
            this.btnStockOut.Name = "btnStockOut";
            this.btnStockOut.SetBounds(344, 62, 100, 54);
            this.btnStockOut.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnStockOut.Text = "Out of stock\r\n0";
            this.btnStockOut.Tag = "Out of stock";
            this.btnStockOut.Click += new System.EventHandler(this.StockFilter_Click);
            this.pnlItemsStock.Controls.Add(this.btnStockOut);
            this.pnlActivity1.Name = "pnlActivity1";
            this.lblActivity1Title.Name = "lblActivity1Title";
            this.lblActivity1Item.Name = "lblActivity1Item";
            this.lblActivity1Date.Name = "lblActivity1Date";
            this.picActivity1.Name = "picActivity1";
            this.pnlActivity1.SetBounds(20, 58, 628, 50);
            this.pnlActivity1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlActivity1.Visible = false;
            this.picActivity1.SetBounds(0, 9, 30, 30);
            this.picActivity1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.lblActivity1Title.SetBounds(40, 2, 380, 22);
            this.lblActivity1Title.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblActivity1Title.AutoEllipsis = true;
            this.lblActivity1Item.SetBounds(40, 25, 460, 22);
            this.lblActivity1Item.AutoEllipsis = true;
            this.lblActivity1Item.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblActivity1Date.SetBounds(500, 3, 128, 22);
            this.lblActivity1Date.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lblActivity1Date.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.pnlActivity1.Controls.Add(this.picActivity1);
            this.pnlActivity1.Controls.Add(this.lblActivity1Title);
            this.pnlActivity1.Controls.Add(this.lblActivity1Item);
            this.pnlActivity1.Controls.Add(this.lblActivity1Date);
            this.pnlRecentActivity.Controls.Add(this.pnlActivity1);
            this.pnlActivity2.Name = "pnlActivity2";
            this.lblActivity2Title.Name = "lblActivity2Title";
            this.lblActivity2Item.Name = "lblActivity2Item";
            this.lblActivity2Date.Name = "lblActivity2Date";
            this.picActivity2.Name = "picActivity2";
            this.pnlActivity2.SetBounds(20, 112, 628, 50);
            this.pnlActivity2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlActivity2.Visible = false;
            this.picActivity2.SetBounds(0, 9, 30, 30);
            this.picActivity2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.lblActivity2Title.SetBounds(40, 2, 380, 22);
            this.lblActivity2Title.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblActivity2Title.AutoEllipsis = true;
            this.lblActivity2Item.SetBounds(40, 25, 460, 22);
            this.lblActivity2Item.AutoEllipsis = true;
            this.lblActivity2Item.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblActivity2Date.SetBounds(500, 3, 128, 22);
            this.lblActivity2Date.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lblActivity2Date.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.pnlActivity2.Controls.Add(this.picActivity2);
            this.pnlActivity2.Controls.Add(this.lblActivity2Title);
            this.pnlActivity2.Controls.Add(this.lblActivity2Item);
            this.pnlActivity2.Controls.Add(this.lblActivity2Date);
            this.pnlRecentActivity.Controls.Add(this.pnlActivity2);
            this.pnlActivity3.Name = "pnlActivity3";
            this.lblActivity3Title.Name = "lblActivity3Title";
            this.lblActivity3Item.Name = "lblActivity3Item";
            this.lblActivity3Date.Name = "lblActivity3Date";
            this.picActivity3.Name = "picActivity3";
            this.pnlActivity3.SetBounds(20, 166, 628, 50);
            this.pnlActivity3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlActivity3.Visible = false;
            this.picActivity3.SetBounds(0, 9, 30, 30);
            this.picActivity3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.lblActivity3Title.SetBounds(40, 2, 380, 22);
            this.lblActivity3Title.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblActivity3Title.AutoEllipsis = true;
            this.lblActivity3Item.SetBounds(40, 25, 460, 22);
            this.lblActivity3Item.AutoEllipsis = true;
            this.lblActivity3Item.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblActivity3Date.SetBounds(500, 3, 128, 22);
            this.lblActivity3Date.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lblActivity3Date.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.pnlActivity3.Controls.Add(this.picActivity3);
            this.pnlActivity3.Controls.Add(this.lblActivity3Title);
            this.pnlActivity3.Controls.Add(this.lblActivity3Item);
            this.pnlActivity3.Controls.Add(this.lblActivity3Date);
            this.pnlRecentActivity.Controls.Add(this.pnlActivity3);
            this.cboStockFilter.Visible = false;
            this.lblSearchItems.Location = new System.Drawing.Point(20, 124);
            this.txtSearchItems.SetBounds(20, 148, 880, 26);
            this.dgvItems.SetBounds(20, 190, 880, 230);
            this.lblItemsEmpty.Location = new System.Drawing.Point(25, 230);
            this.lblItemsStockTitle.Size = new System.Drawing.Size(190, 30);
            this.btnManageCategories.Text = "Manage Categories";
            this.btnManageCategories.Width = 165;
            this.btnReceiveItems.SetBounds(16, 17, 130, 38);
            this.btnInventoryRecords.SetBounds(154, 17, 186, 38);
            this.pnlStockAlert1.Location = new System.Drawing.Point(20, 58);
            this.pnlStockAlert1.Height = 46;
            this.lblStockAlert1Accent.Text = "!";
            this.lblStockAlert1Accent.ForeColor = System.Drawing.Color.FromArgb(152, 43, 55);
            this.lblStockAlert1Accent.Size = new System.Drawing.Size(24, 30);
            this.lblStockAlert1Name.Location = new System.Drawing.Point(32, 0);
            this.lblStockAlert1Quantity.Location = new System.Drawing.Point(32, 22);
            this.pnlStockAlert2.Location = new System.Drawing.Point(20, 108);
            this.pnlStockAlert2.Height = 46;
            this.lblStockAlert2Accent.Text = "!";
            this.lblStockAlert2Accent.ForeColor = System.Drawing.Color.FromArgb(152, 43, 55);
            this.lblStockAlert2Accent.Size = new System.Drawing.Size(24, 30);
            this.lblStockAlert2Name.Location = new System.Drawing.Point(32, 0);
            this.lblStockAlert2Quantity.Location = new System.Drawing.Point(32, 22);
            this.pnlStockAlert3.Location = new System.Drawing.Point(20, 158);
            this.pnlStockAlert3.Height = 46;
            this.lblStockAlert3Accent.Text = "!";
            this.lblStockAlert3Accent.ForeColor = System.Drawing.Color.FromArgb(152, 43, 55);
            this.lblStockAlert3Accent.Size = new System.Drawing.Size(24, 30);
            this.lblStockAlert3Name.Location = new System.Drawing.Point(32, 0);
            this.lblStockAlert3Quantity.Location = new System.Drawing.Point(32, 22);
            this.lblStockAlertsHint.Top = 214;
            this.lblStockAlertsHint.Height = 24;
            this.txtSearchItems.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
this.lblActivity1Title.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
this.lblStockAlert1Quantity.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
this.lblStockAlert1Quantity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
this.lblActivity2Title.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
this.lblStockAlert2Quantity.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
this.lblStockAlert2Quantity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
this.lblActivity3Title.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
this.lblStockAlert3Quantity.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
this.lblStockAlert3Quantity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
this.picActivity1.Visible = false;
this.lblActivity1Title.SetBounds(0, 0, 112, 24);
this.lblActivity1Title.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
this.lblActivity1Title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
this.lblActivity1Item.SetBounds(0, 26, 628, 22);
this.picActivity2.Visible = false;
this.lblActivity2Title.SetBounds(0, 0, 112, 24);
this.lblActivity2Title.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
this.lblActivity2Title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
this.lblActivity2Item.SetBounds(0, 26, 628, 22);
this.picActivity3.Visible = false;
this.lblActivity3Title.SetBounds(0, 0, 112, 24);
this.lblActivity3Title.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
this.lblActivity3Title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
this.lblActivity3Item.SetBounds(0, 26, 628, 22);
this.lblActivity1Summary.Name = "lblActivity1Summary";
this.lblActivity1Summary.AutoEllipsis = true;
this.lblActivity1Summary.Font = new System.Drawing.Font("Segoe UI", 9F);
this.lblActivity1Summary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
this.pnlActivity1.Controls.Add(this.lblActivity1Summary);
this.lblStockAlert1Accent.Visible = false;
this.lblActivity2Summary.Name = "lblActivity2Summary";
this.lblActivity2Summary.AutoEllipsis = true;
this.lblActivity2Summary.Font = new System.Drawing.Font("Segoe UI", 9F);
this.lblActivity2Summary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
this.pnlActivity2.Controls.Add(this.lblActivity2Summary);
this.lblStockAlert2Accent.Visible = false;
this.lblActivity3Summary.Name = "lblActivity3Summary";
this.lblActivity3Summary.AutoEllipsis = true;
this.lblActivity3Summary.Font = new System.Drawing.Font("Segoe UI", 9F);
this.lblActivity3Summary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
this.pnlActivity3.Controls.Add(this.lblActivity3Summary);
this.lblStockAlert3Accent.Visible = false;
this.pnlStockAlert1.Height = 36;
this.lblStockAlert1Name.SetBounds(0, 4, 344, 26);
this.lblStockAlert1Name.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
this.lblStockAlert1Name.AutoEllipsis = true;
this.lblStockAlert1Quantity.SetBounds(356, 4, 128, 26);
this.lblStockAlert1Quantity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
this.lblStockAlert1Badge.SetBounds(496, 4, 106, 26);
this.pnlStockAlert2.Height = 36;
this.lblStockAlert2Name.SetBounds(0, 4, 344, 26);
this.lblStockAlert2Name.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
this.lblStockAlert2Name.AutoEllipsis = true;
this.lblStockAlert2Quantity.SetBounds(356, 4, 128, 26);
this.lblStockAlert2Quantity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
this.lblStockAlert2Badge.SetBounds(496, 4, 106, 26);
this.pnlStockAlert3.Height = 36;
this.lblStockAlert3Name.SetBounds(0, 4, 344, 26);
this.lblStockAlert3Name.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
this.lblStockAlert3Name.AutoEllipsis = true;
this.lblStockAlert3Quantity.SetBounds(356, 4, 128, 26);
this.lblStockAlert3Quantity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
this.lblStockAlert3Badge.SetBounds(496, 4, 106, 26);
this.lblActivity1Item.SetBounds(0, 0, 370, 23);
this.lblActivity1Summary.SetBounds(0, 24, 370, 22);
this.lblActivity1Title.SetBounds(382, 10, 112, 24);
this.lblActivity1Date.SetBounds(506, 11, 122, 22);
this.lblActivity2Item.SetBounds(0, 0, 370, 23);
this.lblActivity2Summary.SetBounds(0, 24, 370, 22);
this.lblActivity2Title.SetBounds(382, 10, 112, 24);
this.lblActivity2Date.SetBounds(506, 11, 122, 22);
this.lblActivity3Item.SetBounds(0, 0, 370, 23);
this.lblActivity3Summary.SetBounds(0, 24, 370, 22);
this.lblActivity3Title.SetBounds(382, 10, 112, 24);
this.lblActivity3Date.SetBounds(506, 11, 122, 22);
this.lblActivity1Item.SetBounds(0, 10, 210, 26);
this.lblActivity1Item.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
this.lblActivity1Summary.SetBounds(218, 10, 160, 26);
this.lblActivity1Title.SetBounds(394, 10, 100, 26);
this.lblActivity1Date.SetBounds(506, 10, 122, 26);
this.lblActivity1Date.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
this.lblActivity2Item.SetBounds(0, 10, 210, 26);
this.lblActivity2Item.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
this.lblActivity2Summary.SetBounds(218, 10, 160, 26);
this.lblActivity2Title.SetBounds(394, 10, 100, 26);
this.lblActivity2Date.SetBounds(506, 10, 122, 26);
this.lblActivity2Date.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
this.lblActivity3Item.SetBounds(0, 10, 210, 26);
this.lblActivity3Item.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
this.lblActivity3Summary.SetBounds(218, 10, 160, 26);
this.lblActivity3Title.SetBounds(394, 10, 100, 26);
this.lblActivity3Date.SetBounds(506, 10, 122, 26);
this.lblActivity3Date.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
this.ResumeLayout(false);

        }
        #endregion
        private System.Windows.Forms.Panel pnlInventoryCanvas;
        private System.Windows.Forms.Label lblInventoryTitle;
        private System.Windows.Forms.Label lblInventorySubtitle;
        private System.Windows.Forms.Label lblActiveItemCount;
        private System.Windows.Forms.Panel pnlStockAlert1;
        private System.Windows.Forms.Label lblStockAlert1Accent;
        private System.Windows.Forms.Label lblStockAlert1Name;
        private System.Windows.Forms.Label lblStockAlert1Quantity;
        private System.Windows.Forms.Label lblStockAlert1Badge;
        private System.Windows.Forms.Panel pnlStockAlert2;
        private System.Windows.Forms.Label lblStockAlert2Accent;
        private System.Windows.Forms.Label lblStockAlert2Name;
        private System.Windows.Forms.Label lblStockAlert2Quantity;
        private System.Windows.Forms.Label lblStockAlert2Badge;
        private System.Windows.Forms.Panel pnlStockAlert3;
        private System.Windows.Forms.Label lblStockAlert3Accent;
        private System.Windows.Forms.Label lblStockAlert3Name;
        private System.Windows.Forms.Label lblStockAlert3Quantity;
        private System.Windows.Forms.Label lblStockAlert3Badge;
        private System.Windows.Forms.Panel pnlStockAlerts;
        private System.Windows.Forms.Label lblStockAlertsTitle;
        private System.Windows.Forms.Label lblStockAlertsEmpty;
        private System.Windows.Forms.Label lblStockAlertsHint;
        private System.Windows.Forms.Button btnStockAlertsViewAll;
        private System.Windows.Forms.Panel pnlRecentActivity;
        private System.Windows.Forms.Label lblRecentActivityTitle;
        private System.Windows.Forms.Label lblRecentActivityEmpty;
        private System.Windows.Forms.Label lblRecentActivityHint;
        private System.Windows.Forms.Button btnRecentActivityViewAll;
        private System.Windows.Forms.Panel pnlItemsStock;
        private System.Windows.Forms.Label lblItemsStockTitle;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.Button btnManageCategories;
        private System.Windows.Forms.Label lblSearchItems;
        private System.Windows.Forms.TextBox txtSearchItems;
        private System.Windows.Forms.ComboBox cboStockFilter;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReorderPoint;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStockStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOnHand;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReserved;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAvailable;
        private System.Windows.Forms.Label lblItemsEmpty;
        private System.Windows.Forms.Label lblStockExplanation;
        private System.Windows.Forms.Label lblItemCount;
        private System.Windows.Forms.Button btnPreviousPage;
        private System.Windows.Forms.Button btnNextPage;
        private System.Windows.Forms.Panel pnlInventoryActions;
        private System.Windows.Forms.Button btnReceiveItems;
        private System.Windows.Forms.Button btnInventoryRecords;
        private System.Windows.Forms.Button btnInventoryRequestsViewAll;
        private System.Windows.Forms.Panel pnlNeedsAttention;
        private System.Windows.Forms.FlowLayoutPanel flpInventoryRequests;
        private System.Windows.Forms.Label lblNeedsAttentionTitle;
        private System.Windows.Forms.Label lblNeedsAttentionEmpty;
        private System.Windows.Forms.Label lblNeedsAttentionHint;
        private System.Windows.Forms.Button btnStockAll;
        private System.Windows.Forms.Button btnStockIn;
        private System.Windows.Forms.Button btnStockLow;
        private System.Windows.Forms.Button btnStockOut;
        private System.Windows.Forms.Panel pnlActivity1;
        private System.Windows.Forms.Label lblActivity1Title;
        private System.Windows.Forms.Label lblActivity1Item;
        private System.Windows.Forms.Label lblActivity1Date;
        private System.Windows.Forms.PictureBox picActivity1;
        private System.Windows.Forms.Panel pnlActivity2;
        private System.Windows.Forms.Label lblActivity2Title;
        private System.Windows.Forms.Label lblActivity2Item;
        private System.Windows.Forms.Label lblActivity2Date;
        private System.Windows.Forms.PictureBox picActivity2;
        private System.Windows.Forms.Panel pnlActivity3;
        private System.Windows.Forms.Label lblActivity3Title;
        private System.Windows.Forms.Label lblActivity3Item;
        private System.Windows.Forms.Label lblActivity3Date;
        private System.Windows.Forms.PictureBox picActivity3;
        private System.Windows.Forms.Label lblActivity1Summary;
        private System.Windows.Forms.Label lblActivity2Summary;
        private System.Windows.Forms.Label lblActivity3Summary;
    }
}
