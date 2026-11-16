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
            this.pnlCardProcurement.SuspendLayout();
            this.pnlCardFulfilled.SuspendLayout();
            this.panelTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequisitions)).BeginInit();
            this.SuspendLayout();
            //
            // lblDashboardTitle
            //
            this.lblDashboardTitle.AutoSize = true;
            this.lblDashboardTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.lblDashboardTitle.ForeColor = System.Drawing.Color.FromArgb(43, 53, 61);
            this.lblDashboardTitle.Location = new System.Drawing.Point(20, 17);
            this.lblDashboardTitle.Name = "lblDashboardTitle";
            this.lblDashboardTitle.Size = new System.Drawing.Size(168, 29);
            this.lblDashboardTitle.Text = "Requisitions";
            //
            // btnNewRequisition
            //
            this.btnNewRequisition.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnNewRequisition.BackColor = System.Drawing.Color.FromArgb(43, 53, 61);
            this.btnNewRequisition.FlatAppearance.BorderSize = 0;
            this.btnNewRequisition.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewRequisition.ForeColor = System.Drawing.Color.White;
            this.btnNewRequisition.Location = new System.Drawing.Point(412, 17);
            this.btnNewRequisition.Name = "btnNewRequisition";
            this.btnNewRequisition.Size = new System.Drawing.Size(154, 34);
            this.btnNewRequisition.Text = "+ New Requisition";
            this.btnNewRequisition.UseVisualStyleBackColor = false;
            this.btnNewRequisition.Click += new System.EventHandler(this.btnNewRequisition_Click);
            //
            // cards
            //
            //
            // panelTable
            //
            this.panelTable.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.panelTable.BackColor = System.Drawing.Color.White;
            this.panelTable.Controls.Add(this.dgvRequisitions);
            this.panelTable.Controls.Add(this.cboStatusFilter);
            this.panelTable.Controls.Add(this.txtSearch);
            this.panelTable.Controls.Add(this.lblListTitle);
            this.panelTable.Controls.Add(this.btnClearFilter);
            this.panelTable.Location = new System.Drawing.Point(20, 154);
            this.panelTable.Name = "panelTable";
            this.panelTable.Size = new System.Drawing.Size(546, 260);
            //
            // lblListTitle
            //
            this.lblListTitle.AutoSize = true;
            this.lblListTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblListTitle.Location = new System.Drawing.Point(14, 12);
            this.lblListTitle.Text = "Requisition List";
            //
            // cboStatusFilter
            //
            this.cboStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatusFilter.Items.AddRange(new object[] { "All statuses", "Pending", "For Revision", "For Procurement", "Fulfilled" });
            this.cboStatusFilter.Location = new System.Drawing.Point(18, 43);
            this.cboStatusFilter.Size = new System.Drawing.Size(145, 21);
            this.cboStatusFilter.SelectedIndex = 0;
            this.cboStatusFilter.SelectedIndexChanged += new System.EventHandler(this.FilterChanged);
            //
            // txtSearch
            //
            this.txtSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtSearch.Location = new System.Drawing.Point(174, 43);
            this.txtSearch.Size = new System.Drawing.Size(270, 20);
            this.txtSearch.TextChanged += new System.EventHandler(this.FilterChanged);
            //
            // btnClearFilter
            //
            this.btnClearFilter.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnClearFilter.Location = new System.Drawing.Point(451, 41);
            this.btnClearFilter.Size = new System.Drawing.Size(78, 24);
            this.btnClearFilter.Text = "Clear";
            this.btnClearFilter.Click += new System.EventHandler(this.btnClearFilter_Click);
            //
            // dgvRequisitions
            //
            this.dgvRequisitions.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvRequisitions.AllowUserToAddRows = false;
            this.dgvRequisitions.AllowUserToDeleteRows = false;
            this.dgvRequisitions.AutoGenerateColumns = false;
            this.dgvRequisitions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRequisitions.BackgroundColor = System.Drawing.Color.White;
            this.dgvRequisitions.ReadOnly = true;
            this.dgvRequisitions.RowHeadersVisible = false;
            this.dgvRequisitions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRequisitions.Location = new System.Drawing.Point(18, 78);
            this.dgvRequisitions.Size = new System.Drawing.Size(510, 165);
            this.dgvRequisitions.Columns.Add("RequisitionNo", "Requisition No.");
            this.dgvRequisitions.Columns.Add("Requestor", "Requestor");
            this.dgvRequisitions.Columns.Add("Department", "Department");
            this.dgvRequisitions.Columns.Add("Date", "Request Date");
            this.dgvRequisitions.Columns.Add("Status", "Status");
            this.dgvRequisitions.Columns[0].DataPropertyName = "RequisitionNo";
            this.dgvRequisitions.Columns[1].DataPropertyName = "Requestor";
            this.dgvRequisitions.Columns[2].DataPropertyName = "Department";
            this.dgvRequisitions.Columns[3].DataPropertyName = "Date";
            this.dgvRequisitions.Columns[4].DataPropertyName = "Status";
            this.dgvRequisitions.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRequisitions_CellDoubleClick);
            //
            // RequisitionDashboard
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(251, 244, 238);
            this.Controls.Add(this.panelTable);
            this.Controls.Add(this.pnlCardFulfilled);
            this.Controls.Add(this.pnlCardProcurement);
            this.Controls.Add(this.pnlCardRevision);
            this.Controls.Add(this.pnlCardPending);
            this.Controls.Add(this.btnNewRequisition);
            this.Controls.Add(this.lblDashboardTitle);
            this.Name = "RequisitionDashboard";
            this.Size = new System.Drawing.Size(590, 435);
            this.pnlCardPending.ResumeLayout(false);
            this.pnlCardPending.PerformLayout();
            this.pnlCardRevision.ResumeLayout(false);
            this.pnlCardRevision.PerformLayout();
            this.pnlCardProcurement.ResumeLayout(false);
            this.pnlCardProcurement.PerformLayout();
            this.pnlCardFulfilled.ResumeLayout(false);
            this.pnlCardFulfilled.PerformLayout();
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
