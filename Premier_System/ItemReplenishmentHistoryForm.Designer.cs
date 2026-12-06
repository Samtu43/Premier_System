namespace Premier_System
{
    partial class ItemReplenishmentHistoryForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle,lblSubtitle,lblCount,lblHint,lblEmpty;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.DataGridView dgvRequests;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRq,colDate,colQuantity,colUnit,colStatus;
        private System.Windows.Forms.DataGridViewImageColumn colView;
        private System.Windows.Forms.Button btnRefresh,btnClose;
        protected override void Dispose(bool disposing) { if(disposing && components!=null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.lblTitle=new System.Windows.Forms.Label();
            this.lblSubtitle=new System.Windows.Forms.Label();
            this.lblCount=new System.Windows.Forms.Label();
            this.lblHint=new System.Windows.Forms.Label();
            this.lblEmpty=new System.Windows.Forms.Label();
            this.cboStatus=new System.Windows.Forms.ComboBox();
            this.dgvRequests=new System.Windows.Forms.DataGridView();
            this.colRq=new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate=new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuantity=new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnit=new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus=new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colView=new System.Windows.Forms.DataGridViewImageColumn();
            this.btnRefresh=new Premier_System.PremierButton();
            this.btnClose=new Premier_System.PremierButton();
            ((System.ComponentModel.ISupportInitialize)this.dgvRequests).BeginInit();
            this.SuspendLayout();
            this.lblTitle.Name="lblTitle";
            this.lblTitle.Text="Replenishment requests";
            this.lblTitle.Font=new System.Drawing.Font("Segoe UI",18F,System.Drawing.FontStyle.Bold);
            this.lblTitle.SetBounds(24,20,900,38);
            this.lblTitle.AutoEllipsis=true;
            this.lblTitle.Anchor=System.Windows.Forms.AnchorStyles.Top|System.Windows.Forms.AnchorStyles.Left|System.Windows.Forms.AnchorStyles.Right;
            this.lblSubtitle.Text="";
            this.lblSubtitle.Visible = false;
            this.lblSubtitle.SetBounds(24,64,900,24);
            this.lblSubtitle.Anchor=this.lblTitle.Anchor;
            this.cboStatus.Name="cboStatus";
            this.cboStatus.DropDownStyle=System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Items.AddRange(new object[]{"Active requests","All statuses","Pending","Approved","On order","Partially received","Received","Returned","Cancelled"});
            this.cboStatus.SetBounds(24,103,245,28);
            this.btnRefresh.Text="Refresh";
            this.btnRefresh.SetBounds(804,99,120,36);
            this.btnRefresh.Anchor=System.Windows.Forms.AnchorStyles.Top|System.Windows.Forms.AnchorStyles.Right;
            this.dgvRequests.Name="dgvRequests";
            this.dgvRequests.SetBounds(24,153,900,340);
            this.dgvRequests.Anchor=System.Windows.Forms.AnchorStyles.Top|System.Windows.Forms.AnchorStyles.Bottom|System.Windows.Forms.AnchorStyles.Left|System.Windows.Forms.AnchorStyles.Right;
            this.dgvRequests.AutoGenerateColumns=false;
            this.dgvRequests.ReadOnly=true;
            this.dgvRequests.AllowUserToAddRows=false;
            this.dgvRequests.AllowUserToDeleteRows=false;
            this.dgvRequests.RowHeadersVisible=false;
            this.dgvRequests.MultiSelect=false;
            this.dgvRequests.SelectionMode=System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRequests.AutoSizeColumnsMode=System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.colRq.Name="colRq";this.colRq.HeaderText="RQ NUMBER";this.colRq.DataPropertyName="RQ Number";this.colRq.MinimumWidth=150;this.colRq.FillWeight=180;
            this.colDate.Name="colDate";this.colDate.HeaderText="SUBMITTED";this.colDate.DataPropertyName="Submitted";this.colDate.MinimumWidth=150;this.colDate.FillWeight=180;
            this.colDate.DefaultCellStyle.Format="dd MMM yyyy, HH:mm";
            this.colQuantity.Name="colQuantity";this.colQuantity.HeaderText="REQUESTED QTY";this.colQuantity.DataPropertyName="Requested Quantity";this.colQuantity.MinimumWidth=125;
            this.colQuantity.DefaultCellStyle.Format="N0";
            this.colUnit.Name="colUnit";this.colUnit.HeaderText="UNIT";this.colUnit.DataPropertyName="Unit";this.colUnit.MinimumWidth=60;this.colUnit.FillWeight=65;
            this.colStatus.Name="colStatus";this.colStatus.HeaderText="STATUS";this.colStatus.DataPropertyName="Status";this.colStatus.MinimumWidth=140;this.colStatus.FillWeight=150;
            this.colView.Name="colView";this.colView.HeaderText="VIEW";this.colView.Image=GridActionIcon.ViewImage;this.colView.ImageLayout=System.Windows.Forms.DataGridViewImageCellLayout.Normal;this.colView.Description="View replenishment request";this.colView.DefaultCellStyle.NullValue=null;this.colView.DefaultCellStyle.Alignment=System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;this.colView.MinimumWidth=65;this.colView.FillWeight=70;
            this.dgvRequests.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[]{this.colRq,this.colDate,this.colQuantity,this.colUnit,this.colStatus,this.colView});
            this.lblEmpty.Name="lblEmpty";
            this.lblEmpty.SetBounds(48,222,850,100);
            this.lblEmpty.Anchor=this.lblTitle.Anchor;
            this.lblEmpty.TextAlign=System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEmpty.Visible=false;
            this.lblEmpty.BackColor=System.Drawing.Color.White;
            this.lblCount.SetBounds(24,507,900,24);
            this.lblCount.Anchor=System.Windows.Forms.AnchorStyles.Bottom|System.Windows.Forms.AnchorStyles.Left|System.Windows.Forms.AnchorStyles.Right;
            this.lblHint.Visible = false;
            this.lblHint.SetBounds(24,540,900,38);
            this.lblHint.Anchor=this.lblCount.Anchor;
            this.btnClose.Text="Close";
            this.btnClose.DialogResult=System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.SetBounds(794,590,130,38);
            this.btnClose.Anchor=System.Windows.Forms.AnchorStyles.Bottom|System.Windows.Forms.AnchorStyles.Right;
            this.Controls.AddRange(new System.Windows.Forms.Control[]{this.lblTitle,this.lblSubtitle,this.cboStatus,this.btnRefresh,this.dgvRequests,this.lblEmpty,this.lblCount,this.lblHint,this.btnClose});
            this.ClientSize=new System.Drawing.Size(948,650);
            this.MinimumSize=new System.Drawing.Size(820,540);
            this.Font=new System.Drawing.Font("Segoe UI",9F);
            this.AutoScaleDimensions=new System.Drawing.SizeF(96F,96F);
            this.AutoScaleMode=System.Windows.Forms.AutoScaleMode.Dpi;
            this.StartPosition=System.Windows.Forms.FormStartPosition.CenterParent;
            this.CancelButton=this.btnClose;
            this.Name="ItemReplenishmentHistoryForm";
            this.Text="Replenishment requests";
            ((System.ComponentModel.ISupportInitialize)this.dgvRequests).EndInit();
            this.ResumeLayout(false);
        }
    }
}
