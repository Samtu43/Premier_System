namespace Premier_System
{
    partial class ExistingReplenishmentRequestsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle, lblMessage;
        private System.Windows.Forms.DataGridView dgvRequests;
        private System.Windows.Forms.Button btnClose;
        protected override void Dispose(bool disposing)
        { if(disposing && components!=null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.lblTitle=new System.Windows.Forms.Label();
            this.lblMessage=new System.Windows.Forms.Label();
            this.dgvRequests=new System.Windows.Forms.DataGridView();
            this.btnClose=new Premier_System.PremierButton();
            ((System.ComponentModel.ISupportInitialize)this.dgvRequests).BeginInit();
            this.SuspendLayout();
            this.lblTitle.Text="Existing replenishment request";
            this.lblTitle.Font=new System.Drawing.Font("Segoe UI",18F,System.Drawing.FontStyle.Bold);
            this.lblTitle.SetBounds(24,20,750,40);
            this.lblTitle.AutoEllipsis=true;
            this.lblTitle.Anchor=System.Windows.Forms.AnchorStyles.Top|System.Windows.Forms.AnchorStyles.Left|System.Windows.Forms.AnchorStyles.Right;
            this.lblMessage.Text="These items already have an active request. View it before requesting again.";
            this.lblMessage.SetBounds(26,66,748,42);
            this.lblMessage.Anchor=this.lblTitle.Anchor;
            this.dgvRequests.Name="dgvRequests";
            this.dgvRequests.SetBounds(24,116,752,230);
            this.dgvRequests.Anchor=System.Windows.Forms.AnchorStyles.Top|System.Windows.Forms.AnchorStyles.Bottom|System.Windows.Forms.AnchorStyles.Left|System.Windows.Forms.AnchorStyles.Right;
            this.dgvRequests.ReadOnly=true;
            this.dgvRequests.AllowUserToAddRows=this.dgvRequests.AllowUserToDeleteRows=false;
            this.dgvRequests.RowHeadersVisible=false;
            this.dgvRequests.MultiSelect=false;
            this.dgvRequests.SelectionMode=System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.btnClose.Text="Close";
            this.btnClose.SetBounds(646,366,130,38);
            this.btnClose.Anchor=System.Windows.Forms.AnchorStyles.Bottom|System.Windows.Forms.AnchorStyles.Right;
            this.btnClose.DialogResult=System.Windows.Forms.DialogResult.Cancel;
            this.CancelButton=this.btnClose;
            this.Controls.AddRange(new System.Windows.Forms.Control[]{this.lblTitle,this.lblMessage,this.dgvRequests,this.btnClose});
            this.AutoScaleDimensions=new System.Drawing.SizeF(96F,96F);
            this.AutoScaleMode=System.Windows.Forms.AutoScaleMode.Dpi;
            this.Font=new System.Drawing.Font("Segoe UI",9F);
            this.ClientSize=new System.Drawing.Size(800,428);
            this.MinimumSize=new System.Drawing.Size(640,360);
            this.StartPosition=System.Windows.Forms.FormStartPosition.CenterParent;
            this.ShowInTaskbar=false;
            this.Text="Existing replenishment request";
            ((System.ComponentModel.ISupportInitialize)this.dgvRequests).EndInit();
            this.ResumeLayout(false);
        }
    }
}
