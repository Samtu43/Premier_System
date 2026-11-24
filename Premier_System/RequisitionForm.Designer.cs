namespace Premier_System
{
    partial class RequisitionForm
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
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.btnPrint = new Premier_System.PremierButton();
            this.pnlDetails = new System.Windows.Forms.Panel();
            this.txtRequestor = new System.Windows.Forms.TextBox();
            this.txtPurpose = new System.Windows.Forms.TextBox();
            this.lblPurpose = new System.Windows.Forms.Label();
            this.cboDepartment = new System.Windows.Forms.ComboBox();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.txtRequestDate = new System.Windows.Forms.TextBox();
            this.txtRequisitionNo = new System.Windows.Forms.TextBox();
            this.lblRequestor = new System.Windows.Forms.Label();
            this.lblRequestDate = new System.Windows.Forms.Label();
            this.lblRequisitionNo = new System.Windows.Forms.Label();
            this.lblRequestDetails = new System.Windows.Forms.Label();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.btnCancelRequisition = new Premier_System.PremierButton();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.lblItemsRequested = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.btnRemoveItem = new Premier_System.PremierButton();
            this.btnAddItem = new Premier_System.PremierButton();
            this.cboItem = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnSubmit = new Premier_System.PremierButton();
            this.btnResubmit = new Premier_System.PremierButton();
            this.btnClose = new Premier_System.PremierButton();
            this.label13 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pnlDetails.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(478, 678);
            this.btnPrint.Margin = new System.Windows.Forms.Padding(2);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(56, 19);
            this.btnPrint.TabIndex = 24;
            this.btnPrint.Text = "Print RF";
            this.btnPrint.UseVisualStyleBackColor = false;
            // 
            // pnlDetails
            // 
            this.pnlDetails.Controls.Add(this.txtRequestor);
            this.pnlDetails.Controls.Add(this.txtPurpose);
            this.pnlDetails.Controls.Add(this.lblPurpose);
            this.pnlDetails.Controls.Add(this.cboDepartment);
            this.pnlDetails.Controls.Add(this.lblDepartment);
            this.pnlDetails.Controls.Add(this.txtRequestDate);
            this.pnlDetails.Controls.Add(this.txtRequisitionNo);
            this.pnlDetails.Controls.Add(this.lblRequestor);
            this.pnlDetails.Controls.Add(this.lblRequestDate);
            this.pnlDetails.Controls.Add(this.lblRequisitionNo);
            this.pnlDetails.Controls.Add(this.lblRequestDetails);
            this.pnlDetails.Location = new System.Drawing.Point(20, 54);
            this.pnlDetails.Margin = new System.Windows.Forms.Padding(2);
            this.pnlDetails.Name = "pnlDetails";
            this.pnlDetails.Size = new System.Drawing.Size(872, 243);
            this.pnlDetails.TabIndex = 20;
            // 
            // txtRequestor
            // 
            this.txtRequestor.Location = new System.Drawing.Point(334, 66);
            this.txtRequestor.Margin = new System.Windows.Forms.Padding(2);
            this.txtRequestor.Name = "txtRequestor";
            this.txtRequestor.ReadOnly = true;
            this.txtRequestor.Size = new System.Drawing.Size(139, 20);
            this.txtRequestor.TabIndex = 13;
            // 
            // txtPurpose
            // 
            this.txtPurpose.Location = new System.Drawing.Point(16, 165);
            this.txtPurpose.Margin = new System.Windows.Forms.Padding(2);
            this.txtPurpose.Multiline = true;
            this.txtPurpose.Name = "txtPurpose";
            this.txtPurpose.Size = new System.Drawing.Size(457, 64);
            this.txtPurpose.TabIndex = 11;
            // 
            // lblPurpose
            // 
            this.lblPurpose.AutoSize = true;
            this.lblPurpose.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPurpose.Location = new System.Drawing.Point(14, 150);
            this.lblPurpose.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPurpose.Name = "lblPurpose";
            this.lblPurpose.Size = new System.Drawing.Size(54, 14);
            this.lblPurpose.TabIndex = 9;
            this.lblPurpose.Text = "Purpose";
            // 
            // cboDepartment
            // 
            this.cboDepartment.FormattingEnabled = true;
            this.cboDepartment.Location = new System.Drawing.Point(15, 115);
            this.cboDepartment.Margin = new System.Windows.Forms.Padding(2);
            this.cboDepartment.Name = "cboDepartment";
            this.cboDepartment.Size = new System.Drawing.Size(458, 21);
            this.cboDepartment.TabIndex = 8;
            // 
            // lblDepartment
            // 
            this.lblDepartment.AutoSize = true;
            this.lblDepartment.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDepartment.Location = new System.Drawing.Point(13, 100);
            this.lblDepartment.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(72, 14);
            this.lblDepartment.TabIndex = 7;
            this.lblDepartment.Text = "Department";
            // 
            // txtRequestDate
            // 
            this.txtRequestDate.Location = new System.Drawing.Point(171, 66);
            this.txtRequestDate.Margin = new System.Windows.Forms.Padding(2);
            this.txtRequestDate.Name = "txtRequestDate";
            this.txtRequestDate.ReadOnly = true;
            this.txtRequestDate.Size = new System.Drawing.Size(139, 20);
            this.txtRequestDate.TabIndex = 5;
            // 
            // txtRequisitionNo
            // 
            this.txtRequisitionNo.Location = new System.Drawing.Point(15, 66);
            this.txtRequisitionNo.Margin = new System.Windows.Forms.Padding(2);
            this.txtRequisitionNo.Name = "txtRequisitionNo";
            this.txtRequisitionNo.ReadOnly = true;
            this.txtRequisitionNo.Size = new System.Drawing.Size(139, 20);
            this.txtRequisitionNo.TabIndex = 4;
            // 
            // lblRequestor
            // 
            this.lblRequestor.AutoSize = true;
            this.lblRequestor.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRequestor.Location = new System.Drawing.Point(332, 49);
            this.lblRequestor.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRequestor.Name = "lblRequestor";
            this.lblRequestor.Size = new System.Drawing.Size(65, 14);
            this.lblRequestor.TabIndex = 3;
            this.lblRequestor.Text = "Requestor";
            // 
            // lblRequestDate
            // 
            this.lblRequestDate.AutoSize = true;
            this.lblRequestDate.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRequestDate.Location = new System.Drawing.Point(171, 49);
            this.lblRequestDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRequestDate.Name = "lblRequestDate";
            this.lblRequestDate.Size = new System.Drawing.Size(80, 14);
            this.lblRequestDate.TabIndex = 2;
            this.lblRequestDate.Text = "Request Date";
            // 
            // lblRequisitionNo
            // 
            this.lblRequisitionNo.AutoSize = true;
            this.lblRequisitionNo.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRequisitionNo.Location = new System.Drawing.Point(13, 49);
            this.lblRequisitionNo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRequisitionNo.Name = "lblRequisitionNo";
            this.lblRequisitionNo.Size = new System.Drawing.Size(89, 14);
            this.lblRequisitionNo.TabIndex = 1;
            this.lblRequisitionNo.Text = "Requisition No.";
            // 
            // lblRequestDetails
            // 
            this.lblRequestDetails.AutoSize = true;
            this.lblRequestDetails.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRequestDetails.Location = new System.Drawing.Point(12, 15);
            this.lblRequestDetails.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRequestDetails.Name = "lblRequestDetails";
            this.lblRequestDetails.Size = new System.Drawing.Size(134, 16);
            this.lblRequestDetails.TabIndex = 0;
            this.lblRequestDetails.Text = "1. Request Details";
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormTitle.Location = new System.Drawing.Point(19, 20);
            this.lblFormTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(134, 19);
            this.lblFormTitle.TabIndex = 19;
            this.lblFormTitle.Text = "New Requisition";
            // 
            // btnCancelRequisition
            // 
            this.btnCancelRequisition.Location = new System.Drawing.Point(274, 678);
            this.btnCancelRequisition.Margin = new System.Windows.Forms.Padding(2);
            this.btnCancelRequisition.Name = "btnCancelRequisition";
            this.btnCancelRequisition.Size = new System.Drawing.Size(110, 19);
            this.btnCancelRequisition.TabIndex = 25;
            this.btnCancelRequisition.Text = "Cancel Requisition";
            this.btnCancelRequisition.UseVisualStyleBackColor = false;
            // 
            // txtQuantity
            // 
            this.txtQuantity.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtQuantity.Location = new System.Drawing.Point(241, 65);
            this.txtQuantity.Margin = new System.Windows.Forms.Padding(2);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(69, 20);
            this.txtQuantity.TabIndex = 4;
            // 
            // lblItemsRequested
            // 
            this.lblItemsRequested.AutoSize = true;
            this.lblItemsRequested.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemsRequested.Location = new System.Drawing.Point(12, 15);
            this.lblItemsRequested.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblItemsRequested.Name = "lblItemsRequested";
            this.lblItemsRequested.Size = new System.Drawing.Size(142, 16);
            this.lblItemsRequested.TabIndex = 0;
            this.lblItemsRequested.Text = "2. Items Requested";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(13, 49);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(32, 14);
            this.label6.TabIndex = 1;
            this.label6.Text = "Item";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dgvItems);
            this.panel1.Controls.Add(this.btnRemoveItem);
            this.panel1.Controls.Add(this.btnAddItem);
            this.panel1.Controls.Add(this.cboItem);
            this.panel1.Controls.Add(this.txtQuantity);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.lblItemsRequested);
            this.panel1.Location = new System.Drawing.Point(20, 309);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(872, 216);
            this.panel1.TabIndex = 21;
            // 
            // dgvItems
            // 
            this.dgvItems.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItems.Location = new System.Drawing.Point(15, 104);
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.Size = new System.Drawing.Size(842, 98);
            this.dgvItems.TabIndex = 29;
            // 
            // btnRemoveItem
            // 
            this.btnRemoveItem.Location = new System.Drawing.Point(392, 66);
            this.btnRemoveItem.Margin = new System.Windows.Forms.Padding(2);
            this.btnRemoveItem.Name = "btnRemoveItem";
            this.btnRemoveItem.Size = new System.Drawing.Size(81, 19);
            this.btnRemoveItem.TabIndex = 28;
            this.btnRemoveItem.Text = "Remove Item";
            this.btnRemoveItem.UseVisualStyleBackColor = false;
            // 
            // btnAddItem
            // 
            this.btnAddItem.Location = new System.Drawing.Point(314, 66);
            this.btnAddItem.Margin = new System.Windows.Forms.Padding(2);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(74, 19);
            this.btnAddItem.TabIndex = 27;
            this.btnAddItem.Text = "Add Item";
            this.btnAddItem.UseVisualStyleBackColor = false;
            // 
            // cboItem
            // 
            this.cboItem.FormattingEnabled = true;
            this.cboItem.Location = new System.Drawing.Point(15, 66);
            this.cboItem.Margin = new System.Windows.Forms.Padding(2);
            this.cboItem.Name = "cboItem";
            this.cboItem.Size = new System.Drawing.Size(222, 21);
            this.cboItem.TabIndex = 13;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(238, 49);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(52, 14);
            this.label5.TabIndex = 2;
            this.label5.Text = "Quantity";
            // 
            // btnSubmit
            // 
            this.btnSubmit.Location = new System.Drawing.Point(821, 678);
            this.btnSubmit.Margin = new System.Windows.Forms.Padding(2);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(56, 19);
            this.btnSubmit.TabIndex = 26;
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.UseVisualStyleBackColor = false;
            // 
            // btnResubmit
            // 
            this.btnResubmit.Location = new System.Drawing.Point(662, 678);
            this.btnResubmit.Margin = new System.Windows.Forms.Padding(2);
            this.btnResubmit.Name = "btnResubmit";
            this.btnResubmit.Size = new System.Drawing.Size(60, 19);
            this.btnResubmit.TabIndex = 27;
            this.btnResubmit.Text = "Return for Revision";
            this.btnResubmit.UseVisualStyleBackColor = false;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(132, 678);
            this.btnClose.Margin = new System.Windows.Forms.Padding(2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(55, 19);
            this.btnClose.TabIndex = 28;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(12, 15);
            this.label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(138, 16);
            this.label13.TabIndex = 0;
            this.label13.Text = "3. Approval History";
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(16, 43);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(838, 59);
            this.dataGridView1.TabIndex = 30;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dataGridView1);
            this.panel2.Controls.Add(this.label13);
            this.panel2.Location = new System.Drawing.Point(23, 550);
            this.panel2.Margin = new System.Windows.Forms.Padding(2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(872, 112);
            this.panel2.TabIndex = 22;
            // 
            // RequisitionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(920, 717);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnResubmit);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.pnlDetails);
            this.Controls.Add(this.lblFormTitle);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnCancelRequisition);
            this.MinimumSize = new System.Drawing.Size(800, 720);
            this.Name = "RequisitionForm";
            this.Text = "c";
            // Mirror the default responsive layout computed by LayoutSections()
            // at this form's serialized 920x717 design size.
            this.lblFormTitle.Location = new System.Drawing.Point(20, 16);
            this.pnlDetails.SetBounds(20, 58, 880, 243);
            this.lblRequisitionNo.Location = new System.Drawing.Point(15, 49);
            this.txtRequisitionNo.SetBounds(15, 66, 275, 23);
            this.lblRequestDate.Location = new System.Drawing.Point(302, 49);
            this.txtRequestDate.SetBounds(302, 66, 275, 23);
            this.lblRequestor.Location = new System.Drawing.Point(589, 49);
            this.txtRequestor.SetBounds(589, 66, 276, 23);
            this.lblDepartment.Location = new System.Drawing.Point(15, 100);
            this.cboDepartment.SetBounds(15, 115, 850, 24);
            this.lblPurpose.Location = new System.Drawing.Point(15, 150);
            this.txtPurpose.SetBounds(15, 165, 850, 64);
            this.panel1.SetBounds(20, 313, 880, 216);
            this.label6.Location = new System.Drawing.Point(15, 49);
            this.cboItem.SetBounds(15, 66, 574, 24);
            this.label5.Location = new System.Drawing.Point(597, 49);
            this.txtQuantity.SetBounds(597, 66, 72, 24);
            this.btnAddItem.SetBounds(677, 62, 84, 32);
            this.btnRemoveItem.SetBounds(769, 62, 96, 32);
            this.dgvItems.SetBounds(15, 104, 850, 98);
            this.panel2.SetBounds(20, 541, 880, 112);
            this.dataGridView1.SetBounds(16, 43, 846, 59);
            this.btnClose.SetBounds(4, 661, 120, 48);
            this.btnCancelRequisition.SetBounds(133, 661, 240, 48);
            this.btnPrint.SetBounds(381, 661, 148, 48);
            this.btnResubmit.SetBounds(537, 661, 185, 48);
            this.btnSubmit.SetBounds(730, 661, 186, 48);
            this.pnlDetails.ResumeLayout(false);
            this.pnlDetails.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
this.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.btnPrint.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.btnPrint.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnPrint.UseVisualStyleBackColor = false;
this.btnPrint.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnPrint.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnPrint.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnCancelRequisition.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.btnCancelRequisition.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.btnCancelRequisition.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnCancelRequisition.UseVisualStyleBackColor = false;
this.btnCancelRequisition.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnCancelRequisition.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnCancelRequisition.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnRemoveItem.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.btnRemoveItem.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.btnRemoveItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnRemoveItem.UseVisualStyleBackColor = false;
this.btnRemoveItem.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnRemoveItem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnRemoveItem.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnAddItem.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnAddItem.ForeColor = System.Drawing.Color.White;
this.btnAddItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnAddItem.UseVisualStyleBackColor = false;
this.btnAddItem.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnAddItem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnAddItem.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnSubmit.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnSubmit.ForeColor = System.Drawing.Color.White;
this.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnSubmit.UseVisualStyleBackColor = false;
this.btnSubmit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnSubmit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnSubmit.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnResubmit.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnResubmit.ForeColor = System.Drawing.Color.White;
this.btnResubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnResubmit.UseVisualStyleBackColor = false;
this.btnResubmit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnResubmit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnResubmit.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnClose.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.btnClose.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnClose.UseVisualStyleBackColor = false;
this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.txtRequestor.BackColor = System.Drawing.Color.White;
this.txtRequestor.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.txtPurpose.BackColor = System.Drawing.Color.White;
this.txtPurpose.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.cboDepartment.BackColor = System.Drawing.Color.White;
this.cboDepartment.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.txtRequestDate.BackColor = System.Drawing.Color.White;
this.txtRequestDate.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.txtRequisitionNo.BackColor = System.Drawing.Color.White;
this.txtRequisitionNo.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.txtQuantity.BackColor = System.Drawing.Color.White;
this.txtQuantity.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.cboItem.BackColor = System.Drawing.Color.White;
this.cboItem.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.dgvItems.EnableHeadersVisualStyles = false;
this.dgvItems.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(239, 246, 252);
this.dgvItems.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.dgvItems.DefaultCellStyle.BackColor = System.Drawing.Color.White;
this.dgvItems.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.dgvItems.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.dgvItems.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.dgvItems.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
this.dgvItems.GridColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.dataGridView1.EnableHeadersVisualStyles = false;
this.dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(239, 246, 252);
this.dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.dataGridView1.DefaultCellStyle.BackColor = System.Drawing.Color.White;
this.dataGridView1.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.dataGridView1.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.dataGridView1.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
this.dataGridView1.GridColor = System.Drawing.Color.FromArgb(199, 224, 244);
                        this.pnlDetails.BackColor = System.Drawing.Color.White;
            this.txtRequestor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPurpose.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPurpose.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblDepartment.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.txtRequestDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRequisitionNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblRequestor.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblRequestDate.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblRequisitionNo.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblRequestDetails.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.txtQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblItemsRequested.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.panel1.BackColor = System.Drawing.Color.White;
            this.dgvItems.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvItems.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvItems.RowTemplate.Height = 34;
            this.label5.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.label13.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dataGridView1.RowTemplate.Height = 34;
            this.panel2.BackColor = System.Drawing.Color.White;
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);

            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Panel pnlDetails;
        private System.Windows.Forms.TextBox txtPurpose;
        private System.Windows.Forms.Label lblPurpose;
        private System.Windows.Forms.ComboBox cboDepartment;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.TextBox txtRequestDate;
        private System.Windows.Forms.TextBox txtRequisitionNo;
        private System.Windows.Forms.Label lblRequestor;
        private System.Windows.Forms.Label lblRequestDate;
        private System.Windows.Forms.Label lblRequisitionNo;
        private System.Windows.Forms.Label lblRequestDetails;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Button btnCancelRequisition;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Label lblItemsRequested;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtRequestor;
        private System.Windows.Forms.ComboBox cboItem;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.Button btnRemoveItem;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btnResubmit;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panel2;
    }
}

