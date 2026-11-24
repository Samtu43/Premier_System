namespace Premier_System
{
 partial class ReplacementForm
 {
  private System.ComponentModel.IContainer components=null;
  protected override void Dispose(bool disposing){if(disposing&&components!=null)components.Dispose();base.Dispose(disposing);}
  private void InitializeComponent(){this.lblTitle=new System.Windows.Forms.Label();this.lblDetail=new System.Windows.Forms.Label();this.cmbDetail=new System.Windows.Forms.ComboBox();this.lblQty=new System.Windows.Forms.Label();this.numQuantity=new System.Windows.Forms.NumericUpDown();this.lblRemarks=new System.Windows.Forms.Label();this.txtRemarks=new System.Windows.Forms.TextBox();this.btnSave=new Premier_System.PremierButton();this.btnCancel=new Premier_System.PremierButton();((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();this.SuspendLayout();this.lblTitle.Text="Request Replacement";this.lblTitle.Font=new System.Drawing.Font("Microsoft Sans Serif",18F,System.Drawing.FontStyle.Bold);this.lblTitle.SetBounds(24,18,450,36);this.lblDetail.Text="Delivery detail";this.lblDetail.SetBounds(24,76,130,25);this.cmbDetail.DropDownStyle=System.Windows.Forms.ComboBoxStyle.DropDownList;this.cmbDetail.SetBounds(160,72,590,28);this.lblQty.Text="Quantity";this.lblQty.SetBounds(24,120,130,25);this.numQuantity.Minimum=1;this.numQuantity.Maximum=100000;this.numQuantity.SetBounds(160,116,180,28);this.lblRemarks.Text="Remarks";this.lblRemarks.SetBounds(24,164,130,25);this.txtRemarks.Multiline=true;this.txtRemarks.SetBounds(160,160,590,100);this.btnSave.Text="Submit Request";this.btnSave.SetBounds(590,285,160,38);this.btnSave.Click+=new System.EventHandler(this.btnSave_Click);this.btnCancel.Text="Cancel";this.btnCancel.DialogResult=System.Windows.Forms.DialogResult.Cancel;this.btnCancel.SetBounds(420,285,150,38);this.ClientSize=new System.Drawing.Size(790,350);this.Controls.AddRange(new System.Windows.Forms.Control[]{lblTitle,lblDetail,cmbDetail,lblQty,numQuantity,lblRemarks,txtRemarks,btnSave,btnCancel});this.Text="Replacement";this.StartPosition=System.Windows.Forms.FormStartPosition.CenterParent;this.BackColor=System.Drawing.Color.FromArgb(248,250,252);((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblDetail.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblQty.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblRemarks.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);

            this.Font = new System.Drawing.Font("Segoe UI", 9F);
this.MinimumSize = this.Size;
this.CancelButton = this.btnCancel;
this.ResumeLayout(false);this.PerformLayout();}
  private System.Windows.Forms.Label lblTitle,lblDetail,lblQty,lblRemarks;private System.Windows.Forms.ComboBox cmbDetail;private System.Windows.Forms.NumericUpDown numQuantity;private System.Windows.Forms.TextBox txtRemarks;private System.Windows.Forms.Button btnSave,btnCancel;
 }
}
