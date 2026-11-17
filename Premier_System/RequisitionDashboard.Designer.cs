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
            this.lblDashboardTitle = new System.Windows.Forms.Label();
            this.btnNewRequisition = new System.Windows.Forms.Button();
            this.pnlCardPending = new System.Windows.Forms.Panel();
            this.pnlCardRevision = new System.Windows.Forms.Panel();
            this.pnlCardProcurement = new System.Windows.Forms.Panel();
            this.pnlCardFulfilled = new System.Windows.Forms.Panel();
            this.lblCardPendingCount = new System.Windows.Forms.Label();
            this.lblCardRevisionCount = new System.Windows.Forms.Label();
            this.lblCardProcurementCount = new System.Windows.Forms.Label();
            this.lblCardFulfilledCount = new System.Windows.Forms.Label();
            this.panelTable = new System.Windows.Forms.Panel();
            this.dgvRequisitions = new System.Windows.Forms.DataGridView();
            this.cboStatusFilter = new System.Windows.Forms.ComboBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblListTitle = new System.Windows.Forms.Label();
            this.btnClearFilter = new System.Windows.Forms.Button();
            this.pnlCardPending.SuspendLayout();
            this.pnlCardRevision.SuspendLayout();
            this.panelTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequisitions)).BeginInit();
            this.SuspendLayout();
            // 
            // lblDashboardTitle
            // 
            this.lblDashboardTitle.AutoSize = true;
            this.lblDashboardTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.lblDashboardTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(53)))), ((int)(((byte)(61)))));
            this.lblDashboardTitle.Location = new System.Drawing.Point(20, 17);
            this.lblDashboardTitle.Name = "lblDashboardTitle";
            this.lblDashboardTitle.Size = new System.Drawing.Size(158, 29);
            this.lblDashboardTitle.TabIndex = 6;
            this.lblDashboardTitle.Text = "Requisitions";
            // 
            // btnNewRequisition
            // 
            this.btnNewRequisition.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNewRequisition.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(53)))), ((int)(((byte)(61)))));
            this.btnNewRequisition.FlatAppearance.BorderSize = 0;
            this.btnNewRequisition.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewRequisition.ForeColor = System.Drawing.Color.White;
            this.btnNewRequisition.Location = new System.Drawing.Point(412, 17);
            this.btnNewRequisition.Name = "btnNewRequisition";
            this.btnNewRequisition.Size = new System.Drawing.Size(154, 34);
            this.btnNewRequisition.TabIndex = 5;
            this.btnNewRequisition.Text = "+ New Requisition";
            this.btnNewRequisition.UseVisualStyleBackColor = false;
            this.btnNewRequisition.Click += new System.EventHandler(this.btnNewRequisition_Click);
            // 
            // pnlCardPending
            // 
            this.pnlCardPending.Location = new System.Drawing.Point(0, 0);
            this.pnlCardPending.Name = "pnlCardPending";
            this.pnlCardPending.Size = new System.Drawing.Size(200, 100);
            this.pnlCardPending.TabIndex = 4;
            // 
            // pnlCardRevision
            // 
            this.pnlCardRevision.Location = new System.Drawing.Point(20, 49);
            this.pnlCardRevision.Name = "pnlCardRevision";
            this.pnlCardRevision.Size = new System.Drawing.Size(200, 100);
            this.pnlCardRevision.TabIndex = 3;
            // 
            // pnlCardProcurement
            // 
            this.pnlCardProcurement.Location = new System.Drawing.Point(131, 48);
            this.pnlCardProcurement.Name = "pnlCardProcurement";
            this.pnlCardProcurement.Size = new System.Drawing.Size(200, 100);
            this.pnlCardProcurement.TabIndex = 2;
            // 
            // pnlCardFulfilled
            // 
            this.pnlCardFulfilled.Location = new System.Drawing.Point(366, 57);
            this.pnlCardFulfilled.Name = "pnlCardFulfilled";
            this.pnlCardFulfilled.Size = new System.Drawing.Size(200, 100);
            this.pnlCardFulfilled.TabIndex = 1;
            // 
            // lblCardPendingCount
            // 
            this.lblCardPendingCount.Location = new System.Drawing.Point(0, 0);
            this.lblCardPendingCount.Name = "lblCardPendingCount";
            this.lblCardPendingCount.Size = new System.Drawing.Size(100, 23);
            this.lblCardPendingCount.TabIndex = 0;
            // 
            // lblCardRevisionCount
            // 
            this.lblCardRevisionCount.Location = new System.Drawing.Point(0, 0);
            this.lblCardRevisionCount.Name = "lblCardRevisionCount";
            this.lblCardRevisionCount.Size = new System.Drawing.Size(100, 23);
            this.lblCardRevisionCount.TabIndex = 0;
            // 
            // lblCardProcurementCount
            // 
            this.lblCardProcurementCount.Location = new System.Drawing.Point(0, 0);
            this.lblCardProcurementCount.Name = "lblCardProcurementCount";
            this.lblCardProcurementCount.Size = new System.Drawing.Size(100, 23);
            this.lblCardProcurementCount.TabIndex = 0;
            // 
            // lblCardFulfilledCount
            // 
            this.lblCardFulfilledCount.Location = new System.Drawing.Point(0, 0);
            this.lblCardFulfilledCount.Name = "lblCardFulfilledCount";
            this.lblCardFulfilledCount.Size = new System.Drawing.Size(100, 23);
            this.lblCardFulfilledCount.TabIndex = 0;
            // 
            // panelTable
            // 
            this.panelTable.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelTable.BackColor = System.Drawing.Color.White;
            this.panelTable.Controls.Add(this.dgvRequisitions);
            this.panelTable.Controls.Add(this.cboStatusFilter);
            this.panelTable.Controls.Add(this.txtSearch);
            this.panelTable.Controls.Add(this.lblListTitle);
            this.panelTable.Controls.Add(this.btnClearFilter);
            this.panelTable.Location = new System.Drawing.Point(20, 154);
            this.panelTable.Name = "panelTable";
            this.panelTable.Size = new System.Drawing.Size(546, 260);
            this.panelTable.TabIndex = 0;
            // 
            // dgvRequisitions
            // 
            this.dgvRequisitions.AllowUserToAddRows = false;
            this.dgvRequisitions.AllowUserToDeleteRows = false;
            this.dgvRequisitions.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRequisitions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRequisitions.BackgroundColor = System.Drawing.Color.White;
            this.dgvRequisitions.Location = new System.Drawing.Point(18, 78);
            this.dgvRequisitions.Name = "dgvRequisitions";
            this.dgvRequisitions.ReadOnly = true;
            this.dgvRequisitions.RowHeadersVisible = false;
            this.dgvRequisitions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRequisitions.Size = new System.Drawing.Size(510, 165);
            this.dgvRequisitions.TabIndex = 0;
            this.dgvRequisitions.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRequisitions_CellDoubleClick);
            // 
            // cboStatusFilter
            // 
            this.cboStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatusFilter.Items.AddRange(new object[] {
            "All statuses",
            "Pending",
            "For Revision",
            "For Procurement",
            "Fulfilled"});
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
            this.txtSearch.Location = new System.Drawing.Point(174, 43);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(270, 20);
            this.txtSearch.TabIndex = 2;
            this.txtSearch.TextChanged += new System.EventHandler(this.FilterChanged);
            // 
            // lblListTitle
            // 
            this.lblListTitle.AutoSize = true;
            this.lblListTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblListTitle.Location = new System.Drawing.Point(14, 12);
            this.lblListTitle.Name = "lblListTitle";
            this.lblListTitle.Size = new System.Drawing.Size(124, 18);
            this.lblListTitle.TabIndex = 3;
            this.lblListTitle.Text = "Requisition List";
            // 
            // btnClearFilter
            // 
            this.btnClearFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearFilter.Location = new System.Drawing.Point(451, 41);
            this.btnClearFilter.Name = "btnClearFilter";
            this.btnClearFilter.Size = new System.Drawing.Size(78, 24);
            this.btnClearFilter.TabIndex = 4;
            this.btnClearFilter.Text = "Clear";
            this.btnClearFilter.Click += new System.EventHandler(this.btnClearFilter_Click);
            // 
            // RequisitionDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.Controls.Add(this.pnlCardFulfilled);
            this.Controls.Add(this.pnlCardProcurement);
            this.Controls.Add(this.pnlCardRevision);
            this.Controls.Add(this.panelTable);
            this.Controls.Add(this.pnlCardPending);
            this.Controls.Add(this.btnNewRequisition);
            this.Controls.Add(this.lblDashboardTitle);
            this.Name = "RequisitionDashboard";
            this.Size = new System.Drawing.Size(590, 435);
            this.pnlCardPending.ResumeLayout(false);
            this.pnlCardRevision.ResumeLayout(false);
            this.panelTable.ResumeLayout(false);
            this.panelTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequisitions)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblDashboardTitle, lblCardPendingCount, lblCardRevisionCount, lblCardProcurementCount, lblCardFulfilledCount, lblListTitle;
        private System.Windows.Forms.Button btnNewRequisition, btnClearFilter;
        private System.Windows.Forms.Panel pnlCardPending, pnlCardRevision, pnlCardProcurement, pnlCardFulfilled, panelTable;
        private System.Windows.Forms.DataGridView dgvRequisitions;
        private System.Windows.Forms.ComboBox cboStatusFilter;
        private System.Windows.Forms.TextBox txtSearch;
    }
}
