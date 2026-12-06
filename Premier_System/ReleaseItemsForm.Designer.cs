namespace Premier_System
{
    partial class ReleaseItemsForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlRequestList = new System.Windows.Forms.Panel();
            this.lblListTitle = new System.Windows.Forms.Label();
            this.lblListSubtitle = new System.Windows.Forms.Label();
            this.lblSearchCaption = new System.Windows.Forms.Label();
            this.txtSearchRequests = new System.Windows.Forms.TextBox();
            this.cboRequestStatus = new System.Windows.Forms.ComboBox();
            this.dgvRequests = new System.Windows.Forms.DataGridView();
            this.colRequestNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRequestor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDepartment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRequestStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblRequestsEmpty = new System.Windows.Forms.Label();
            this.lblRequestsHint = new System.Windows.Forms.Label();
            this.btnCloseList = new System.Windows.Forms.Button();
            this.pnlReleaseDetails = new System.Windows.Forms.Panel();
            this.btnBackToRequests = new System.Windows.Forms.Button();
            this.lblDetailsTitle = new System.Windows.Forms.Label();
            this.lblSelectedRequest = new System.Windows.Forms.Label();
            this.pnlRequestSummary = new System.Windows.Forms.Panel();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.lblRequestStatus = new System.Windows.Forms.Label();
            this.lblApprovedBy = new System.Windows.Forms.Label();
            this.lblPurpose = new System.Windows.Forms.Label();
            this.dgvReleaseItems = new System.Windows.Forms.DataGridView();
            this.colReleaseItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReleaseUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReleaseReserved = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReleaseIssueNow = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReleaseApproved = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReleaseShortage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblReleaseItemsEmpty = new System.Windows.Forms.Label();
            this.lblReleaseStatus = new System.Windows.Forms.Label();
            this.lblRemarks = new System.Windows.Forms.Label();
            this.txtReleaseRemarks = new System.Windows.Forms.TextBox();
            this.lblIssuedBy = new System.Windows.Forms.Label();
            this.lblReleaseResult = new System.Windows.Forms.Label();
            this.btnPrintIssuanceSlip = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnConfirmRelease = new System.Windows.Forms.Button();
            this.pnlRequestList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).BeginInit();
            this.pnlReleaseDetails.SuspendLayout();
            this.pnlRequestSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReleaseItems)).BeginInit();
            this.pnlQuantityEditor = new System.Windows.Forms.Panel();
this.lblQuantityItem = new System.Windows.Forms.Label();
this.lblQuantityCaption = new System.Windows.Forms.Label();
this.numItemQuantity = new System.Windows.Forms.NumericUpDown();
            this.btnSetQuantity = new System.Windows.Forms.Button();
this.SuspendLayout();
            // 
            // pnlRequestList
            // 
            this.pnlRequestList.Controls.Add(this.lblListTitle);
            this.pnlRequestList.Controls.Add(this.lblListSubtitle);
            this.pnlRequestList.Controls.Add(this.lblSearchCaption);
            this.pnlRequestList.Controls.Add(this.txtSearchRequests);
            this.pnlRequestList.Controls.Add(this.cboRequestStatus);
            this.pnlRequestList.Controls.Add(this.dgvRequests);
            this.pnlRequestList.Controls.Add(this.lblRequestsEmpty);
            this.pnlRequestList.Controls.Add(this.lblRequestsHint);
            this.pnlRequestList.Controls.Add(this.btnCloseList);
            this.pnlRequestList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRequestList.Location = new System.Drawing.Point(0, 0);
            this.pnlRequestList.Name = "pnlRequestList";
            this.pnlRequestList.Size = new System.Drawing.Size(940, 780);
            this.pnlRequestList.TabIndex = 0;
            // 
            // lblListTitle
            // 
            this.lblListTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblListTitle.Location = new System.Drawing.Point(28, 22);
            this.lblListTitle.Name = "lblListTitle";
            this.lblListTitle.Size = new System.Drawing.Size(870, 40);
            this.lblListTitle.TabIndex = 0;
            this.lblListTitle.Text = "Inventory requests";
            this.lblListTitle.UseMnemonic = false;
            // 
            // lblListSubtitle
            // 
            this.lblListSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblListSubtitle.Location = new System.Drawing.Point(30, 73);
            this.lblListSubtitle.Name = "lblListSubtitle";
            this.lblListSubtitle.Size = new System.Drawing.Size(870, 28);
            this.lblListSubtitle.TabIndex = 1;
            this.lblListSubtitle.Text = "Select a request to view its progress or release reserved items.";
            this.lblListSubtitle.UseMnemonic = false;
            // 
            // lblSearchCaption
            // 
            this.lblSearchCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSearchCaption.Location = new System.Drawing.Point(30, 122);
            this.lblSearchCaption.Name = "lblSearchCaption";
            this.lblSearchCaption.Size = new System.Drawing.Size(570, 24);
            this.lblSearchCaption.TabIndex = 2;
            this.lblSearchCaption.Text = "Search RF number or requestor";
            this.lblSearchCaption.UseMnemonic = false;
            // 
            // txtSearchRequests
            // 
            this.txtSearchRequests.Location = new System.Drawing.Point(28, 153);
            this.txtSearchRequests.Name = "txtSearchRequests";
            this.txtSearchRequests.Size = new System.Drawing.Size(610, 25);
            this.txtSearchRequests.TabIndex = 3;
            // 
            // cboRequestStatus
            // 
            this.cboRequestStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRequestStatus.Items.AddRange(new object[] {
            "All statuses",
            "Approved",
            "Reserved",
            "Partially Fulfilled",
            "For Procurement"});
            this.cboRequestStatus.Location = new System.Drawing.Point(654, 153);
            this.cboRequestStatus.Name = "cboRequestStatus";
            this.cboRequestStatus.Size = new System.Drawing.Size(258, 25);
            this.cboRequestStatus.TabIndex = 4;
            // 
            // dgvRequests
            // 
            this.dgvRequests.AllowUserToAddRows = false;
            this.dgvRequests.AllowUserToDeleteRows = false;
            this.dgvRequests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRequests.BackgroundColor = System.Drawing.Color.White;
            this.dgvRequests.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(239, 246, 252);
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.dgvRequests.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvRequests.ColumnHeadersHeight = 40;
            this.dgvRequests.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRequestNumber,
            this.colRequestor,
            this.colDepartment,
            this.colRequestStatus});
            this.dgvRequests.EnableHeadersVisualStyles = false;
            this.dgvRequests.Location = new System.Drawing.Point(28, 207);
            this.dgvRequests.MultiSelect = false;
            this.dgvRequests.Name = "dgvRequests";
            this.dgvRequests.ReadOnly = true;
            this.dgvRequests.RowHeadersVisible = false;
            this.dgvRequests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRequests.Size = new System.Drawing.Size(884, 410);
            this.dgvRequests.TabIndex = 5;
            this.dgvRequests.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRequests_CellClick);
            // 
            // colRequestNumber
            // 
            this.colRequestNumber.FillWeight = 140F;
            this.colRequestNumber.HeaderText = "RF NUMBER";
            this.colRequestNumber.Name = "colRequestNumber";
            this.colRequestNumber.ReadOnly = true;
            this.colRequestNumber.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colRequestor
            // 
            this.colRequestor.FillWeight = 180F;
            this.colRequestor.HeaderText = "REQUESTOR";
            this.colRequestor.Name = "colRequestor";
            this.colRequestor.ReadOnly = true;
            this.colRequestor.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colDepartment
            // 
            this.colDepartment.FillWeight = 160F;
            this.colDepartment.HeaderText = "DEPARTMENT";
            this.colDepartment.Name = "colDepartment";
            this.colDepartment.ReadOnly = true;
            this.colDepartment.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colRequestStatus
            // 
            this.colRequestStatus.FillWeight = 175F;
            this.colRequestStatus.HeaderText = "STATUS";
            this.colRequestStatus.Name = "colRequestStatus";
            this.colRequestStatus.ReadOnly = true;
            this.colRequestStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // lblRequestsEmpty
            // 
            this.lblRequestsEmpty.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRequestsEmpty.Location = new System.Drawing.Point(50, 361);
            this.lblRequestsEmpty.Name = "lblRequestsEmpty";
            this.lblRequestsEmpty.Size = new System.Drawing.Size(840, 60);
            this.lblRequestsEmpty.TabIndex = 6;
            this.lblRequestsEmpty.Text = "No active requests match your filters.";
            this.lblRequestsEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblRequestsEmpty.UseMnemonic = false;
            // 
            // lblRequestsHint
            // 
            this.lblRequestsHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRequestsHint.Location = new System.Drawing.Point(30, 637);
            this.lblRequestsHint.Name = "lblRequestsHint";
            this.lblRequestsHint.Size = new System.Drawing.Size(870, 32);
            this.lblRequestsHint.TabIndex = 7;
            this.lblRequestsHint.Text = "Ready requests allow release. Waiting requests show progress only.";
            this.lblRequestsHint.UseMnemonic = false;
            // 
            // btnCloseList
            // 
            this.btnCloseList.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
            this.btnCloseList.FlatAppearance.BorderSize = 0;
            this.btnCloseList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCloseList.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnCloseList.Location = new System.Drawing.Point(782, 704);
            this.btnCloseList.Name = "btnCloseList";
            this.btnCloseList.Size = new System.Drawing.Size(130, 40);
            this.btnCloseList.TabIndex = 8;
            this.btnCloseList.Text = "Close";
            this.btnCloseList.UseVisualStyleBackColor = false;
            this.btnCloseList.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pnlReleaseDetails
            // 
            this.pnlReleaseDetails.Controls.Add(this.btnBackToRequests);
            this.pnlReleaseDetails.Controls.Add(this.lblDetailsTitle);
            this.pnlReleaseDetails.Controls.Add(this.lblSelectedRequest);
            this.pnlReleaseDetails.Controls.Add(this.pnlRequestSummary);
            this.pnlReleaseDetails.Controls.Add(this.dgvReleaseItems);
            this.pnlReleaseDetails.Controls.Add(this.lblReleaseItemsEmpty);
            this.pnlReleaseDetails.Controls.Add(this.lblReleaseStatus);
            this.pnlReleaseDetails.Controls.Add(this.lblRemarks);
            this.pnlReleaseDetails.Controls.Add(this.txtReleaseRemarks);
            this.pnlReleaseDetails.Controls.Add(this.lblIssuedBy);
            this.pnlReleaseDetails.Controls.Add(this.lblReleaseResult);
            this.pnlReleaseDetails.Controls.Add(this.btnPrintIssuanceSlip);
            this.pnlReleaseDetails.Controls.Add(this.btnCancel);
            this.pnlReleaseDetails.Controls.Add(this.btnConfirmRelease);
            this.pnlReleaseDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReleaseDetails.Location = new System.Drawing.Point(0, 0);
            this.pnlReleaseDetails.Name = "pnlReleaseDetails";
            this.pnlReleaseDetails.Size = new System.Drawing.Size(940, 780);
            this.pnlReleaseDetails.TabIndex = 1;
            // 
            // btnBackToRequests
            // 
            this.btnBackToRequests.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
            this.btnBackToRequests.FlatAppearance.BorderSize = 0;
            this.btnBackToRequests.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackToRequests.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnBackToRequests.Location = new System.Drawing.Point(28, 20);
            this.btnBackToRequests.Name = "btnBackToRequests";
            this.btnBackToRequests.Size = new System.Drawing.Size(146, 40);
            this.btnBackToRequests.TabIndex = 0;
            this.btnBackToRequests.Text = "← Requests";
            this.btnBackToRequests.UseVisualStyleBackColor = false;
            this.btnBackToRequests.Click += new System.EventHandler(this.btnBackToRequests_Click);
            // 
            // lblDetailsTitle
            // 
            this.lblDetailsTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblDetailsTitle.Location = new System.Drawing.Point(196, 23);
            this.lblDetailsTitle.Name = "lblDetailsTitle";
            this.lblDetailsTitle.Size = new System.Drawing.Size(700, 40);
            this.lblDetailsTitle.TabIndex = 1;
            this.lblDetailsTitle.Text = "Release items";
            this.lblDetailsTitle.UseMnemonic = false;
            // 
            // lblSelectedRequest
            // 
            this.lblSelectedRequest.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblSelectedRequest.Location = new System.Drawing.Point(30, 84);
            this.lblSelectedRequest.Name = "lblSelectedRequest";
            this.lblSelectedRequest.Size = new System.Drawing.Size(870, 34);
            this.lblSelectedRequest.TabIndex = 2;
            this.lblSelectedRequest.Text = "RF number · Requestor";
            this.lblSelectedRequest.UseMnemonic = false;
            // 
            // pnlRequestSummary
            // 
            this.pnlRequestSummary.BackColor = System.Drawing.Color.White;
            this.pnlRequestSummary.Controls.Add(this.lblDepartment);
            this.pnlRequestSummary.Controls.Add(this.lblRequestStatus);
            this.pnlRequestSummary.Controls.Add(this.lblApprovedBy);
            this.pnlRequestSummary.Controls.Add(this.lblPurpose);
            this.pnlRequestSummary.Location = new System.Drawing.Point(28, 133);
            this.pnlRequestSummary.Name = "pnlRequestSummary";
            this.pnlRequestSummary.Size = new System.Drawing.Size(884, 104);
            this.pnlRequestSummary.TabIndex = 3;
            // 
            // lblDepartment
            // 
            this.lblDepartment.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDepartment.Location = new System.Drawing.Point(16, 14);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(425, 25);
            this.lblDepartment.TabIndex = 0;
            this.lblDepartment.Text = "Department: —";
            this.lblDepartment.UseMnemonic = false;
            // 
            // lblRequestStatus
            // 
            this.lblRequestStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRequestStatus.Location = new System.Drawing.Point(460, 14);
            this.lblRequestStatus.Name = "lblRequestStatus";
            this.lblRequestStatus.Size = new System.Drawing.Size(400, 25);
            this.lblRequestStatus.TabIndex = 1;
            this.lblRequestStatus.Text = "Status: —";
            this.lblRequestStatus.UseMnemonic = false;
            // 
            // lblApprovedBy
            // 
            this.lblApprovedBy.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblApprovedBy.Location = new System.Drawing.Point(16, 44);
            this.lblApprovedBy.Name = "lblApprovedBy";
            this.lblApprovedBy.Size = new System.Drawing.Size(840, 25);
            this.lblApprovedBy.TabIndex = 2;
            this.lblApprovedBy.Text = "Approved by: —";
            this.lblApprovedBy.UseMnemonic = false;
            // 
            // lblPurpose
            // 
            this.lblPurpose.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPurpose.Location = new System.Drawing.Point(16, 74);
            this.lblPurpose.Name = "lblPurpose";
            this.lblPurpose.Size = new System.Drawing.Size(840, 25);
            this.lblPurpose.TabIndex = 3;
            this.lblPurpose.Text = "Purpose: —";
            this.lblPurpose.UseMnemonic = false;
            // 
            // dgvReleaseItems
            // 
            this.dgvReleaseItems.AllowUserToAddRows = false;
            this.dgvReleaseItems.AllowUserToDeleteRows = false;
            this.dgvReleaseItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReleaseItems.BackgroundColor = System.Drawing.Color.White;
            this.dgvReleaseItems.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(239, 246, 252);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.dgvReleaseItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvReleaseItems.ColumnHeadersHeight = 40;
            this.dgvReleaseItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colReleaseItem,
            this.colReleaseUnit,
            this.colReleaseReserved,
            this.colReleaseIssueNow,
            this.colReleaseApproved,
            this.colReleaseShortage});
            this.dgvReleaseItems.EnableHeadersVisualStyles = false;
            this.dgvReleaseItems.Location = new System.Drawing.Point(28, 259);
            this.dgvReleaseItems.MultiSelect = false;
            this.dgvReleaseItems.Name = "dgvReleaseItems";
            this.dgvReleaseItems.ReadOnly = true;
            this.dgvReleaseItems.RowHeadersVisible = false;
            this.dgvReleaseItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReleaseItems.Size = new System.Drawing.Size(884, 211);
            this.dgvReleaseItems.TabIndex = 4;
            this.dgvReleaseItems.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvReleaseItems_DataError);
            // 
            // colReleaseItem
            // 
            this.colReleaseItem.FillWeight = 300F;
            this.colReleaseItem.HeaderText = "ITEM";
            this.colReleaseItem.Name = "colReleaseItem";
            this.colReleaseItem.ReadOnly = true;
            this.colReleaseItem.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colReleaseUnit
            // 
            this.colReleaseUnit.HeaderText = "UNIT";
            this.colReleaseUnit.Name = "colReleaseUnit";
            this.colReleaseUnit.ReadOnly = true;
            this.colReleaseUnit.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colReleaseReserved
            // 
            this.colReleaseReserved.FillWeight = 130F;
            this.colReleaseReserved.HeaderText = "RESERVED";
            this.colReleaseReserved.Name = "colReleaseReserved";
            this.colReleaseReserved.ReadOnly = true;
            this.colReleaseReserved.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colReleaseIssueNow
            // 
            this.colReleaseIssueNow.FillWeight = 150F;
            this.colReleaseIssueNow.HeaderText = "RELEASE NOW";
            this.colReleaseIssueNow.Name = "colReleaseIssueNow";
            this.colReleaseIssueNow.ReadOnly = true;
            this.colReleaseIssueNow.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colReleaseApproved
            // 
            this.colReleaseApproved.HeaderText = "APPROVED";
            this.colReleaseApproved.Name = "colReleaseApproved";
            this.colReleaseApproved.ReadOnly = true;
            this.colReleaseApproved.Visible = false;
            // 
            // colReleaseShortage
            // 
            this.colReleaseShortage.HeaderText = "SHORTAGE";
            this.colReleaseShortage.Name = "colReleaseShortage";
            this.colReleaseShortage.ReadOnly = true;
            this.colReleaseShortage.Visible = false;
            // 
            // lblReleaseItemsEmpty
            // 
            this.lblReleaseItemsEmpty.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblReleaseItemsEmpty.Location = new System.Drawing.Point(50, 346);
            this.lblReleaseItemsEmpty.Name = "lblReleaseItemsEmpty";
            this.lblReleaseItemsEmpty.Size = new System.Drawing.Size(840, 45);
            this.lblReleaseItemsEmpty.TabIndex = 5;
            this.lblReleaseItemsEmpty.Text = "Request items have not been loaded.";
            this.lblReleaseItemsEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblReleaseItemsEmpty.UseMnemonic = false;
            // 
            // lblReleaseStatus
            // 
            this.lblReleaseStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReleaseStatus.Location = new System.Drawing.Point(30, 488);
            this.lblReleaseStatus.Name = "lblReleaseStatus";
            this.lblReleaseStatus.Size = new System.Drawing.Size(870, 30);
            this.lblReleaseStatus.TabIndex = 6;
            this.lblReleaseStatus.Text = "Release availability will be shown after the request is loaded.";
            this.lblReleaseStatus.UseMnemonic = false;
            // 
            // lblRemarks
            // 
            this.lblRemarks.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRemarks.Location = new System.Drawing.Point(30, 531);
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.Size = new System.Drawing.Size(870, 24);
            this.lblRemarks.TabIndex = 7;
            this.lblRemarks.Text = "Remarks";
            this.lblRemarks.UseMnemonic = false;
            // 
            // txtReleaseRemarks
            // 
            this.txtReleaseRemarks.Location = new System.Drawing.Point(28, 563);
            this.txtReleaseRemarks.MaxLength = 255;
            this.txtReleaseRemarks.Multiline = true;
            this.txtReleaseRemarks.Name = "txtReleaseRemarks";
            this.txtReleaseRemarks.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReleaseRemarks.Size = new System.Drawing.Size(884, 62);
            this.txtReleaseRemarks.TabIndex = 8;
            // 
            // lblIssuedBy
            // 
            this.lblIssuedBy.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblIssuedBy.Location = new System.Drawing.Point(30, 645);
            this.lblIssuedBy.Name = "lblIssuedBy";
            this.lblIssuedBy.Size = new System.Drawing.Size(870, 27);
            this.lblIssuedBy.TabIndex = 9;
            this.lblIssuedBy.Text = "Issued by: —";
            this.lblIssuedBy.UseMnemonic = false;
            // 
            // lblReleaseResult
            // 
            this.lblReleaseResult.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReleaseResult.Location = new System.Drawing.Point(30, 679);
            this.lblReleaseResult.Name = "lblReleaseResult";
            this.lblReleaseResult.Size = new System.Drawing.Size(870, 25);
            this.lblReleaseResult.TabIndex = 10;
            this.lblReleaseResult.UseMnemonic = false;
            // 
            // btnPrintIssuanceSlip
            // 
            this.btnPrintIssuanceSlip.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
            this.btnPrintIssuanceSlip.Enabled = false;
            this.btnPrintIssuanceSlip.FlatAppearance.BorderSize = 0;
            this.btnPrintIssuanceSlip.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrintIssuanceSlip.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnPrintIssuanceSlip.Location = new System.Drawing.Point(28, 718);
            this.btnPrintIssuanceSlip.Name = "btnPrintIssuanceSlip";
            this.btnPrintIssuanceSlip.Size = new System.Drawing.Size(200, 40);
            this.btnPrintIssuanceSlip.TabIndex = 11;
            this.btnPrintIssuanceSlip.Text = "Print Issuance Slip";
            this.btnPrintIssuanceSlip.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnCancel.Location = new System.Drawing.Point(570, 718);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(130, 40);
            this.btnCancel.TabIndex = 12;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnConfirmRelease
            // 
            this.btnConfirmRelease.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnConfirmRelease.Enabled = false;
            this.btnConfirmRelease.FlatAppearance.BorderSize = 0;
            this.btnConfirmRelease.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmRelease.ForeColor = System.Drawing.Color.White;
            this.btnConfirmRelease.Location = new System.Drawing.Point(716, 718);
            this.btnConfirmRelease.Name = "btnConfirmRelease";
            this.btnConfirmRelease.Size = new System.Drawing.Size(196, 40);
            this.btnConfirmRelease.TabIndex = 13;
            this.btnConfirmRelease.Text = "Confirm Release";
            this.btnConfirmRelease.UseVisualStyleBackColor = false;
            this.btnConfirmRelease.Click += new System.EventHandler(this.btnConfirmRelease_Click);
            // 
            // ReleaseItemsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(940, 780);
            this.Controls.Add(this.pnlRequestList);
            this.Controls.Add(this.pnlReleaseDetails);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ReleaseItemsForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Inventory Requests";
            this.pnlRequestList.ResumeLayout(false);
            this.pnlRequestList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).EndInit();
            this.pnlReleaseDetails.ResumeLayout(false);
            this.pnlReleaseDetails.PerformLayout();
            this.pnlRequestSummary.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReleaseItems)).EndInit();
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
this.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.btnCloseList.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.btnCloseList.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.btnCloseList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnCloseList.UseVisualStyleBackColor = false;
this.btnCloseList.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnCloseList.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnCloseList.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnBackToRequests.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.btnBackToRequests.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.btnBackToRequests.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnBackToRequests.UseVisualStyleBackColor = false;
this.btnBackToRequests.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnBackToRequests.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnBackToRequests.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnPrintIssuanceSlip.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.btnPrintIssuanceSlip.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.btnPrintIssuanceSlip.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnPrintIssuanceSlip.UseVisualStyleBackColor = false;
this.btnPrintIssuanceSlip.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnPrintIssuanceSlip.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnPrintIssuanceSlip.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnCancel.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnCancel.UseVisualStyleBackColor = false;
this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnCancel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnConfirmRelease.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnConfirmRelease.ForeColor = System.Drawing.Color.White;
this.btnConfirmRelease.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnConfirmRelease.UseVisualStyleBackColor = false;
this.btnConfirmRelease.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnConfirmRelease.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnConfirmRelease.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.txtSearchRequests.BackColor = System.Drawing.Color.White;
this.txtSearchRequests.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.cboRequestStatus.BackColor = System.Drawing.Color.White;
this.cboRequestStatus.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.txtReleaseRemarks.BackColor = System.Drawing.Color.White;
this.txtReleaseRemarks.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.dgvRequests.EnableHeadersVisualStyles = false;
this.dgvRequests.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(239, 246, 252);
this.dgvRequests.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.dgvRequests.DefaultCellStyle.BackColor = System.Drawing.Color.White;
this.dgvRequests.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.dgvRequests.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.dgvRequests.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.dgvRequests.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
this.dgvRequests.GridColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.dgvReleaseItems.EnableHeadersVisualStyles = false;
this.dgvReleaseItems.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(239, 246, 252);
this.dgvReleaseItems.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.dgvReleaseItems.DefaultCellStyle.BackColor = System.Drawing.Color.White;
this.dgvReleaseItems.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.dgvReleaseItems.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.dgvReleaseItems.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.dgvReleaseItems.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
this.dgvReleaseItems.GridColor = System.Drawing.Color.FromArgb(199, 224, 244);
                        this.pnlRequestList.BackColor = System.Drawing.Color.White;
            this.lblListTitle.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblListTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblListSubtitle.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblListSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblListSubtitle.ForeColor = System.Drawing.Color.FromArgb(88, 101, 121);
            this.lblSearchCaption.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.txtSearchRequests.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvRequests.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvRequests.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvRequests.RowTemplate.Height = 34;
            this.lblRequestsEmpty.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblRequestsHint.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblRequestsHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRequestsHint.ForeColor = System.Drawing.Color.FromArgb(88, 101, 121);
            this.pnlReleaseDetails.BackColor = System.Drawing.Color.White;
            this.lblDetailsTitle.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblDetailsTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblSelectedRequest.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.pnlRequestSummary.BackColor = System.Drawing.Color.White;
            this.lblDepartment.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblRequestStatus.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblApprovedBy.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblPurpose.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.dgvReleaseItems.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvReleaseItems.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvReleaseItems.RowTemplate.Height = 34;
            this.lblReleaseItemsEmpty.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblReleaseStatus.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblRemarks.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.txtReleaseRemarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblIssuedBy.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblReleaseResult.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);

            this.dgvReleaseItems.ReadOnly = true;
this.dgvReleaseItems.MultiSelect = false;
this.dgvReleaseItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
this.pnlQuantityEditor.Name = "pnlQuantityEditor";
this.pnlQuantityEditor.SetBounds(28, 396, 864, 82);
this.pnlQuantityEditor.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
this.lblQuantityItem.SetBounds(0, 0, 820, 22);
this.lblQuantityItem.Text = "Select an item to set its quantity.";
this.lblQuantityItem.AutoEllipsis = true;
this.lblQuantityItem.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
this.lblQuantityCaption.SetBounds(0, 30, 130, 24);
this.lblQuantityCaption.Text = "Release now";
this.numItemQuantity.SetBounds(140, 29, 130, 26);
this.numItemQuantity.Maximum = 2147483647M;
this.btnSetQuantity.SetBounds(290, 26, 150, 34);
this.btnSetQuantity.Text = "Set Quantity";
this.btnSetQuantity.Enabled = false;
this.btnSetQuantity.Click += new System.EventHandler(this.SetItemQuantity_Click);
this.dgvReleaseItems.SelectionChanged += new System.EventHandler(this.QuantitySelectionChanged);
this.pnlQuantityEditor.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblQuantityItem, this.lblQuantityCaption, this.numItemQuantity, this.btnSetQuantity });
this.pnlReleaseDetails.Controls.Add(this.pnlQuantityEditor);
this.dgvReleaseItems.Height = 125;
this.btnPrintIssuanceSlip.Click += new System.EventHandler(this.PrintIssuanceSlip_Click);
this.ResumeLayout(false);

        }
        #endregion
        private System.Windows.Forms.DataGridViewTextBoxColumn colReleaseApproved;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReleaseShortage;
        private System.Windows.Forms.Panel pnlRequestList;
        private System.Windows.Forms.Label lblListTitle;
        private System.Windows.Forms.Label lblListSubtitle;
        private System.Windows.Forms.Label lblSearchCaption;
        private System.Windows.Forms.TextBox txtSearchRequests;
        private System.Windows.Forms.ComboBox cboRequestStatus;
        private System.Windows.Forms.DataGridView dgvRequests;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRequestNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRequestor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDepartment;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRequestStatus;
        private System.Windows.Forms.Label lblRequestsEmpty;
        private System.Windows.Forms.Label lblRequestsHint;
        private System.Windows.Forms.Button btnCloseList;
        private System.Windows.Forms.Panel pnlReleaseDetails;
        private System.Windows.Forms.Button btnBackToRequests;
        private System.Windows.Forms.Label lblDetailsTitle;
        private System.Windows.Forms.Label lblSelectedRequest;
        private System.Windows.Forms.Panel pnlRequestSummary;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.Label lblRequestStatus;
        private System.Windows.Forms.Label lblApprovedBy;
        private System.Windows.Forms.Label lblPurpose;
        private System.Windows.Forms.DataGridView dgvReleaseItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReleaseItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReleaseUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReleaseReserved;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReleaseIssueNow;
        private System.Windows.Forms.Label lblReleaseItemsEmpty;
        private System.Windows.Forms.Label lblReleaseStatus;
        private System.Windows.Forms.Label lblRemarks;
        private System.Windows.Forms.TextBox txtReleaseRemarks;
        private System.Windows.Forms.Label lblIssuedBy;
        private System.Windows.Forms.Label lblReleaseResult;
        private System.Windows.Forms.Button btnPrintIssuanceSlip;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnConfirmRelease;
private System.Windows.Forms.Panel pnlQuantityEditor;
private System.Windows.Forms.Label lblQuantityItem, lblQuantityCaption;
private System.Windows.Forms.NumericUpDown numItemQuantity;
private System.Windows.Forms.Button btnSetQuantity;
    }
}
