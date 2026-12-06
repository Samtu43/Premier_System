using System;
using System.Drawing;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class PurchaseRequestForm : Form
    {
        private TableLayoutPanel rootLayout;
        private Panel headerPanel;
        private Label lblTitle;
        private Label lblSubtitle;
        private TableLayoutPanel bodyLayout;
        private TableLayoutPanel leftLayout;
        private GroupBox grpRequest;
        private GroupBox grpReview;
        private GroupBox grpItems;
        private TableLayoutPanel requestLayout;
        private TableLayoutPanel reviewLayout;
        private TableLayoutPanel itemsLayout;
        private TableLayoutPanel footerLayout;
        private TableLayoutPanel totalPanel;
        private FlowLayoutPanel itemToolbar;
        private FlowLayoutPanel footerButtons;
        private Panel footerSpacer;
        private Label lblApprovedRf;
        private Label lblPrNo;
        private Label lblRequisitionRef;
        private Label lblRequestedBy;
        private Label lblRequestDate;
        private Label lblBudget;
        private Label lblApproval;
        private Label lblRemarks;
        private ComboBox cboApprovedRf;
        private TextBox txtPrNo;
        private TextBox txtRequisitionRef;
        private TextBox txtRequestedBy;
        private TextBox txtRequestDate;
        private ComboBox cboBudget;
        private ComboBox cboApproval;
        private TextBox txtRemarks;
        private DataGridView dgvItems;
        private DataGridViewTextBoxColumn colItem;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colUnitPrice;
        private DataGridViewTextBoxColumn colSubtotal;
        private Button btnAddItem;
        private Button btnRemoveItem;
        private Button btnCancel;
        private Button btnSave;
        private Button btnPrint;

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.rootLayout = new System.Windows.Forms.TableLayoutPanel();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.bodyLayout = new System.Windows.Forms.TableLayoutPanel();
            this.leftLayout = new System.Windows.Forms.TableLayoutPanel();
            this.grpRequest = new System.Windows.Forms.GroupBox();
            this.requestLayout = new System.Windows.Forms.TableLayoutPanel();
            this.lblApprovedRf = new System.Windows.Forms.Label();
            this.cboApprovedRf = new System.Windows.Forms.ComboBox();
            this.lblPrNo = new System.Windows.Forms.Label();
            this.txtPrNo = new System.Windows.Forms.TextBox();
            this.lblRequisitionRef = new System.Windows.Forms.Label();
            this.txtRequisitionRef = new System.Windows.Forms.TextBox();
            this.lblRequestedBy = new System.Windows.Forms.Label();
            this.txtRequestedBy = new System.Windows.Forms.TextBox();
            this.lblRequestDate = new System.Windows.Forms.Label();
            this.txtRequestDate = new System.Windows.Forms.TextBox();
            this.grpReview = new System.Windows.Forms.GroupBox();
            this.reviewLayout = new System.Windows.Forms.TableLayoutPanel();
            this.lblBudget = new System.Windows.Forms.Label();
            this.cboBudget = new System.Windows.Forms.ComboBox();
            this.lblApproval = new System.Windows.Forms.Label();
            this.cboApproval = new System.Windows.Forms.ComboBox();
            this.lblRemarks = new System.Windows.Forms.Label();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.grpItems = new System.Windows.Forms.GroupBox();
            this.itemsLayout = new System.Windows.Forms.TableLayoutPanel();
            this.itemToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAddItem = new Premier_System.PremierButton();
            this.btnRemoveItem = new Premier_System.PremierButton();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.colItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnitPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalPanel = new System.Windows.Forms.TableLayoutPanel();
            this.lblTotal = new System.Windows.Forms.Label();
            this.txtTotalAmount = new System.Windows.Forms.TextBox();
            this.footerLayout = new System.Windows.Forms.TableLayoutPanel();
            this.footerSpacer = new System.Windows.Forms.Panel();
            this.btnPrint = new Premier_System.PremierButton();
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Text = "Print PR";
            this.btnPrint.SetBounds(0, 0, 160, 38);
            this.btnPrint.Visible = false;
            this.btnPrint.Click += new System.EventHandler(this.PrintRequest);
            this.footerSpacer.Controls.Add(this.btnPrint);
            this.footerButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSave = new Premier_System.PremierButton();
            this.btnCancel = new Premier_System.PremierButton();
            this.rootLayout.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.bodyLayout.SuspendLayout();
            this.leftLayout.SuspendLayout();
            this.grpRequest.SuspendLayout();
            this.requestLayout.SuspendLayout();
            this.grpReview.SuspendLayout();
            this.reviewLayout.SuspendLayout();
            this.grpItems.SuspendLayout();
            this.itemsLayout.SuspendLayout();
            this.itemToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            this.totalPanel.SuspendLayout();
            this.footerLayout.SuspendLayout();
            this.footerButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // rootLayout
            // 
            this.rootLayout.BackColor = this.BackColor;
            this.rootLayout.ColumnCount = 1;
            this.rootLayout.Controls.Add(this.headerPanel, 0, 0);
            this.rootLayout.Controls.Add(this.bodyLayout, 0, 1);
            this.rootLayout.Controls.Add(this.footerLayout, 0, 2);
            this.rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rootLayout.Location = new System.Drawing.Point(0, 0);
            this.rootLayout.Name = "rootLayout";
            this.rootLayout.Padding = new System.Windows.Forms.Padding(24);
            this.rootLayout.RowCount = 3;
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.rootLayout.Size = new System.Drawing.Size(1100, 760);
            this.rootLayout.TabIndex = 0;
            // 
            // headerPanel
            // 
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Controls.Add(this.lblSubtitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.headerPanel.Location = new System.Drawing.Point(27, 27);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1046, 70);
            this.headerPanel.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(246, 38);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Purchase Request";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblSubtitle.Location = new System.Drawing.Point(3, 42);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(509, 19);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Choose an approved requisition, check its details, and enter estimated item price" +
    "s.";
            // 
            // bodyLayout
            // 
            this.bodyLayout.BackColor = this.BackColor;
            this.bodyLayout.ColumnCount = 2;
            this.bodyLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.bodyLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.bodyLayout.Controls.Add(this.leftLayout, 0, 0);
            this.bodyLayout.Controls.Add(this.grpItems, 1, 0);
            this.bodyLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bodyLayout.Location = new System.Drawing.Point(27, 103);
            this.bodyLayout.Name = "bodyLayout";
            this.bodyLayout.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.bodyLayout.RowCount = 1;
            this.bodyLayout.Size = new System.Drawing.Size(1046, 566);
            this.bodyLayout.TabIndex = 1;
            // 
            // leftLayout
            // 
            this.leftLayout.ColumnCount = 1;
            this.leftLayout.Controls.Add(this.grpRequest, 0, 0);
            this.leftLayout.Controls.Add(this.grpReview, 0, 1);
            this.leftLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.leftLayout.Location = new System.Drawing.Point(3, 7);
            this.leftLayout.Name = "leftLayout";
            this.leftLayout.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.leftLayout.RowCount = 2;
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 68F));
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.leftLayout.Size = new System.Drawing.Size(412, 552);
            this.leftLayout.TabIndex = 0;
            // 
            // grpRequest
            // 
            this.grpRequest.BackColor = System.Drawing.Color.White;
            this.grpRequest.Controls.Add(this.requestLayout);
            this.grpRequest.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpRequest.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpRequest.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.grpRequest.Location = new System.Drawing.Point(3, 3);
            this.grpRequest.Name = "grpRequest";
            this.grpRequest.Padding = new System.Windows.Forms.Padding(12);
            this.grpRequest.Size = new System.Drawing.Size(396, 369);
            this.grpRequest.TabIndex = 0;
            this.grpRequest.TabStop = false;
            this.grpRequest.Text = "Requisition and Request Information";
            // 
            // requestLayout
            // 
            this.requestLayout.ColumnCount = 2;
            this.requestLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.requestLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.requestLayout.Controls.Add(this.lblApprovedRf, 0, 0);
            this.requestLayout.Controls.Add(this.cboApprovedRf, 0, 1);
            this.requestLayout.Controls.Add(this.lblPrNo, 1, 0);
            this.requestLayout.Controls.Add(this.txtPrNo, 1, 1);
            this.requestLayout.Controls.Add(this.lblRequisitionRef, 0, 2);
            this.requestLayout.Controls.Add(this.txtRequisitionRef, 0, 3);
            this.requestLayout.Controls.Add(this.lblRequestedBy, 1, 2);
            this.requestLayout.Controls.Add(this.txtRequestedBy, 1, 3);
            this.requestLayout.Controls.Add(this.lblRequestDate, 0, 4);
            this.requestLayout.Controls.Add(this.txtRequestDate, 0, 5);
            this.requestLayout.SetColumnSpan(this.lblRequestDate, 2);
            this.requestLayout.SetColumnSpan(this.txtRequestDate, 2);
            this.requestLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.requestLayout.Location = new System.Drawing.Point(12, 30);
            this.requestLayout.Name = "requestLayout";
            this.requestLayout.Padding = new System.Windows.Forms.Padding(14);
            this.requestLayout.RowCount = 6;
            this.requestLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66F));
            this.requestLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66F));
            this.requestLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66F));
            this.requestLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66F));
            this.requestLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66F));
            this.requestLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.7F));
            this.requestLayout.Size = new System.Drawing.Size(372, 327);
            this.requestLayout.TabIndex = 0;
            // 
            // lblApprovedRf
            // 
            this.lblApprovedRf.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApprovedRf.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblApprovedRf.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblApprovedRf.Location = new System.Drawing.Point(17, 14);
            this.lblApprovedRf.Name = "lblApprovedRf";
            this.lblApprovedRf.Size = new System.Drawing.Size(166, 49);
            this.lblApprovedRf.TabIndex = 0;
            this.lblApprovedRf.Text = "Approved RF";
            // 
            // cboApprovedRf
            // 
            this.cboApprovedRf.BackColor = System.Drawing.Color.White;
            this.cboApprovedRf.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboApprovedRf.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboApprovedRf.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.cboApprovedRf.Location = new System.Drawing.Point(17, 66);
            this.cboApprovedRf.Name = "cboApprovedRf";
            this.cboApprovedRf.Size = new System.Drawing.Size(166, 25);
            this.cboApprovedRf.TabIndex = 1;
            this.cboApprovedRf.SelectedIndexChanged += new System.EventHandler(this.cboApprovedRf_SelectedIndexChanged);
            // 
            // lblPrNo
            // 
            this.lblPrNo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPrNo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPrNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblPrNo.Location = new System.Drawing.Point(189, 14);
            this.lblPrNo.Name = "lblPrNo";
            this.lblPrNo.Size = new System.Drawing.Size(166, 49);
            this.lblPrNo.TabIndex = 2;
            this.lblPrNo.Text = "PR No.";
            // 
            // txtPrNo
            // 
            this.txtPrNo.BackColor = System.Drawing.Color.White;
            this.txtPrNo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPrNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtPrNo.Location = new System.Drawing.Point(189, 66);
            this.txtPrNo.Name = "txtPrNo";
            this.txtPrNo.ReadOnly = true;
            this.txtPrNo.Size = new System.Drawing.Size(166, 25);
            this.txtPrNo.TabIndex = 3;
            // 
            // lblRequisitionRef
            // 
            this.lblRequisitionRef.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRequisitionRef.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRequisitionRef.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblRequisitionRef.Location = new System.Drawing.Point(17, 112);
            this.lblRequisitionRef.Name = "lblRequisitionRef";
            this.lblRequisitionRef.Size = new System.Drawing.Size(166, 49);
            this.lblRequisitionRef.TabIndex = 4;
            this.lblRequisitionRef.Text = "Source Reference";
            // 
            // txtRequisitionRef
            // 
            this.txtRequisitionRef.BackColor = System.Drawing.Color.White;
            this.txtRequisitionRef.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRequisitionRef.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtRequisitionRef.Location = new System.Drawing.Point(17, 164);
            this.txtRequisitionRef.Name = "txtRequisitionRef";
            this.txtRequisitionRef.ReadOnly = true;
            this.txtRequisitionRef.Size = new System.Drawing.Size(166, 25);
            this.txtRequisitionRef.TabIndex = 5;
            // 
            // lblRequestedBy
            // 
            this.lblRequestedBy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRequestedBy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRequestedBy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblRequestedBy.Location = new System.Drawing.Point(189, 112);
            this.lblRequestedBy.Name = "lblRequestedBy";
            this.lblRequestedBy.Size = new System.Drawing.Size(166, 49);
            this.lblRequestedBy.TabIndex = 6;
            this.lblRequestedBy.Text = "Requested By";
            // 
            // txtRequestedBy
            // 
            this.txtRequestedBy.BackColor = System.Drawing.Color.White;
            this.txtRequestedBy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRequestedBy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtRequestedBy.Location = new System.Drawing.Point(189, 164);
            this.txtRequestedBy.Name = "txtRequestedBy";
            this.txtRequestedBy.ReadOnly = true;
            this.txtRequestedBy.Size = new System.Drawing.Size(166, 25);
            this.txtRequestedBy.TabIndex = 7;
            // 
            // lblRequestDate
            // 
            this.lblRequestDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRequestDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRequestDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblRequestDate.Location = new System.Drawing.Point(17, 210);
            this.lblRequestDate.Name = "lblRequestDate";
            this.lblRequestDate.Size = new System.Drawing.Size(166, 49);
            this.lblRequestDate.TabIndex = 8;
            this.lblRequestDate.Text = "Request Date";
            // 
            // txtRequestDate
            // 
            this.txtRequestDate.BackColor = System.Drawing.Color.White;
            this.txtRequestDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRequestDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtRequestDate.Location = new System.Drawing.Point(17, 262);
            this.txtRequestDate.Name = "txtRequestDate";
            this.txtRequestDate.ReadOnly = true;
            this.txtRequestDate.Size = new System.Drawing.Size(166, 25);
            this.txtRequestDate.TabIndex = 9;
            // 
            // grpReview
            // 
            this.grpReview.BackColor = System.Drawing.Color.White;
            this.grpReview.Controls.Add(this.reviewLayout);
            this.grpReview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpReview.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpReview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.grpReview.Location = new System.Drawing.Point(3, 378);
            this.grpReview.Name = "grpReview";
            this.grpReview.Padding = new System.Windows.Forms.Padding(12);
            this.grpReview.Size = new System.Drawing.Size(396, 171);
            this.grpReview.TabIndex = 1;
            this.grpReview.TabStop = false;
            this.grpReview.Text = "Budget and Approval";
            // 
            // reviewLayout
            // 
            this.reviewLayout.ColumnCount = 2;
            this.reviewLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.reviewLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.reviewLayout.Controls.Add(this.lblBudget, 0, 0);
            this.reviewLayout.Controls.Add(this.cboBudget, 0, 1);
            this.reviewLayout.Controls.Add(this.lblApproval, 1, 0);
            this.reviewLayout.Controls.Add(this.cboApproval, 1, 1);
            this.reviewLayout.Controls.Add(this.lblRemarks, 0, 2);
            this.reviewLayout.Controls.Add(this.txtRemarks, 0, 3);
            this.reviewLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reviewLayout.Location = new System.Drawing.Point(12, 30);
            this.reviewLayout.Name = "reviewLayout";
            this.reviewLayout.Padding = new System.Windows.Forms.Padding(14);
            this.reviewLayout.RowCount = 4;
            this.reviewLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 18F));
            this.reviewLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 24F));
            this.reviewLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 18F));
            this.reviewLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.reviewLayout.Size = new System.Drawing.Size(372, 129);
            this.reviewLayout.TabIndex = 0;
            // 
            // lblBudget
            // 
            this.lblBudget.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBudget.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBudget.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblBudget.Location = new System.Drawing.Point(17, 14);
            this.lblBudget.Name = "lblBudget";
            this.lblBudget.Size = new System.Drawing.Size(166, 18);
            this.lblBudget.TabIndex = 0;
            this.lblBudget.Text = "Budget Status";
            // 
            // cboBudget
            // 
            this.cboBudget.BackColor = System.Drawing.Color.White;
            this.cboBudget.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboBudget.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBudget.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.cboBudget.Items.AddRange(new object[] {
            "Within Budget",
            "Over Budget"});
            this.cboBudget.Location = new System.Drawing.Point(17, 35);
            this.cboBudget.Name = "cboBudget";
            this.cboBudget.Size = new System.Drawing.Size(166, 25);
            this.cboBudget.TabIndex = 1;
            // 
            // lblApproval
            // 
            this.lblApproval.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApproval.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblApproval.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblApproval.Location = new System.Drawing.Point(189, 14);
            this.lblApproval.Name = "lblApproval";
            this.lblApproval.Size = new System.Drawing.Size(166, 18);
            this.lblApproval.TabIndex = 2;
            this.lblApproval.Text = "Approval";
            // 
            // cboApproval
            // 
            this.cboApproval.BackColor = System.Drawing.Color.White;
            this.cboApproval.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboApproval.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboApproval.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.cboApproval.Items.AddRange(new object[] {
            "Approved",
            "Returned"});
            this.cboApproval.Location = new System.Drawing.Point(189, 35);
            this.cboApproval.Name = "cboApproval";
            this.cboApproval.Size = new System.Drawing.Size(166, 25);
            this.cboApproval.TabIndex = 3;
            // 
            // lblRemarks
            // 
            this.reviewLayout.SetColumnSpan(this.lblRemarks, 2);
            this.lblRemarks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRemarks.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRemarks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblRemarks.Location = new System.Drawing.Point(17, 56);
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.Size = new System.Drawing.Size(338, 18);
            this.lblRemarks.TabIndex = 4;
            this.lblRemarks.Text = "Remarks";
            // 
            // txtRemarks
            // 
            this.txtRemarks.BackColor = System.Drawing.Color.White;
            this.reviewLayout.SetColumnSpan(this.txtRemarks, 2);
            this.txtRemarks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRemarks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtRemarks.Location = new System.Drawing.Point(17, 77);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemarks.Size = new System.Drawing.Size(338, 35);
            this.txtRemarks.TabIndex = 5;
            // 
            // grpItems
            // 
            this.grpItems.BackColor = System.Drawing.Color.White;
            this.grpItems.Controls.Add(this.itemsLayout);
            this.grpItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpItems.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpItems.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.grpItems.Location = new System.Drawing.Point(421, 7);
            this.grpItems.Name = "grpItems";
            this.grpItems.Padding = new System.Windows.Forms.Padding(12);
            this.grpItems.Size = new System.Drawing.Size(622, 552);
            this.grpItems.TabIndex = 1;
            this.grpItems.TabStop = false;
            this.grpItems.Text = "Requested Items";
            // 
            // itemsLayout
            // 
            this.itemsLayout.ColumnCount = 1;
            this.itemsLayout.Controls.Add(this.itemToolbar, 0, 0);
            this.itemsLayout.Controls.Add(this.dgvItems, 0, 1);
            this.itemsLayout.Controls.Add(this.totalPanel, 0, 2);
            this.itemsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.itemsLayout.Location = new System.Drawing.Point(12, 30);
            this.itemsLayout.Name = "itemsLayout";
            this.itemsLayout.Padding = new System.Windows.Forms.Padding(14);
            this.itemsLayout.RowCount = 3;
            this.itemsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.itemsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.itemsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.itemsLayout.Size = new System.Drawing.Size(598, 510);
            this.itemsLayout.TabIndex = 0;
            // 
            // itemToolbar
            // 
            this.itemToolbar.Controls.Add(this.btnAddItem);
            this.itemToolbar.Controls.Add(this.btnRemoveItem);
            this.itemToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.itemToolbar.Location = new System.Drawing.Point(17, 17);
            this.itemToolbar.Name = "itemToolbar";
            this.itemToolbar.Size = new System.Drawing.Size(564, 36);
            this.itemToolbar.TabIndex = 0;
            // 
            // btnAddItem
            // 
            this.btnAddItem.AutoSize = true;
            this.btnAddItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(212)))));
            this.btnAddItem.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.btnAddItem.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(212)))));
            this.btnAddItem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(212)))));
            this.btnAddItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddItem.ForeColor = System.Drawing.Color.White;
            this.btnAddItem.Location = new System.Drawing.Point(3, 3);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(97, 31);
            this.btnAddItem.TabIndex = 0;
            this.btnAddItem.Text = "+ Add Item";
            this.btnAddItem.UseVisualStyleBackColor = false;
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            // 
            // btnRemoveItem
            // 
            this.btnRemoveItem.AutoSize = true;
            this.btnRemoveItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(236)))), ((int)(((byte)(249)))));
            this.btnRemoveItem.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.btnRemoveItem.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.btnRemoveItem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.btnRemoveItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnRemoveItem.Location = new System.Drawing.Point(106, 3);
            this.btnRemoveItem.Name = "btnRemoveItem";
            this.btnRemoveItem.Size = new System.Drawing.Size(137, 31);
            this.btnRemoveItem.TabIndex = 1;
            this.btnRemoveItem.Text = "Remove Selected";
            this.btnRemoveItem.UseVisualStyleBackColor = false;
            this.btnRemoveItem.Click += new System.EventHandler(this.btnRemoveItem_Click);
            // 
            // dgvItems
            // 
            this.dgvItems.AllowUserToAddRows = false;
            this.dgvItems.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.dgvItems.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvItems.BackgroundColor = System.Drawing.Color.White;
            this.dgvItems.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(236)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvItems.ColumnHeadersHeight = 38;
            this.dgvItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colItem,
            this.colQuantity,
            this.colUnitPrice,
            this.colSubtotal});
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(236)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvItems.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgvItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvItems.EnableHeadersVisualStyles = false;
            this.dgvItems.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.dgvItems.Location = new System.Drawing.Point(17, 59);
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.RowTemplate.Height = 34;
            this.dgvItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvItems.Size = new System.Drawing.Size(564, 376);
            this.dgvItems.TabIndex = 1;
            this.dgvItems.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvItems_CellEndEdit);
            this.dgvItems.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvItems_CellValueChanged);
            this.dgvItems.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgvItems_EditingControlShowing);
            this.dgvItems.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgvItems_RowsRemoved);
            // 
            // colItem
            // 
            this.colItem.FillWeight = 42F;
            this.colItem.HeaderText = "ITEM";
            this.colItem.Name = "colItem";
            // 
            // colQuantity
            // 
            this.colQuantity.FillWeight = 12F;
            this.colQuantity.HeaderText = "QTY";
            this.colQuantity.Name = "colQuantity";
            // 
            // colUnitPrice
            // 
            dataGridViewCellStyle3.Format = "N2";
            this.colUnitPrice.DefaultCellStyle = dataGridViewCellStyle3;
            this.colUnitPrice.FillWeight = 23F;
            this.colUnitPrice.HeaderText = "ESTIMATED UNIT PRICE";
            this.colUnitPrice.Name = "colUnitPrice";
            // 
            // colSubtotal
            // 
            dataGridViewCellStyle4.Format = "C2";
            this.colSubtotal.DefaultCellStyle = dataGridViewCellStyle4;
            this.colSubtotal.FillWeight = 23F;
            this.colSubtotal.HeaderText = "SUBTOTAL";
            this.colSubtotal.Name = "colSubtotal";
            this.colSubtotal.ReadOnly = true;
            // 
            // totalPanel
            // 
            this.totalPanel.ColumnCount = 2;
            this.totalPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.totalPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.totalPanel.Controls.Add(this.lblTotal, 0, 0);
            this.totalPanel.Controls.Add(this.txtTotalAmount, 1, 0);
            this.totalPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.totalPanel.Location = new System.Drawing.Point(17, 441);
            this.totalPanel.Name = "totalPanel";
            this.totalPanel.RowCount = 1;
            this.totalPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.totalPanel.Size = new System.Drawing.Size(564, 52);
            this.totalPanel.TabIndex = 2;
            // 
            // lblTotal
            // 
            this.lblTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTotal.Location = new System.Drawing.Point(3, 0);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(332, 52);
            this.lblTotal.TabIndex = 0;
            this.lblTotal.Text = "TOTAL AMOUNT";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtTotalAmount
            // 
            this.txtTotalAmount.BackColor = System.Drawing.Color.White;
            this.txtTotalAmount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTotalAmount.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.txtTotalAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtTotalAmount.Location = new System.Drawing.Point(341, 3);
            this.txtTotalAmount.Name = "txtTotalAmount";
            this.txtTotalAmount.ReadOnly = true;
            this.txtTotalAmount.Size = new System.Drawing.Size(220, 29);
            this.txtTotalAmount.TabIndex = 1;
            this.txtTotalAmount.TextChanged += new System.EventHandler(this.txtTotalAmount_TextChanged);
            // 
            // footerLayout
            // 
            this.footerLayout.ColumnCount = 2;
            this.footerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.footerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 480F));
            this.footerLayout.Controls.Add(this.footerSpacer, 0, 0);
            this.footerLayout.Controls.Add(this.footerButtons, 1, 0);
            this.footerLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.footerLayout.Location = new System.Drawing.Point(27, 675);
            this.footerLayout.Name = "footerLayout";
            this.footerLayout.RowCount = 1;
            this.footerLayout.Size = new System.Drawing.Size(1046, 58);
            this.footerLayout.TabIndex = 2;
            // 
            // footerSpacer
            // 
            this.footerSpacer.Location = new System.Drawing.Point(3, 3);
            this.footerSpacer.Name = "footerSpacer";
            this.footerSpacer.Size = new System.Drawing.Size(200, 100);
            this.footerSpacer.TabIndex = 0;
            // 
            // footerButtons
            // 
            this.footerButtons.Controls.Add(this.btnSave);
            this.footerButtons.Controls.Add(this.btnCancel);
            this.footerButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.footerButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.footerButtons.Location = new System.Drawing.Point(569, 3);
            this.footerButtons.Name = "footerButtons";
            this.footerButtons.Size = new System.Drawing.Size(474, 100);
            this.footerButtons.TabIndex = 1;
            this.footerButtons.WrapContents = false;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(212)))));
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.btnSave.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(212)))));
            this.btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(212)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(261, 3);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(210, 38);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Save Purchase Request";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(236)))), ((int)(((byte)(249)))));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.btnCancel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.btnCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(224)))), ((int)(((byte)(244)))));
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnCancel.Location = new System.Drawing.Point(145, 3);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 38);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // PurchaseRequestForm
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(1100, 760);
            this.Controls.Add(this.rootLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.MinimumSize = new System.Drawing.Size(950, 650);
            this.Name = "PurchaseRequestForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Purchase Request";
            this.rootLayout.ResumeLayout(false);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.bodyLayout.ResumeLayout(false);
            this.leftLayout.ResumeLayout(false);
            this.grpRequest.ResumeLayout(false);
            this.requestLayout.ResumeLayout(false);
            this.requestLayout.PerformLayout();
            this.grpReview.ResumeLayout(false);
            this.reviewLayout.ResumeLayout(false);
            this.reviewLayout.PerformLayout();
            this.grpItems.ResumeLayout(false);
            this.itemsLayout.ResumeLayout(false);
            this.itemToolbar.ResumeLayout(false);
            this.itemToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            this.totalPanel.ResumeLayout(false);
            this.totalPanel.PerformLayout();
            this.footerLayout.ResumeLayout(false);
            this.footerButtons.ResumeLayout(false);
                        this.headerPanel.BackColor = System.Drawing.Color.White;
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(88, 101, 121);
            this.grpRequest.BackColor = System.Drawing.Color.White;
            this.lblApprovedRf.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblPrNo.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.txtPrNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblRequisitionRef.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.txtRequisitionRef.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblRequestedBy.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.txtRequestedBy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblRequestDate.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.txtRequestDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grpReview.BackColor = System.Drawing.Color.White;
            this.lblBudget.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblApproval.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblRemarks.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grpItems.BackColor = System.Drawing.Color.White;
            this.dgvItems.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvItems.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvItems.RowTemplate.Height = 34;
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.txtTotalAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.footerSpacer.BackColor = System.Drawing.Color.White;
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);

            this.ResumeLayout(false);

        }

        private Label lblTotal;
        private TextBox txtTotalAmount;
    }
}
