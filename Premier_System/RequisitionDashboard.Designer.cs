namespace Premier_System
{
    partial class RequisitionDashboard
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
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.lblDashboardTitle = new System.Windows.Forms.Label();
            this.pnlCardPending = new System.Windows.Forms.Panel();
            this.pnlCardFulfilled = new System.Windows.Forms.Panel();
            this.pnlCardRevision = new System.Windows.Forms.Panel();
            this.pnlCardProcurement = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblCardPendingCount = new System.Windows.Forms.Label();
            this.lblCardRevisionCount = new System.Windows.Forms.Label();
            this.lblCardProcurementCount = new System.Windows.Forms.Label();
            this.lblCardFulfilledCount = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dgvRequisitions = new System.Windows.Forms.DataGridView();
            this.cboStatusFilter = new System.Windows.Forms.ComboBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.pnlCardPending.SuspendLayout();
            this.pnlCardFulfilled.SuspendLayout();
            this.pnlCardRevision.SuspendLayout();
            this.pnlCardProcurement.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequisitions)).BeginInit();
            this.SuspendLayout();
            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(157, 450);
            this.panelSidebar.TabIndex = 2;
            // 
            // lblDashboardTitle
            // 
            this.lblDashboardTitle.AutoSize = true;
            this.lblDashboardTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDashboardTitle.Location = new System.Drawing.Point(180, 21);
            this.lblDashboardTitle.Name = "lblDashboardTitle";
            this.lblDashboardTitle.Size = new System.Drawing.Size(124, 24);
            this.lblDashboardTitle.TabIndex = 3;
            this.lblDashboardTitle.Text = "Requisitions";
            // 
            // pnlCardPending
            // 
            this.pnlCardPending.Controls.Add(this.lblCardPendingCount);
            this.pnlCardPending.Controls.Add(this.label1);
            this.pnlCardPending.Location = new System.Drawing.Point(175, 57);
            this.pnlCardPending.Name = "pnlCardPending";
            this.pnlCardPending.Size = new System.Drawing.Size(149, 85);
            this.pnlCardPending.TabIndex = 4;
            // 
            // pnlCardFulfilled
            // 
            this.pnlCardFulfilled.Controls.Add(this.lblCardFulfilledCount);
            this.pnlCardFulfilled.Controls.Add(this.label4);
            this.pnlCardFulfilled.Location = new System.Drawing.Point(641, 57);
            this.pnlCardFulfilled.Name = "pnlCardFulfilled";
            this.pnlCardFulfilled.Size = new System.Drawing.Size(149, 85);
            this.pnlCardFulfilled.TabIndex = 5;
            // 
            // pnlCardRevision
            // 
            this.pnlCardRevision.Controls.Add(this.lblCardRevisionCount);
            this.pnlCardRevision.Controls.Add(this.label2);
            this.pnlCardRevision.Location = new System.Drawing.Point(330, 57);
            this.pnlCardRevision.Name = "pnlCardRevision";
            this.pnlCardRevision.Size = new System.Drawing.Size(149, 85);
            this.pnlCardRevision.TabIndex = 5;
            // 
            // pnlCardProcurement
            // 
            this.pnlCardProcurement.Controls.Add(this.lblCardProcurementCount);
            this.pnlCardProcurement.Controls.Add(this.label3);
            this.pnlCardProcurement.Location = new System.Drawing.Point(486, 57);
            this.pnlCardProcurement.Name = "pnlCardProcurement";
            this.pnlCardProcurement.Size = new System.Drawing.Size(149, 85);
            this.pnlCardProcurement.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Pending";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "For Revision";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(14, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "For Procurement";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 9);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(42, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Fulfilled";
            // 
            // lblCardPendingCount
            // 
            this.lblCardPendingCount.AutoSize = true;
            this.lblCardPendingCount.Location = new System.Drawing.Point(15, 31);
            this.lblCardPendingCount.Name = "lblCardPendingCount";
            this.lblCardPendingCount.Size = new System.Drawing.Size(10, 13);
            this.lblCardPendingCount.TabIndex = 1;
            this.lblCardPendingCount.Text = "-";
            // 
            // lblCardRevisionCount
            // 
            this.lblCardRevisionCount.AutoSize = true;
            this.lblCardRevisionCount.Location = new System.Drawing.Point(12, 31);
            this.lblCardRevisionCount.Name = "lblCardRevisionCount";
            this.lblCardRevisionCount.Size = new System.Drawing.Size(10, 13);
            this.lblCardRevisionCount.TabIndex = 2;
            this.lblCardRevisionCount.Text = "-";
            // 
            // lblCardProcurementCount
            // 
            this.lblCardProcurementCount.AutoSize = true;
            this.lblCardProcurementCount.Location = new System.Drawing.Point(14, 31);
            this.lblCardProcurementCount.Name = "lblCardProcurementCount";
            this.lblCardProcurementCount.Size = new System.Drawing.Size(10, 13);
            this.lblCardProcurementCount.TabIndex = 3;
            this.lblCardProcurementCount.Text = "-";
            // 
            // lblCardFulfilledCount
            // 
            this.lblCardFulfilledCount.AutoSize = true;
            this.lblCardFulfilledCount.Location = new System.Drawing.Point(12, 31);
            this.lblCardFulfilledCount.Name = "lblCardFulfilledCount";
            this.lblCardFulfilledCount.Size = new System.Drawing.Size(10, 13);
            this.lblCardFulfilledCount.TabIndex = 4;
            this.lblCardFulfilledCount.Text = "-";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.txtSearch);
            this.panel1.Controls.Add(this.cboStatusFilter);
            this.panel1.Controls.Add(this.dgvRequisitions);
            this.panel1.Location = new System.Drawing.Point(175, 164);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(426, 190);
            this.panel1.TabIndex = 5;
            // 
            // dgvRequisitions
            // 
            this.dgvRequisitions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRequisitions.Location = new System.Drawing.Point(18, 44);
            this.dgvRequisitions.Name = "dgvRequisitions";
            this.dgvRequisitions.Size = new System.Drawing.Size(392, 124);
            this.dgvRequisitions.TabIndex = 0;
            // 
            // cboStatusFilter
            // 
            this.cboStatusFilter.FormattingEnabled = true;
            this.cboStatusFilter.Location = new System.Drawing.Point(17, 17);
            this.cboStatusFilter.Name = "cboStatusFilter";
            this.cboStatusFilter.Size = new System.Drawing.Size(66, 21);
            this.cboStatusFilter.TabIndex = 1;
            this.cboStatusFilter.Text = "All";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(89, 17);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(100, 20);
            this.txtSearch.TabIndex = 2;
            // 
            // RequisitionDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlCardFulfilled);
            this.Controls.Add(this.pnlCardProcurement);
            this.Controls.Add(this.pnlCardRevision);
            this.Controls.Add(this.pnlCardPending);
            this.Controls.Add(this.lblDashboardTitle);
            this.Controls.Add(this.panelSidebar);
            this.Name = "RequisitionDashboard";
            this.Text = "Requisition";
            this.pnlCardPending.ResumeLayout(false);
            this.pnlCardPending.PerformLayout();
            this.pnlCardFulfilled.ResumeLayout(false);
            this.pnlCardFulfilled.PerformLayout();
            this.pnlCardRevision.ResumeLayout(false);
            this.pnlCardRevision.PerformLayout();
            this.pnlCardProcurement.ResumeLayout(false);
            this.pnlCardProcurement.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequisitions)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Label lblDashboardTitle;
        private System.Windows.Forms.Panel pnlCardPending;
        private System.Windows.Forms.Panel pnlCardFulfilled;
        private System.Windows.Forms.Panel pnlCardRevision;
        private System.Windows.Forms.Panel pnlCardProcurement;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblCardPendingCount;
        private System.Windows.Forms.Label lblCardFulfilledCount;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblCardRevisionCount;
        private System.Windows.Forms.Label lblCardProcurementCount;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cboStatusFilter;
        private System.Windows.Forms.DataGridView dgvRequisitions;
    }
}