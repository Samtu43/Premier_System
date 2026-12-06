namespace Premier_System
{
    partial class PurchasingControl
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblWorkspace = new System.Windows.Forms.Label();
            this.btnPurchaseRequest = new Premier_System.PremierButton();
            this.btnPurchaseOrders = new Premier_System.PremierButton();
            this.btnSupplierQuotations = new Premier_System.PremierButton();
            this.btnSupplier = new Premier_System.PremierButton();
            this.pnlWorkspace = new System.Windows.Forms.Panel();
            this.lblSectionTitle = new System.Windows.Forms.Label();
            this.lblSectionDescription = new System.Windows.Forms.Label();
            this.btnAddRecord = new Premier_System.PremierButton();
            this.pnlSearchBox = new System.Windows.Forms.Panel();
            this.txtSearchRecords = new System.Windows.Forms.TextBox();
            this.pnlStatusFilter = new System.Windows.Forms.Panel();
            this.cboStatusFilter = new System.Windows.Forms.ComboBox();
            this.dgvRecords = new System.Windows.Forms.DataGridView();
            this.pnlWorkspace.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecords)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTitle.Location = new System.Drawing.Point(28, 24);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(158, 29);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Purchasing";
            //
            // lblWorkspace
            //
            this.lblWorkspace.AutoSize = true;
            this.lblWorkspace.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblWorkspace.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblWorkspace.Location = new System.Drawing.Point(28, 66);
            this.lblWorkspace.Name = "lblWorkspace";
            this.lblWorkspace.Size = new System.Drawing.Size(164, 17);
            this.lblWorkspace.TabIndex = 1;
            this.lblWorkspace.Text = "PREMIER WORKSPACE";
            //
            // btnPurchaseRequest
            //
            this.btnPurchaseRequest.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
            this.btnPurchaseRequest.FlatAppearance.BorderSize = 0;
            this.btnPurchaseRequest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPurchaseRequest.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnPurchaseRequest.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnPurchaseRequest.Location = new System.Drawing.Point(28, 96);
            this.btnPurchaseRequest.Name = "btnPurchaseRequest";
            this.btnPurchaseRequest.Size = new System.Drawing.Size(128, 42);
            this.btnPurchaseRequest.TabIndex = 2;
            this.btnPurchaseRequest.Text = "Purchase Request";
            this.btnPurchaseRequest.UseVisualStyleBackColor = false;
            this.btnPurchaseRequest.Click += new System.EventHandler(this.btnPurchaseRequest_Click);
            //
            // btnPurchaseOrders
            //
            this.btnPurchaseOrders.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
            this.btnPurchaseOrders.FlatAppearance.BorderSize = 0;
            this.btnPurchaseOrders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPurchaseOrders.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnPurchaseOrders.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnPurchaseOrders.Location = new System.Drawing.Point(164, 96);
            this.btnPurchaseOrders.Name = "btnPurchaseOrders";
            this.btnPurchaseOrders.Size = new System.Drawing.Size(118, 42);
            this.btnPurchaseOrders.TabIndex = 3;
            this.btnPurchaseOrders.Text = "Purchase Orders";
            this.btnPurchaseOrders.UseVisualStyleBackColor = false;
            this.btnPurchaseOrders.Click += new System.EventHandler(this.btnPurchaseOrders_Click);
            //
            // btnSupplierQuotations
            //
            this.btnSupplierQuotations.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
            this.btnSupplierQuotations.FlatAppearance.BorderSize = 0;
            this.btnSupplierQuotations.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupplierQuotations.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnSupplierQuotations.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnSupplierQuotations.Location = new System.Drawing.Point(290, 96);
            this.btnSupplierQuotations.Name = "btnSupplierQuotations";
            this.btnSupplierQuotations.Size = new System.Drawing.Size(154, 42);
            this.btnSupplierQuotations.TabIndex = 4;
            this.btnSupplierQuotations.Text = "Supplier Quotations";
            this.btnSupplierQuotations.UseVisualStyleBackColor = false;
            this.btnSupplierQuotations.Click += new System.EventHandler(this.btnSupplierQuotations_Click);
            //
            // btnSupplier
            //
            this.btnSupplier.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
            this.btnSupplier.FlatAppearance.BorderSize = 0;
            this.btnSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupplier.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnSupplier.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnSupplier.Location = new System.Drawing.Point(452, 96);
            this.btnSupplier.Name = "btnSupplier";
            this.btnSupplier.Size = new System.Drawing.Size(96, 42);
            this.btnSupplier.TabIndex = 5;
            this.btnSupplier.Text = "Supplier";
            this.btnSupplier.UseVisualStyleBackColor = false;
            this.btnSupplier.Click += new System.EventHandler(this.btnSupplier_Click);
            //
            // pnlWorkspace
            //
            this.pnlWorkspace.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlWorkspace.BackColor = System.Drawing.Color.White;
            this.pnlWorkspace.Padding = new System.Windows.Forms.Padding(16, 70, 16, 16);
            this.pnlWorkspace.Controls.Add(this.dgvRecords);
            this.pnlWorkspace.Controls.Add(this.lblSectionDescription);
            this.pnlWorkspace.Controls.Add(this.lblSectionTitle);
            this.pnlWorkspace.Controls.Add(this.pnlSearchBox);
            this.pnlWorkspace.Controls.Add(this.pnlStatusFilter);
            this.pnlWorkspace.SizeChanged += new System.EventHandler(this.pnlWorkspace_SizeChanged);
            this.pnlWorkspace.Location = new System.Drawing.Point(28, 158);
            this.pnlWorkspace.Name = "pnlWorkspace";
            this.pnlWorkspace.Size = new System.Drawing.Size(534, 260);
            this.pnlWorkspace.TabIndex = 6;
            //
            // lblSectionTitle
            //
            this.lblSectionTitle.AutoSize = true;
            this.lblSectionTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold);
            this.lblSectionTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblSectionTitle.Location = new System.Drawing.Point(16, 40);
            this.lblSectionTitle.Name = "lblSectionTitle";
            this.lblSectionTitle.Size = new System.Drawing.Size(141, 22);
            this.lblSectionTitle.TabIndex = 0;
            this.lblSectionTitle.Text = "Purchase Orders";
            //
            // btnAddRecord
            //
            this.btnAddRecord.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddRecord.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnAddRecord.FlatAppearance.BorderSize = 0;
            this.btnAddRecord.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnAddRecord.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnAddRecord.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnAddRecord.ForeColor = System.Drawing.Color.White;
            this.btnAddRecord.Location = new System.Drawing.Point(396, 58);
            this.btnAddRecord.Name = "btnAddRecord";
            this.btnAddRecord.Size = new System.Drawing.Size(166, 32);
            this.btnAddRecord.TabIndex = 3;
            this.btnAddRecord.Text = "+ Purchase Order";
            this.btnAddRecord.UseVisualStyleBackColor = false;
            this.btnAddRecord.Click += new System.EventHandler(this.btnAddRecord_Click);
            //
            // txtSearchRecords
            //
            this.txtSearchRecords.AccessibleName = "Search by purchase or requisition number, requester, or supplier";
            this.txtSearchRecords.BackColor = System.Drawing.Color.White;
            this.txtSearchRecords.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearchRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F);
            this.txtSearchRecords.Location = new System.Drawing.Point(26, 5);
            this.txtSearchRecords.Name = "txtSearchRecords";
            this.txtSearchRecords.Size = new System.Drawing.Size(224, 17);
            this.txtSearchRecords.TabIndex = 4;
            this.txtSearchRecords.Visible = false;
            //
            // pnlSearchBox
            //
            this.pnlSearchBox.BackColor = System.Drawing.Color.White;
            this.pnlSearchBox.Controls.Add(this.txtSearchRecords);
            this.pnlSearchBox.Location = new System.Drawing.Point(110, 34);
            this.pnlSearchBox.Name = "pnlSearchBox";
            this.pnlSearchBox.Size = new System.Drawing.Size(260, 32);
            this.pnlSearchBox.TabIndex = 4;
            this.pnlSearchBox.Visible = false;
            this.pnlSearchBox.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlSearchBox_Paint);
            //
            // cboStatusFilter
            //
            this.cboStatusFilter.AccessibleName = "Filter records by status";
            this.cboStatusFilter.BackColor = System.Drawing.Color.FromArgb(243, 245, 249);
            this.cboStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatusFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboStatusFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F);
            this.cboStatusFilter.Location = new System.Drawing.Point(3, 2);
            this.cboStatusFilter.Name = "cboStatusFilter";
            this.cboStatusFilter.Size = new System.Drawing.Size(106, 21);
            this.cboStatusFilter.TabIndex = 5;
            this.cboStatusFilter.Visible = false;
            //
            // pnlStatusFilter
            //
            this.pnlStatusFilter.BackColor = System.Drawing.Color.FromArgb(243, 245, 249);
            this.pnlStatusFilter.Controls.Add(this.cboStatusFilter);
            this.pnlStatusFilter.Location = new System.Drawing.Point(398, 34);
            this.pnlStatusFilter.Name = "pnlStatusFilter";
            this.pnlStatusFilter.Size = new System.Drawing.Size(112, 32);
            this.pnlStatusFilter.TabIndex = 5;
            this.pnlStatusFilter.Visible = false;
            this.pnlStatusFilter.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlStatusFilter_Paint);
            // lblSectionDescription
            //
            this.lblSectionDescription.AutoSize = true;
            this.lblSectionDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F);
            this.lblSectionDescription.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblSectionDescription.Location = new System.Drawing.Point(17, 68);
            this.lblSectionDescription.Name = "lblSectionDescription";
            this.lblSectionDescription.Size = new System.Drawing.Size(254, 15);
            this.lblSectionDescription.TabIndex = 1;
            this.lblSectionDescription.Text = "Review and track purchase orders.";
            //
            // dgvRecords
            //
            this.dgvRecords.AllowUserToAddRows = false;
            this.dgvRecords.AllowUserToDeleteRows = false;
            this.dgvRecords.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRecords.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecords.BackgroundColor = System.Drawing.Color.White;
            this.dgvRecords.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRecords.ColumnHeadersHeight = 34;
            this.dgvRecords.EnableHeadersVisualStyles = false;
            this.dgvRecords.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(239, 246, 252);
            this.dgvRecords.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.dgvRecords.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.dgvRecords.DefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F);
            this.dgvRecords.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(222, 236, 249);
            this.dgvRecords.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.dgvRecords.Location = new System.Drawing.Point(16, 70);
            this.dgvRecords.MultiSelect = false;
            this.dgvRecords.Name = "dgvRecords";
            this.dgvRecords.ReadOnly = true;
            this.dgvRecords.RowHeadersVisible = false;
            this.dgvRecords.RowTemplate.Height = 44;
            this.dgvRecords.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecords.Size = new System.Drawing.Size(502, 174);
            this.dgvRecords.TabIndex = 2;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.Controls.Add(this.btnSupplier);
            this.Controls.Add(this.btnSupplierQuotations);
            this.Controls.Add(this.btnPurchaseOrders);
            this.Controls.Add(this.btnPurchaseRequest);
            this.Controls.Add(this.lblWorkspace);
            this.Controls.Add(this.btnAddRecord);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlWorkspace);
            this.Name = "PurchasingControl";
            this.Size = new System.Drawing.Size(590, 435);
            this.pnlWorkspace.ResumeLayout(false);
            this.pnlWorkspace.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecords)).EndInit();
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
this.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.btnPurchaseRequest.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.btnPurchaseRequest.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.btnPurchaseRequest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnPurchaseRequest.UseVisualStyleBackColor = false;
this.btnPurchaseRequest.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnPurchaseRequest.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnPurchaseRequest.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnPurchaseOrders.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.btnPurchaseOrders.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.btnPurchaseOrders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnPurchaseOrders.UseVisualStyleBackColor = false;
this.btnPurchaseOrders.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnPurchaseOrders.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnPurchaseOrders.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnSupplierQuotations.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.btnSupplierQuotations.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.btnSupplierQuotations.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnSupplierQuotations.UseVisualStyleBackColor = false;
this.btnSupplierQuotations.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnSupplierQuotations.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnSupplierQuotations.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnSupplier.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.btnSupplier.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.btnSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnSupplier.UseVisualStyleBackColor = false;
this.btnSupplier.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnSupplier.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnSupplier.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnAddRecord.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnAddRecord.ForeColor = System.Drawing.Color.White;
this.btnAddRecord.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnAddRecord.UseVisualStyleBackColor = false;
this.btnAddRecord.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnAddRecord.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnAddRecord.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.dgvRecords.EnableHeadersVisualStyles = false;
this.dgvRecords.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(239, 246, 252);
this.dgvRecords.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.dgvRecords.DefaultCellStyle.BackColor = System.Drawing.Color.White;
this.dgvRecords.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.dgvRecords.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.dgvRecords.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.dgvRecords.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
this.dgvRecords.GridColor = System.Drawing.Color.FromArgb(199, 224, 244);
                        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblWorkspace.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.pnlWorkspace.BackColor = System.Drawing.Color.White;
            this.lblSectionTitle.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblSectionTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSectionDescription.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.dgvRecords.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvRecords.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvRecords.RowTemplate.Height = 34;
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblWorkspace;
        private System.Windows.Forms.Button btnPurchaseRequest;
        private System.Windows.Forms.Button btnPurchaseOrders;
        private System.Windows.Forms.Button btnSupplierQuotations;
        private System.Windows.Forms.Button btnSupplier;
        private System.Windows.Forms.Panel pnlWorkspace;
        private System.Windows.Forms.Label lblSectionTitle;
        private System.Windows.Forms.Label lblSectionDescription;
        private System.Windows.Forms.Button btnAddRecord;
        private System.Windows.Forms.Panel pnlSearchBox;
        private System.Windows.Forms.TextBox txtSearchRecords;
        private System.Windows.Forms.Panel pnlStatusFilter;
        private System.Windows.Forms.ComboBox cboStatusFilter;
        private System.Windows.Forms.DataGridView dgvRecords;
    }
}
