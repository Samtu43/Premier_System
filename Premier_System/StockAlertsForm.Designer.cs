namespace Premier_System
{
    partial class StockAlertsForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearchItems = new System.Windows.Forms.TextBox();
            this.cboAlertStatus = new System.Windows.Forms.ComboBox();
            this.dgvStockAlerts = new System.Windows.Forms.DataGridView();
            this.lblAlertsEmpty = new System.Windows.Forms.Label();
            this.lblSelectedCount = new System.Windows.Forms.Label();
            this.lblSelectionHint = new System.Windows.Forms.Label();
            this.btnClose = new Premier_System.PremierButton();
            this.btnRequestReplenishment = new Premier_System.PremierButton();
            this.colSelect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colAlertItemId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAlertItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAlertAvailable = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAlertUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAlertReorderPoint = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAlertStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReplenishmentStatus = new System.Windows.Forms.DataGridViewLinkColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStockAlerts)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(28, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(800, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Stock alerts";
            this.lblTitle.UseMnemonic = false;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.Location = new System.Drawing.Point(30, 68);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(850, 28);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Review low-stock items and select those you want to replenish.";
            this.lblSubtitle.UseMnemonic = false;
            // 
            // lblSearch
            // 
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSearch.Location = new System.Drawing.Point(30, 118);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(540, 24);
            this.lblSearch.TabIndex = 2;
            this.lblSearch.Text = "Search items";
            this.lblSearch.UseMnemonic = false;
            // 
            // txtSearchItems
            // 
            this.txtSearchItems.AccessibleName = "Search stock alerts";
            this.txtSearchItems.Location = new System.Drawing.Point(28, 148);
            this.txtSearchItems.Name = "txtSearchItems";
            this.txtSearchItems.Size = new System.Drawing.Size(590, 25);
            this.txtSearchItems.TabIndex = 3;
            // 
            // cboAlertStatus
            // 
            this.cboAlertStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAlertStatus.Items.AddRange(new object[] {
            "All alert types",
            "Out of stock",
            "Low stock"});
            this.cboAlertStatus.Location = new System.Drawing.Point(636, 148);
            this.cboAlertStatus.Name = "cboAlertStatus";
            this.cboAlertStatus.Size = new System.Drawing.Size(256, 25);
            this.cboAlertStatus.TabIndex = 4;
            // 
            // dgvStockAlerts
            // 
            this.dgvStockAlerts.AllowUserToAddRows = false;
            this.dgvStockAlerts.AllowUserToDeleteRows = false;
            this.dgvStockAlerts.AllowUserToResizeRows = false;
            this.dgvStockAlerts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStockAlerts.BackgroundColor = System.Drawing.Color.White;
            this.dgvStockAlerts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(239, 246, 252);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.dgvStockAlerts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvStockAlerts.ColumnHeadersHeight = 40;
            this.dgvStockAlerts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSelect,
            this.colAlertItemId,
            this.colAlertItem,
            this.colAlertAvailable,
            this.colAlertUnit,
            this.colAlertReorderPoint,
            this.colAlertStatus,
            this.colReplenishmentStatus});
            this.dgvStockAlerts.EnableHeadersVisualStyles = false;
            this.dgvStockAlerts.Location = new System.Drawing.Point(28, 202);
            this.dgvStockAlerts.Name = "dgvStockAlerts";
            this.dgvStockAlerts.RowHeadersVisible = false;
            this.dgvStockAlerts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStockAlerts.Size = new System.Drawing.Size(864, 245);
            this.dgvStockAlerts.TabIndex = 5;
            this.dgvStockAlerts.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStockAlerts_CellContentClick);
            this.dgvStockAlerts.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStockAlerts_CellValueChanged);
            this.dgvStockAlerts.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvStockAlerts_CurrentCellDirtyStateChanged);
            // 
            // lblAlertsEmpty
            // 
            this.lblAlertsEmpty.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAlertsEmpty.Location = new System.Drawing.Point(48, 300);
            this.lblAlertsEmpty.Name = "lblAlertsEmpty";
            this.lblAlertsEmpty.Size = new System.Drawing.Size(824, 60);
            this.lblAlertsEmpty.TabIndex = 6;
            this.lblAlertsEmpty.Text = "No stock alerts loaded. Items will appear here when connected.";
            this.lblAlertsEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblAlertsEmpty.UseMnemonic = false;
            // 
            // lblSelectedCount
            // 
            this.lblSelectedCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSelectedCount.Location = new System.Drawing.Point(30, 465);
            this.lblSelectedCount.Name = "lblSelectedCount";
            this.lblSelectedCount.Size = new System.Drawing.Size(570, 28);
            this.lblSelectedCount.TabIndex = 7;
            this.lblSelectedCount.Text = "0 items selected";
            this.lblSelectedCount.UseMnemonic = false;
            // 
            // lblSelectionHint
            // 
            this.lblSelectionHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSelectionHint.Location = new System.Drawing.Point(30, 502);
            this.lblSelectionHint.Name = "lblSelectionHint";
            this.lblSelectionHint.Size = new System.Drawing.Size(860, 28);
            this.lblSelectionHint.TabIndex = 8;
            this.lblSelectionHint.Text = "View existing requests before submitting another replenishment request.";
            this.lblSelectionHint.UseMnemonic = false;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnClose.Location = new System.Drawing.Point(514, 560);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(120, 42);
            this.btnClose.TabIndex = 9;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            // 
            // btnRequestReplenishment
            // 
            this.btnRequestReplenishment.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnRequestReplenishment.FlatAppearance.BorderSize = 0;
            this.btnRequestReplenishment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRequestReplenishment.ForeColor = System.Drawing.Color.White;
            this.btnRequestReplenishment.Location = new System.Drawing.Point(650, 560);
            this.btnRequestReplenishment.Name = "btnRequestReplenishment";
            this.btnRequestReplenishment.Size = new System.Drawing.Size(242, 42);
            this.btnRequestReplenishment.TabIndex = 10;
            this.btnRequestReplenishment.Text = "Request Replenishment";
            this.btnRequestReplenishment.UseVisualStyleBackColor = false;
            this.btnRequestReplenishment.Click += new System.EventHandler(this.btnRequestReplenishment_Click);
            // 
            // colSelect
            // 
            this.colSelect.FillWeight = 45F;
            this.colSelect.HeaderText = "SELECT";
            this.colSelect.Name = "colSelect";
            // 
            // colAlertItemId
            // 
            this.colAlertItemId.HeaderText = "ITEM ID";
            this.colAlertItemId.Name = "colAlertItemId";
            this.colAlertItemId.Visible = false;
            // 
            // colAlertItem
            // 
            this.colAlertItem.FillWeight = 230F;
            this.colAlertItem.HeaderText = "ITEM";
            this.colAlertItem.Name = "colAlertItem";
            this.colAlertItem.ReadOnly = true;
            this.colAlertItem.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colAlertAvailable
            // 
            this.colAlertAvailable.FillWeight = 90F;
            this.colAlertAvailable.HeaderText = "AVAILABLE";
            this.colAlertAvailable.Name = "colAlertAvailable";
            this.colAlertAvailable.ReadOnly = true;
            this.colAlertAvailable.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colAlertUnit
            // 
            this.colAlertUnit.FillWeight = 80F;
            this.colAlertUnit.HeaderText = "UNIT";
            this.colAlertUnit.Name = "colAlertUnit";
            this.colAlertUnit.ReadOnly = true;
            this.colAlertUnit.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colAlertReorderPoint
            // 
            this.colAlertReorderPoint.FillWeight = 110F;
            this.colAlertReorderPoint.HeaderText = "REORDER POINT";
            this.colAlertReorderPoint.Name = "colAlertReorderPoint";
            this.colAlertReorderPoint.ReadOnly = true;
            this.colAlertReorderPoint.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colAlertStatus
            // 
            this.colAlertStatus.FillWeight = 145F;
            this.colAlertStatus.HeaderText = "STOCK STATUS";
            this.colAlertStatus.Name = "colAlertStatus";
            this.colAlertStatus.ReadOnly = true;
            this.colAlertStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // StockAlertsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.CancelButton = this.btnClose;
            this.colReplenishmentStatus.Name = "colReplenishmentStatus";
            this.colReplenishmentStatus.HeaderText = "REPLENISHMENT";
            this.colReplenishmentStatus.TrackVisitedState = false;
            this.colReplenishmentStatus.ReadOnly = true;
            this.colReplenishmentStatus.MinimumWidth = 150;
            this.colReplenishmentStatus.FillWeight = 170F;
            this.colReplenishmentStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colAlertItem.MinimumWidth = 180;
            this.colAlertStatus.MinimumWidth = 130;
            this.colAlertAvailable.MinimumWidth = 80;
            this.colAlertUnit.MinimumWidth = 60;
            this.colAlertReorderPoint.MinimumWidth = 115;
            this.dgvStockAlerts.ShowCellToolTips = true;
            this.ClientSize = new System.Drawing.Size(920, 630);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.txtSearchItems);
            this.Controls.Add(this.cboAlertStatus);
            this.Controls.Add(this.dgvStockAlerts);
            this.Controls.Add(this.lblAlertsEmpty);
            this.Controls.Add(this.lblSelectedCount);
            this.Controls.Add(this.lblSelectionHint);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnRequestReplenishment);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "StockAlertsForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = this.lblTitle.Text;
            this.Load += new System.EventHandler(this.StockAlertsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStockAlerts)).EndInit();
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
this.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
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
this.txtSearchItems.BackColor = System.Drawing.Color.White;
this.txtSearchItems.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.cboAlertStatus.BackColor = System.Drawing.Color.White;
this.cboAlertStatus.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.dgvStockAlerts.EnableHeadersVisualStyles = false;
this.dgvStockAlerts.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(239, 246, 252);
this.dgvStockAlerts.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.dgvStockAlerts.DefaultCellStyle.BackColor = System.Drawing.Color.White;
this.dgvStockAlerts.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.dgvStockAlerts.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.dgvStockAlerts.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.dgvStockAlerts.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
this.dgvStockAlerts.GridColor = System.Drawing.Color.FromArgb(199, 224, 244);
                        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(88, 101, 121);
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.txtSearchItems.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvStockAlerts.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvStockAlerts.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvStockAlerts.RowTemplate.Height = 34;
            this.lblAlertsEmpty.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblSelectedCount.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblSelectionHint.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblSelectionHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSelectionHint.ForeColor = System.Drawing.Color.FromArgb(88, 101, 121);
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);

            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearchItems;
        private System.Windows.Forms.ComboBox cboAlertStatus;
        private System.Windows.Forms.DataGridView dgvStockAlerts;
        private System.Windows.Forms.Label lblAlertsEmpty;
        private System.Windows.Forms.Label lblSelectedCount;
        private System.Windows.Forms.Label lblSelectionHint;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnRequestReplenishment;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colSelect;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAlertItemId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAlertItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAlertAvailable;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAlertUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAlertReorderPoint;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAlertStatus;
        private System.Windows.Forms.DataGridViewLinkColumn colReplenishmentStatus;
    }
}
