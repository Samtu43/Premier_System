namespace Premier_System
{
    partial class RecentActivityForm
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
            this.pnlFilters = new System.Windows.Forms.Panel();
            this.lblSearchCaption = new System.Windows.Forms.Label();
            this.txtSearchActivity = new System.Windows.Forms.TextBox();
            this.lblTypeCaption = new System.Windows.Forms.Label();
            this.cboActivityType = new System.Windows.Forms.ComboBox();
            this.btnClearFilters = new Premier_System.PremierButton();
            this.lblRangeCaption = new System.Windows.Forms.Label();
            this.cboDateRange = new System.Windows.Forms.ComboBox();
            this.lblFromCaption = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblToCaption = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.pnlActivityTable = new System.Windows.Forms.Panel();
            this.dgvActivity = new System.Windows.Forms.DataGridView();
            this.lblActivityEmpty = new System.Windows.Forms.Label();
            this.lblLegend = new System.Windows.Forms.Label();
            this.lblActivityCount = new System.Windows.Forms.Label();
            this.btnClose = new Premier_System.PremierButton();
            this.colActivityDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActivityType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActivityItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActivityQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActivityUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActivityReference = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActivityUser = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActivityRemarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActivity)).BeginInit();
            this.pnlFilters.SuspendLayout();
            this.pnlActivityTable.SuspendLayout();
            this.SuspendLayout();
            // lblTitle
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Location = new System.Drawing.Point(28, 22);
            this.lblTitle.Size = new System.Drawing.Size(600, 42);
            // lblSubtitle
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Location = new System.Drawing.Point(30, 70);
            this.lblSubtitle.Size = new System.Drawing.Size(900, 28);
            this.lblSubtitle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // pnlFilters
            this.pnlFilters.Name = "pnlFilters";
            this.pnlFilters.Location = new System.Drawing.Point(28, 114);
            this.pnlFilters.Size = new System.Drawing.Size(1064, 178);
            this.pnlFilters.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlFilters.BackColor = System.Drawing.Color.White;
            // lblSearchCaption
            this.lblSearchCaption.Name = "lblSearchCaption";
            this.lblSearchCaption.Location = new System.Drawing.Point(18, 14);
            this.lblSearchCaption.Size = new System.Drawing.Size(360, 22);
            // txtSearchActivity
            this.txtSearchActivity.Name = "txtSearchActivity";
            this.txtSearchActivity.Location = new System.Drawing.Point(18, 40);
            this.txtSearchActivity.Size = new System.Drawing.Size(600, 28);
            this.txtSearchActivity.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // lblTypeCaption
            this.lblTypeCaption.Name = "lblTypeCaption";
            this.lblTypeCaption.Location = new System.Drawing.Point(636, 14);
            this.lblTypeCaption.Size = new System.Drawing.Size(260, 22);
            // cboActivityType
            this.cboActivityType.Name = "cboActivityType";
            this.cboActivityType.Location = new System.Drawing.Point(636, 40);
            this.cboActivityType.Size = new System.Drawing.Size(286, 28);
            this.cboActivityType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // btnClearFilters
            this.btnClearFilters.Name = "btnClearFilters";
            this.btnClearFilters.Location = new System.Drawing.Point(936, 38);
            this.btnClearFilters.Size = new System.Drawing.Size(110, 34);
            this.btnClearFilters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearFilters.FlatAppearance.BorderSize = 0;
            this.btnClearFilters.BackColor = System.Drawing.Color.FromArgb(43, 53, 61);
            this.btnClearFilters.ForeColor = System.Drawing.Color.White;
            this.btnClearFilters.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearFilters.Click += new System.EventHandler(this.btnClearFilters_Click);
            // lblRangeCaption
            this.lblRangeCaption.Name = "lblRangeCaption";
            this.lblRangeCaption.Location = new System.Drawing.Point(18, 91);
            this.lblRangeCaption.Size = new System.Drawing.Size(200, 22);
            // cboDateRange
            this.cboDateRange.Name = "cboDateRange";
            this.cboDateRange.Location = new System.Drawing.Point(18, 117);
            this.cboDateRange.Size = new System.Drawing.Size(280, 28);
            this.cboDateRange.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // lblFromCaption
            this.lblFromCaption.Name = "lblFromCaption";
            this.lblFromCaption.Location = new System.Drawing.Point(316, 91);
            this.lblFromCaption.Size = new System.Drawing.Size(160, 22);
            // dtpFrom
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Location = new System.Drawing.Point(316, 117);
            this.dtpFrom.Size = new System.Drawing.Size(190, 28);
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Enabled = false;
            // lblToCaption
            this.lblToCaption.Name = "lblToCaption";
            this.lblToCaption.Location = new System.Drawing.Point(524, 91);
            this.lblToCaption.Size = new System.Drawing.Size(160, 22);
            // dtpTo
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Location = new System.Drawing.Point(524, 117);
            this.dtpTo.Size = new System.Drawing.Size(190, 28);
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Enabled = false;
            // pnlActivityTable
            this.pnlActivityTable.Name = "pnlActivityTable";
            this.pnlActivityTable.Location = new System.Drawing.Point(28, 310);
            this.pnlActivityTable.Size = new System.Drawing.Size(1064, 294);
            this.pnlActivityTable.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;
            this.pnlActivityTable.BackColor = System.Drawing.Color.White;
            // dgvActivity
            this.dgvActivity.Name = "dgvActivity";
            this.dgvActivity.Location = new System.Drawing.Point(0, 0);
            this.dgvActivity.Size = new System.Drawing.Size(1064, 294);
            // lblActivityEmpty
            this.lblActivityEmpty.Name = "lblActivityEmpty";
            this.lblActivityEmpty.Location = new System.Drawing.Point(24, 110);
            this.lblActivityEmpty.Size = new System.Drawing.Size(1016, 54);
            this.lblActivityEmpty.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // lblLegend
            this.lblLegend.Name = "lblLegend";
            this.lblLegend.Location = new System.Drawing.Point(30, 620);
            this.lblLegend.Size = new System.Drawing.Size(900, 24);
            this.lblLegend.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            // lblActivityCount
            this.lblActivityCount.Name = "lblActivityCount";
            this.lblActivityCount.Location = new System.Drawing.Point(30, 665);
            this.lblActivityCount.Size = new System.Drawing.Size(500, 26);
            this.lblActivityCount.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            // btnClose
            this.btnClose.Name = "btnClose";
            this.btnClose.Location = new System.Drawing.Point(962, 655);
            this.btnClose.Size = new System.Drawing.Size(130, 42);
            this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(43, 53, 61);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.lblTitle.Text = "Recent activity";
            this.lblSubtitle.Text = "Review stock received, items released, and stock adjustments.";
            this.lblSearchCaption.Text = "Search item, reference, or user";
            this.lblTypeCaption.Text = "Activity type";
            this.lblRangeCaption.Text = "Date range";
            this.lblFromCaption.Text = "From";
            this.lblToCaption.Text = "To";
            this.lblActivityEmpty.Text = "No inventory activity to display.";
            this.lblLegend.Text = "Received: stock added    |    Released: stock removed    |    Adjusted: stock corrected";
            this.lblActivityCount.Text = "0 activities";
            this.btnClose.Text = "Close";
            this.btnClearFilters.Text = "Clear";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(105, 116, 125);
            this.lblLegend.ForeColor = System.Drawing.Color.FromArgb(105, 116, 125);
            this.lblActivityEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblActivityEmpty.BackColor = System.Drawing.Color.White;
            this.cboActivityType.Items.AddRange(new object[] { "All activities", "Received", "Released", "Adjusted" });
            this.cboDateRange.Items.AddRange(new object[] { "All dates", "Today", "Last 7 days", "Last 30 days", "Custom range" });
            this.txtSearchActivity.TextChanged += new System.EventHandler(this.ActivityFilters_Changed);
            this.cboActivityType.SelectedIndexChanged += new System.EventHandler(this.ActivityFilters_Changed);
            this.cboDateRange.SelectedIndexChanged += new System.EventHandler(this.ActivityFilters_Changed);
            this.dtpFrom.ValueChanged += new System.EventHandler(this.ActivityFilters_Changed);
            this.dtpTo.ValueChanged += new System.EventHandler(this.ActivityFilters_Changed);
            this.dgvActivity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvActivity.ReadOnly = true;
            this.dgvActivity.AllowUserToAddRows = false;
            this.dgvActivity.AllowUserToDeleteRows = false;
            this.dgvActivity.AllowUserToResizeRows = false;
            this.dgvActivity.AutoGenerateColumns = false;
            this.dgvActivity.RowHeadersVisible = false;
            this.dgvActivity.BackgroundColor = System.Drawing.Color.White;
            this.dgvActivity.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvActivity.EnableHeadersVisualStyles = false;
            this.dgvActivity.ColumnHeadersHeight = 40;
            this.dgvActivity.RowTemplate.Height = 36;
            this.dgvActivity.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvActivity.MultiSelect = false;
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            headerStyle.BackColor = System.Drawing.Color.FromArgb(43, 83, 125);
            headerStyle.ForeColor = System.Drawing.Color.White;
            this.dgvActivity.ColumnHeadersDefaultCellStyle = headerStyle;
            this.colActivityDate.Name = "colActivityDate";
            this.colActivityDate.HeaderText = "DATE / TIME";
            this.colActivityDate.Width = 140;
            this.colActivityDate.ReadOnly = true;
            this.dgvActivity.Columns.Add(this.colActivityDate);
            this.colActivityType.Name = "colActivityType";
            this.colActivityType.HeaderText = "ACTIVITY";
            this.colActivityType.Width = 110;
            this.colActivityType.ReadOnly = true;
            this.dgvActivity.Columns.Add(this.colActivityType);
            this.colActivityItem.Name = "colActivityItem";
            this.colActivityItem.HeaderText = "ITEM";
            this.colActivityItem.Width = 190;
            this.colActivityItem.ReadOnly = true;
            this.dgvActivity.Columns.Add(this.colActivityItem);
            this.colActivityQuantity.Name = "colActivityQuantity";
            this.colActivityQuantity.HeaderText = "CHANGE";
            this.colActivityQuantity.Width = 80;
            this.colActivityQuantity.ReadOnly = true;
            this.dgvActivity.Columns.Add(this.colActivityQuantity);
            this.colActivityUnit.Name = "colActivityUnit";
            this.colActivityUnit.HeaderText = "UNIT";
            this.colActivityUnit.Width = 65;
            this.colActivityUnit.ReadOnly = true;
            this.dgvActivity.Columns.Add(this.colActivityUnit);
            this.colActivityReference.Name = "colActivityReference";
            this.colActivityReference.HeaderText = "REFERENCE";
            this.colActivityReference.Width = 135;
            this.colActivityReference.ReadOnly = true;
            this.dgvActivity.Columns.Add(this.colActivityReference);
            this.colActivityUser.Name = "colActivityUser";
            this.colActivityUser.HeaderText = "BY";
            this.colActivityUser.Width = 130;
            this.colActivityUser.ReadOnly = true;
            this.dgvActivity.Columns.Add(this.colActivityUser);
            this.colActivityRemarks.Name = "colActivityRemarks";
            this.colActivityRemarks.HeaderText = "REMARKS";
            this.colActivityRemarks.Width = 180;
            this.colActivityRemarks.ReadOnly = true;
            this.dgvActivity.Columns.Add(this.colActivityRemarks);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.pnlFilters);
            this.pnlFilters.Controls.Add(this.lblSearchCaption);
            this.pnlFilters.Controls.Add(this.txtSearchActivity);
            this.pnlFilters.Controls.Add(this.lblTypeCaption);
            this.pnlFilters.Controls.Add(this.cboActivityType);
            this.pnlFilters.Controls.Add(this.btnClearFilters);
            this.pnlFilters.Controls.Add(this.lblRangeCaption);
            this.pnlFilters.Controls.Add(this.cboDateRange);
            this.pnlFilters.Controls.Add(this.lblFromCaption);
            this.pnlFilters.Controls.Add(this.dtpFrom);
            this.pnlFilters.Controls.Add(this.lblToCaption);
            this.pnlFilters.Controls.Add(this.dtpTo);
            this.Controls.Add(this.pnlActivityTable);
            this.pnlActivityTable.Controls.Add(this.dgvActivity);
            this.pnlActivityTable.Controls.Add(this.lblActivityEmpty);
            this.Controls.Add(this.lblLegend);
            this.Controls.Add(this.lblActivityCount);
            this.Controls.Add(this.btnClose);
            this.lblActivityEmpty.BringToFront();
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CancelButton = this.btnClose;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.BackColor = System.Drawing.Color.FromArgb(251, 244, 238);
            this.ForeColor = System.Drawing.Color.FromArgb(43, 53, 61);
            this.ClientSize = new System.Drawing.Size(1120, 720);
            this.MinimumSize = new System.Drawing.Size(1136, 600);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ShowInTaskbar = false;
            this.MinimizeBox = false;
            this.Text = "Recent activity";
            this.Name = "RecentActivityForm";
            this.pnlFilters.ResumeLayout(false);
            this.pnlFilters.PerformLayout();
            this.pnlActivityTable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvActivity)).EndInit();
                        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(88, 101, 121);
            this.pnlFilters.BackColor = System.Drawing.Color.White;
            this.lblSearchCaption.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.txtSearchActivity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTypeCaption.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblRangeCaption.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblFromCaption.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblToCaption.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.pnlActivityTable.BackColor = System.Drawing.Color.White;
            this.dgvActivity.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvActivity.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvActivity.RowTemplate.Height = 34;
            this.lblActivityEmpty.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblLegend.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblActivityCount.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);

            this.ResumeLayout(false);
        }
        #endregion
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlFilters;
        private System.Windows.Forms.Label lblSearchCaption;
        private System.Windows.Forms.TextBox txtSearchActivity;
        private System.Windows.Forms.Label lblTypeCaption;
        private System.Windows.Forms.ComboBox cboActivityType;
        private System.Windows.Forms.Button btnClearFilters;
        private System.Windows.Forms.Label lblRangeCaption;
        private System.Windows.Forms.ComboBox cboDateRange;
        private System.Windows.Forms.Label lblFromCaption;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblToCaption;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Panel pnlActivityTable;
        private System.Windows.Forms.DataGridView dgvActivity;
        private System.Windows.Forms.Label lblActivityEmpty;
        private System.Windows.Forms.Label lblLegend;
        private System.Windows.Forms.Label lblActivityCount;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActivityDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActivityType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActivityItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActivityQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActivityUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActivityReference;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActivityUser;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActivityRemarks;
    }
}
