namespace Premier_System
{
    partial class RequisitionDashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tlpDashboardLayout = new System.Windows.Forms.TableLayoutPanel();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblDashboardTitle = new System.Windows.Forms.Label();
            this.btnNewRequisition = new Premier_System.PremierButton();
            this.tlpStatusCards = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCardPending = new System.Windows.Forms.Panel();
            this.lblCardPendingCount = new System.Windows.Forms.Label();
            this.lblCardPendingTitle = new System.Windows.Forms.Label();
            this.pnlCardRevision = new System.Windows.Forms.Panel();
            this.lblCardRevisionCount = new System.Windows.Forms.Label();
            this.lblCardRevisionTitle = new System.Windows.Forms.Label();
            this.pnlCardApproved = new System.Windows.Forms.Panel();
            this.lblCardApprovedCount = new System.Windows.Forms.Label();
            this.lblCardApprovedTitle = new System.Windows.Forms.Label();
            this.pnlCardProcurement = new System.Windows.Forms.Panel();
            this.lblCardProcurementCount = new System.Windows.Forms.Label();
            this.lblCardProcurementTitle = new System.Windows.Forms.Label();
            this.tlpSummaryCards = new System.Windows.Forms.TableLayoutPanel();
            this.lowStockCard = new System.Windows.Forms.Panel();
            this.tlpLowStockCard = new System.Windows.Forms.TableLayoutPanel();
            this.dgvLowStockItems = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblLowStockTitle = new System.Windows.Forms.Label();
            this.purchaseOrdersCard = new System.Windows.Forms.Panel();
            this.tlpPurchaseOrdersCard = new System.Windows.Forms.TableLayoutPanel();
            this.dgvOpenPurchaseOrders = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblOpenPurchaseOrdersTitle = new System.Windows.Forms.Label();
            this.panelTable = new System.Windows.Forms.Panel();
            this.dgvRequisitions = new System.Windows.Forms.DataGridView();
            this.cboStatusFilter = new System.Windows.Forms.ComboBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblListTitle = new System.Windows.Forms.Label();
            this.btnClearFilter = new Premier_System.PremierButton();
            this.tlpDashboardLayout.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.tlpStatusCards.SuspendLayout();
            this.pnlCardPending.SuspendLayout();
            this.pnlCardRevision.SuspendLayout();
            this.pnlCardApproved.SuspendLayout();
            this.pnlCardProcurement.SuspendLayout();
            this.tlpSummaryCards.SuspendLayout();
            this.lowStockCard.SuspendLayout();
            this.tlpLowStockCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLowStockItems)).BeginInit();
            this.purchaseOrdersCard.SuspendLayout();
            this.tlpPurchaseOrdersCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOpenPurchaseOrders)).BeginInit();
            this.panelTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequisitions)).BeginInit();
            this.SuspendLayout();
            //
            // tlpDashboardLayout
            //
            this.tlpDashboardLayout.ColumnCount = 1;
            this.tlpDashboardLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDashboardLayout.Controls.Add(this.headerPanel, 0, 0);
            this.tlpDashboardLayout.Controls.Add(this.tlpStatusCards, 0, 1);
            this.tlpDashboardLayout.Controls.Add(this.tlpSummaryCards, 0, 2);
            this.tlpDashboardLayout.Controls.Add(this.panelTable, 0, 3);
            this.tlpDashboardLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDashboardLayout.Location = new System.Drawing.Point(0, 0);
            this.tlpDashboardLayout.Name = "tlpDashboardLayout";
            this.tlpDashboardLayout.Padding = new System.Windows.Forms.Padding(14);
            this.tlpDashboardLayout.RowCount = 4;
            this.tlpDashboardLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.tlpDashboardLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 82F));
            this.tlpDashboardLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 144F));
            this.tlpDashboardLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDashboardLayout.Size = new System.Drawing.Size(910, 549);
            this.tlpDashboardLayout.TabIndex = 0;
            //
            // headerPanel
            //
            this.headerPanel.Controls.Add(this.lblDashboardTitle);
            this.headerPanel.Controls.Add(this.btnNewRequisition);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.headerPanel.Location = new System.Drawing.Point(14, 14);
            this.headerPanel.Margin = new System.Windows.Forms.Padding(0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(882, 56);
            this.headerPanel.TabIndex = 0;
            //
            // lblDashboardTitle
            //
            this.lblDashboardTitle.AutoSize = true;
            this.lblDashboardTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.lblDashboardTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblDashboardTitle.Location = new System.Drawing.Point(6, 10);
            this.lblDashboardTitle.Name = "lblDashboardTitle";
            this.lblDashboardTitle.Size = new System.Drawing.Size(158, 29);
            this.lblDashboardTitle.TabIndex = 6;
            this.lblDashboardTitle.Text = "Requisitions";
            //
            // btnNewRequisition
            //
            this.btnNewRequisition.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNewRequisition.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(212)))));
            this.btnNewRequisition.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.btnNewRequisition.FlatAppearance.BorderSize = 0;
            this.btnNewRequisition.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(212)))));
            this.btnNewRequisition.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(212)))));
            this.btnNewRequisition.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewRequisition.ForeColor = System.Drawing.Color.White;
            this.btnNewRequisition.Location = new System.Drawing.Point(714, 10);
            this.btnNewRequisition.Name = "btnNewRequisition";
            this.btnNewRequisition.Size = new System.Drawing.Size(154, 34);
            this.btnNewRequisition.TabIndex = 5;
            this.btnNewRequisition.Text = "+ New Requisition";
            this.btnNewRequisition.UseVisualStyleBackColor = false;
            this.btnNewRequisition.Click += new System.EventHandler(this.btnNewRequisition_Click);
            //
            // tlpStatusCards
            //
            this.tlpStatusCards.ColumnCount = 4;
            this.tlpStatusCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStatusCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStatusCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStatusCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStatusCards.Controls.Add(this.pnlCardPending, 0, 0);
            this.tlpStatusCards.Controls.Add(this.pnlCardRevision, 1, 0);
            this.tlpStatusCards.Controls.Add(this.pnlCardApproved, 2, 0);
            this.tlpStatusCards.Controls.Add(this.pnlCardProcurement, 3, 0);
            this.tlpStatusCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpStatusCards.Location = new System.Drawing.Point(14, 70);
            this.tlpStatusCards.Margin = new System.Windows.Forms.Padding(0);
            this.tlpStatusCards.Name = "tlpStatusCards";
            this.tlpStatusCards.RowCount = 1;
            this.tlpStatusCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpStatusCards.Size = new System.Drawing.Size(882, 82);
            this.tlpStatusCards.TabIndex = 1;
            //
            // pnlCardPending
            //
            this.pnlCardPending.BackColor = System.Drawing.Color.White;
            this.pnlCardPending.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardPending.Controls.Add(this.lblCardPendingCount);
            this.pnlCardPending.Controls.Add(this.lblCardPendingTitle);
            this.pnlCardPending.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardPending.Location = new System.Drawing.Point(4, 4);
            this.pnlCardPending.Margin = new System.Windows.Forms.Padding(4);
            this.pnlCardPending.Name = "pnlCardPending";
            this.pnlCardPending.Size = new System.Drawing.Size(212, 74);
            this.pnlCardPending.TabIndex = 4;
            //
            // lblCardPendingCount
            //
            this.lblCardPendingCount.AutoSize = true;
            this.lblCardPendingCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.lblCardPendingCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(212)))));
            this.lblCardPendingCount.Location = new System.Drawing.Point(10, 32);
            this.lblCardPendingCount.Name = "lblCardPendingCount";
            this.lblCardPendingCount.Size = new System.Drawing.Size(22, 29);
            this.lblCardPendingCount.TabIndex = 0;
            this.lblCardPendingCount.Text = "-";
            //
            // lblCardPendingTitle
            //
            this.lblCardPendingTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblCardPendingTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblCardPendingTitle.Location = new System.Drawing.Point(10, 8);
            this.lblCardPendingTitle.Name = "lblCardPendingTitle";
            this.lblCardPendingTitle.Size = new System.Drawing.Size(120, 18);
            this.lblCardPendingTitle.TabIndex = 1;
            this.lblCardPendingTitle.Text = "Pending";
            //
            // pnlCardRevision
            //
            this.pnlCardRevision.BackColor = System.Drawing.Color.White;
            this.pnlCardRevision.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardRevision.Controls.Add(this.lblCardRevisionCount);
            this.pnlCardRevision.Controls.Add(this.lblCardRevisionTitle);
            this.pnlCardRevision.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardRevision.Location = new System.Drawing.Point(224, 4);
            this.pnlCardRevision.Margin = new System.Windows.Forms.Padding(4);
            this.pnlCardRevision.Name = "pnlCardRevision";
            this.pnlCardRevision.Size = new System.Drawing.Size(212, 74);
            this.pnlCardRevision.TabIndex = 3;
            //
            // lblCardRevisionCount
            //
            this.lblCardRevisionCount.AutoSize = true;
            this.lblCardRevisionCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.lblCardRevisionCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(212)))));
            this.lblCardRevisionCount.Location = new System.Drawing.Point(10, 32);
            this.lblCardRevisionCount.Name = "lblCardRevisionCount";
            this.lblCardRevisionCount.Size = new System.Drawing.Size(22, 29);
            this.lblCardRevisionCount.TabIndex = 0;
            this.lblCardRevisionCount.Text = "-";
            //
            // lblCardRevisionTitle
            //
            this.lblCardRevisionTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblCardRevisionTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblCardRevisionTitle.Location = new System.Drawing.Point(10, 8);
            this.lblCardRevisionTitle.Name = "lblCardRevisionTitle";
            this.lblCardRevisionTitle.Size = new System.Drawing.Size(120, 18);
            this.lblCardRevisionTitle.TabIndex = 1;
            this.lblCardRevisionTitle.Text = "For Revision";
            //
            // pnlCardApproved
            //
            this.pnlCardApproved.BackColor = System.Drawing.Color.White;
            this.pnlCardApproved.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardApproved.Controls.Add(this.lblCardApprovedCount);
            this.pnlCardApproved.Controls.Add(this.lblCardApprovedTitle);
            this.pnlCardApproved.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardApproved.Location = new System.Drawing.Point(444, 4);
            this.pnlCardApproved.Margin = new System.Windows.Forms.Padding(4);
            this.pnlCardApproved.Name = "pnlCardApproved";
            this.pnlCardApproved.Size = new System.Drawing.Size(212, 74);
            this.pnlCardApproved.TabIndex = 1;
            //
            // lblCardApprovedCount
            //
            this.lblCardApprovedCount.AutoSize = true;
            this.lblCardApprovedCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.lblCardApprovedCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(212)))));
            this.lblCardApprovedCount.Location = new System.Drawing.Point(10, 32);
            this.lblCardApprovedCount.Name = "lblCardApprovedCount";
            this.lblCardApprovedCount.Size = new System.Drawing.Size(22, 29);
            this.lblCardApprovedCount.TabIndex = 0;
            this.lblCardApprovedCount.Text = "-";
            //
            // lblCardApprovedTitle
            //
            this.lblCardApprovedTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblCardApprovedTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblCardApprovedTitle.Location = new System.Drawing.Point(10, 8);
            this.lblCardApprovedTitle.Name = "lblCardApprovedTitle";
            this.lblCardApprovedTitle.Size = new System.Drawing.Size(120, 18);
            this.lblCardApprovedTitle.TabIndex = 1;
            this.lblCardApprovedTitle.Text = "Approved";
            //
            // pnlCardProcurement
            //
            this.pnlCardProcurement.BackColor = System.Drawing.Color.White;
            this.pnlCardProcurement.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardProcurement.Controls.Add(this.lblCardProcurementCount);
            this.pnlCardProcurement.Controls.Add(this.lblCardProcurementTitle);
            this.pnlCardProcurement.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardProcurement.Location = new System.Drawing.Point(664, 4);
            this.pnlCardProcurement.Margin = new System.Windows.Forms.Padding(4);
            this.pnlCardProcurement.Name = "pnlCardProcurement";
            this.pnlCardProcurement.Size = new System.Drawing.Size(214, 74);
            this.pnlCardProcurement.TabIndex = 2;
            //
            // lblCardProcurementCount
            //
            this.lblCardProcurementCount.AutoSize = true;
            this.lblCardProcurementCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.lblCardProcurementCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(212)))));
            this.lblCardProcurementCount.Location = new System.Drawing.Point(10, 32);
            this.lblCardProcurementCount.Name = "lblCardProcurementCount";
            this.lblCardProcurementCount.Size = new System.Drawing.Size(22, 29);
            this.lblCardProcurementCount.TabIndex = 0;
            this.lblCardProcurementCount.Text = "-";
            //
            // lblCardProcurementTitle
            //
            this.lblCardProcurementTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblCardProcurementTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblCardProcurementTitle.Location = new System.Drawing.Point(10, 8);
            this.lblCardProcurementTitle.Name = "lblCardProcurementTitle";
            this.lblCardProcurementTitle.Size = new System.Drawing.Size(140, 18);
            this.lblCardProcurementTitle.TabIndex = 1;
            this.lblCardProcurementTitle.Text = "For Procurement";
            //
            // tlpSummaryCards
            //
            this.tlpSummaryCards.ColumnCount = 2;
            this.tlpSummaryCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSummaryCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSummaryCards.Controls.Add(this.lowStockCard, 0, 0);
            this.tlpSummaryCards.Controls.Add(this.purchaseOrdersCard, 1, 0);
            this.tlpSummaryCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSummaryCards.Location = new System.Drawing.Point(14, 152);
            this.tlpSummaryCards.Margin = new System.Windows.Forms.Padding(0);
            this.tlpSummaryCards.Name = "tlpSummaryCards";
            this.tlpSummaryCards.RowCount = 1;
            this.tlpSummaryCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSummaryCards.Size = new System.Drawing.Size(882, 144);
            this.tlpSummaryCards.TabIndex = 2;
            //
            // lowStockCard
            //
            this.lowStockCard.BackColor = System.Drawing.Color.White;
            this.lowStockCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lowStockCard.Controls.Add(this.tlpLowStockCard);
            this.lowStockCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lowStockCard.Location = new System.Drawing.Point(4, 4);
            this.lowStockCard.Margin = new System.Windows.Forms.Padding(4);
            this.lowStockCard.Name = "lowStockCard";
            this.lowStockCard.Size = new System.Drawing.Size(433, 136);
            this.lowStockCard.TabIndex = 7;
            this.tlpLowStockCard.ColumnCount = 1;
            this.tlpLowStockCard.RowCount = 2;
            this.tlpLowStockCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpLowStockCard.Margin = new System.Windows.Forms.Padding(0);
            this.tlpLowStockCard.Padding = new System.Windows.Forms.Padding(8);
            this.tlpLowStockCard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLowStockCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpLowStockCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLowStockCard.Controls.Add(this.lblLowStockTitle, 0, 0);
            this.tlpLowStockCard.Controls.Add(this.dgvLowStockItems, 0, 1);
            this.tlpLowStockCard.Name = "tlpLowStockCard";
            //
            // dgvLowStockItems
            //
            this.dgvLowStockItems.AllowUserToAddRows = false;
            this.dgvLowStockItems.AllowUserToDeleteRows = false;
            this.dgvLowStockItems.AllowUserToResizeRows = false;
            this.dgvLowStockItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLowStockItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLowStockItems.BackgroundColor = System.Drawing.Color.White;
            this.dgvLowStockItems.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLowStockItems.ColumnHeadersHeight = 25;
            this.dgvLowStockItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvLowStockItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3});
            this.dgvLowStockItems.Margin = new System.Windows.Forms.Padding(0);
            this.dgvLowStockItems.Name = "dgvLowStockItems";
            this.dgvLowStockItems.ReadOnly = true;
            this.dgvLowStockItems.RowHeadersVisible = false;
            this.dgvLowStockItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLowStockItems.Size = new System.Drawing.Size(409, 84);
            this.dgvLowStockItems.TabIndex = 0;
            //
            // dataGridViewTextBoxColumn1
            //
            this.dataGridViewTextBoxColumn1.HeaderText = "ITEM";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            //
            // dataGridViewTextBoxColumn2
            //
            this.dataGridViewTextBoxColumn2.HeaderText = "AVAILABLE";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            //
            // dataGridViewTextBoxColumn3
            //
            this.dataGridViewTextBoxColumn3.HeaderText = "REORDER";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            //
            // lblLowStockTitle
            //
            this.lblLowStockTitle.AutoSize = true;
            this.lblLowStockTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblLowStockTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(212)))));
            this.lblLowStockTitle.Location = new System.Drawing.Point(12, 8);
            this.lblLowStockTitle.Name = "lblLowStockTitle";
            this.lblLowStockTitle.Size = new System.Drawing.Size(124, 17);
            this.lblLowStockTitle.TabIndex = 1;
            this.lblLowStockTitle.Text = "Low Stock Items";
            this.lblLowStockTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLowStockTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // purchaseOrdersCard
            //
            this.purchaseOrdersCard.BackColor = System.Drawing.Color.White;
            this.purchaseOrdersCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.purchaseOrdersCard.Controls.Add(this.tlpPurchaseOrdersCard);
            this.purchaseOrdersCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.purchaseOrdersCard.Location = new System.Drawing.Point(445, 4);
            this.purchaseOrdersCard.Margin = new System.Windows.Forms.Padding(4);
            this.purchaseOrdersCard.Name = "purchaseOrdersCard";
            this.purchaseOrdersCard.Size = new System.Drawing.Size(433, 136);
            this.purchaseOrdersCard.TabIndex = 8;
            this.tlpPurchaseOrdersCard.ColumnCount = 1;
            this.tlpPurchaseOrdersCard.RowCount = 2;
            this.tlpPurchaseOrdersCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPurchaseOrdersCard.Margin = new System.Windows.Forms.Padding(0);
            this.tlpPurchaseOrdersCard.Padding = new System.Windows.Forms.Padding(8);
            this.tlpPurchaseOrdersCard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPurchaseOrdersCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpPurchaseOrdersCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPurchaseOrdersCard.Controls.Add(this.lblOpenPurchaseOrdersTitle, 0, 0);
            this.tlpPurchaseOrdersCard.Controls.Add(this.dgvOpenPurchaseOrders, 0, 1);
            this.tlpPurchaseOrdersCard.Name = "tlpPurchaseOrdersCard";
            //
            // dgvOpenPurchaseOrders
            //
            this.dgvOpenPurchaseOrders.AllowUserToAddRows = false;
            this.dgvOpenPurchaseOrders.AllowUserToDeleteRows = false;
            this.dgvOpenPurchaseOrders.AllowUserToResizeRows = false;
            this.dgvOpenPurchaseOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOpenPurchaseOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOpenPurchaseOrders.BackgroundColor = System.Drawing.Color.White;
            this.dgvOpenPurchaseOrders.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvOpenPurchaseOrders.ColumnHeadersHeight = 25;
            this.dgvOpenPurchaseOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvOpenPurchaseOrders.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6});
            this.dgvOpenPurchaseOrders.Margin = new System.Windows.Forms.Padding(0);
            this.dgvOpenPurchaseOrders.Name = "dgvOpenPurchaseOrders";
            this.dgvOpenPurchaseOrders.ReadOnly = true;
            this.dgvOpenPurchaseOrders.RowHeadersVisible = false;
            this.dgvOpenPurchaseOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOpenPurchaseOrders.Size = new System.Drawing.Size(409, 84);
            this.dgvOpenPurchaseOrders.TabIndex = 0;
            //
            // dataGridViewTextBoxColumn4
            //
            this.dataGridViewTextBoxColumn4.HeaderText = "PO NO.";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            //
            // dataGridViewTextBoxColumn5
            //
            this.dataGridViewTextBoxColumn5.HeaderText = "SUPPLIER";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            //
            // dataGridViewTextBoxColumn6
            //
            this.dataGridViewTextBoxColumn6.HeaderText = "STATUS";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.ReadOnly = true;
            //
            // lblOpenPurchaseOrdersTitle
            //
            this.lblOpenPurchaseOrdersTitle.AutoSize = true;
            this.lblOpenPurchaseOrdersTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblOpenPurchaseOrdersTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(212)))));
            this.lblOpenPurchaseOrdersTitle.Location = new System.Drawing.Point(12, 8);
            this.lblOpenPurchaseOrdersTitle.Name = "lblOpenPurchaseOrdersTitle";
            this.lblOpenPurchaseOrdersTitle.Size = new System.Drawing.Size(175, 17);
            this.lblOpenPurchaseOrdersTitle.TabIndex = 1;
            this.lblOpenPurchaseOrdersTitle.Text = "Open Purchase Orders";
            this.lblOpenPurchaseOrdersTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOpenPurchaseOrdersTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // panelTable
            //
            this.panelTable.BackColor = System.Drawing.Color.White;
            this.panelTable.Controls.Add(this.dgvRequisitions);
            this.panelTable.Controls.Add(this.cboStatusFilter);
            this.panelTable.Controls.Add(this.txtSearch);
            this.panelTable.Controls.Add(this.lblListTitle);
            this.panelTable.Controls.Add(this.btnClearFilter);
            this.panelTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTable.Location = new System.Drawing.Point(18, 300);
            this.panelTable.Margin = new System.Windows.Forms.Padding(4);
            this.panelTable.Name = "panelTable";
            this.panelTable.Size = new System.Drawing.Size(874, 231);
            this.panelTable.TabIndex = 0;
            //
            // dgvRequisitions
            //
            this.dgvRequisitions.AllowUserToAddRows = false;
            this.dgvRequisitions.AllowUserToDeleteRows = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.dgvRequisitions.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvRequisitions.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRequisitions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRequisitions.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRequisitions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(236)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRequisitions.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvRequisitions.EnableHeadersVisualStyles = false;
            this.dgvRequisitions.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.dgvRequisitions.Location = new System.Drawing.Point(18, 78);
            this.dgvRequisitions.Name = "dgvRequisitions";
            this.dgvRequisitions.ReadOnly = true;
            this.dgvRequisitions.RowHeadersVisible = false;
            this.dgvRequisitions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRequisitions.Size = new System.Drawing.Size(838, 136);
            this.dgvRequisitions.TabIndex = 0;
            this.dgvRequisitions.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRequisitions_CellDoubleClick);
            //
            // cboStatusFilter
            //
            this.cboStatusFilter.BackColor = System.Drawing.Color.White;
            this.cboStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatusFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.cboStatusFilter.Items.AddRange(new object[] {
            "All statuses",
            "Pending",
            "For Revision",
            "Approved",
            "Reserved",
            "For Procurement",
            "Partially Fulfilled",
            "Cancelled"});
            this.cboStatusFilter.Location = new System.Drawing.Point(18, 43);
            this.cboStatusFilter.Name = "cboStatusFilter";
            this.cboStatusFilter.Size = new System.Drawing.Size(145, 21);
            this.cboStatusFilter.TabIndex = 1;
            this.cboStatusFilter.SelectedIndexChanged += new System.EventHandler(this.FilterChanged);
            //
            // txtSearch
            //
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.BackColor = System.Drawing.Color.White;
            this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtSearch.Location = new System.Drawing.Point(174, 43);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(598, 20);
            this.txtSearch.TabIndex = 2;
            this.txtSearch.TextChanged += new System.EventHandler(this.FilterChanged);
            //
            // lblListTitle
            //
            this.lblListTitle.AutoSize = true;
            this.lblListTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblListTitle.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblListTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblListTitle.Location = new System.Drawing.Point(14, 12);
            this.lblListTitle.Name = "lblListTitle";
            this.lblListTitle.Size = new System.Drawing.Size(119, 18);
            this.lblListTitle.TabIndex = 3;
            this.lblListTitle.Text = "Requisition List";
            //
            // btnClearFilter
            //
            this.btnClearFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(236)))), ((int)(((byte)(249)))));
            this.btnClearFilter.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.btnClearFilter.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.btnClearFilter.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.btnClearFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnClearFilter.Location = new System.Drawing.Point(779, 41);
            this.btnClearFilter.Name = "btnClearFilter";
            this.btnClearFilter.Size = new System.Drawing.Size(78, 24);
            this.btnClearFilter.TabIndex = 4;
            this.btnClearFilter.Text = "Clear";
            this.btnClearFilter.UseVisualStyleBackColor = false;
            this.btnClearFilter.Click += new System.EventHandler(this.btnClearFilter_Click);
            //
            // RequisitionDashboard
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.Controls.Add(this.tlpDashboardLayout);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.Name = "RequisitionDashboard";
            this.Size = new System.Drawing.Size(910, 549);
            this.tlpDashboardLayout.ResumeLayout(false);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.tlpStatusCards.ResumeLayout(false);
            this.pnlCardPending.ResumeLayout(false);
            this.pnlCardPending.PerformLayout();
            this.pnlCardRevision.ResumeLayout(false);
            this.pnlCardRevision.PerformLayout();
            this.pnlCardApproved.ResumeLayout(false);
            this.pnlCardApproved.PerformLayout();
            this.pnlCardProcurement.ResumeLayout(false);
            this.pnlCardProcurement.PerformLayout();
            this.tlpSummaryCards.ResumeLayout(false);
            this.tlpLowStockCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLowStockItems)).EndInit();
            this.lowStockCard.ResumeLayout(false);
            this.tlpLowStockCard.PerformLayout();
            this.tlpPurchaseOrdersCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOpenPurchaseOrders)).EndInit();
            this.purchaseOrdersCard.ResumeLayout(false);
            this.tlpPurchaseOrdersCard.PerformLayout();
            this.panelTable.ResumeLayout(false);
            this.panelTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequisitions)).EndInit();
                        this.headerPanel.BackColor = System.Drawing.Color.White;
            this.lblDashboardTitle.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblDashboardTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.pnlCardPending.BackColor = System.Drawing.Color.White;
            this.lblCardPendingCount.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblCardPendingTitle.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblCardPendingTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.pnlCardRevision.BackColor = System.Drawing.Color.White;
            this.lblCardRevisionCount.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblCardRevisionTitle.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblCardRevisionTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.pnlCardApproved.BackColor = System.Drawing.Color.White;
            this.lblCardApprovedCount.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblCardApprovedTitle.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblCardApprovedTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.pnlCardProcurement.BackColor = System.Drawing.Color.White;
            this.lblCardProcurementCount.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblCardProcurementTitle.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblCardProcurementTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lowStockCard.BackColor = System.Drawing.Color.White;
            this.dgvLowStockItems.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvLowStockItems.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvLowStockItems.RowTemplate.Height = 34;
            this.lblLowStockTitle.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblLowStockTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.purchaseOrdersCard.BackColor = System.Drawing.Color.White;
            this.dgvOpenPurchaseOrders.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvOpenPurchaseOrders.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvOpenPurchaseOrders.RowTemplate.Height = 34;
            this.lblOpenPurchaseOrdersTitle.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblOpenPurchaseOrdersTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.panelTable.BackColor = System.Drawing.Color.White;
            this.dgvRequisitions.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvRequisitions.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvRequisitions.RowTemplate.Height = 34;
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblListTitle.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblListTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);

            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Label lblDashboardTitle, lblCardPendingCount, lblCardRevisionCount, lblCardProcurementCount, lblCardApprovedCount, lblListTitle;
        private System.Windows.Forms.Label lblCardPendingTitle, lblCardRevisionTitle, lblCardApprovedTitle, lblCardProcurementTitle;
        private System.Windows.Forms.Label lblLowStockTitle, lblOpenPurchaseOrdersTitle;
        private System.Windows.Forms.Button btnNewRequisition, btnClearFilter;
        private System.Windows.Forms.Panel pnlCardPending, pnlCardRevision, pnlCardApproved, pnlCardProcurement, panelTable;
        private System.Windows.Forms.Panel lowStockCard, purchaseOrdersCard, headerPanel;
        private System.Windows.Forms.TableLayoutPanel tlpDashboardLayout, tlpStatusCards, tlpSummaryCards, tlpLowStockCard, tlpPurchaseOrdersCard;
        private System.Windows.Forms.DataGridView dgvLowStockItems, dgvOpenPurchaseOrders;
        private System.Windows.Forms.DataGridView dgvRequisitions;
        private System.Windows.Forms.ComboBox cboStatusFilter;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
    }
}
