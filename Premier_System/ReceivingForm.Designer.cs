namespace Premier_System
{
 partial class ReceivingForm
 {
  private System.ComponentModel.IContainer components=null;
  protected override void Dispose(bool disposing){if(disposing&&components!=null)components.Dispose();base.Dispose(disposing);}
  private void InitializeComponent(){this.lblTitle=new System.Windows.Forms.Label();this.lblOrder=new System.Windows.Forms.Label();this.cmbOrder=new System.Windows.Forms.ComboBox();this.lblDr=new System.Windows.Forms.Label();this.txtDrNumber=new System.Windows.Forms.TextBox();this.lblRemarks=new System.Windows.Forms.Label();this.txtRemarks=new System.Windows.Forms.TextBox();this.gridLines=new System.Windows.Forms.DataGridView();this.btnSave=new Premier_System.PremierButton();this.btnCancel=new Premier_System.PremierButton();((System.ComponentModel.ISupportInitialize)(this.gridLines)).BeginInit();this.SuspendLayout();this.lblTitle.Text="Receive Delivery";this.lblTitle.Font=new System.Drawing.Font("Microsoft Sans Serif",18F,System.Drawing.FontStyle.Bold);this.lblTitle.SetBounds(24,18,400,36);this.lblOrder.Text="Purchase Order";this.lblOrder.SetBounds(24,70,120,25);this.cmbOrder.DropDownStyle=System.Windows.Forms.ComboBoxStyle.DropDownList;this.cmbOrder.SetBounds(150,66,300,28);this.lblDr.Text="Supplier DR number";this.lblDr.SetBounds(475,70,130,25);this.txtDrNumber.SetBounds(610,66,220,28);this.lblRemarks.Text="Remarks";this.lblRemarks.SetBounds(24,108,120,25);this.txtRemarks.SetBounds(150,104,680,28);this.gridLines.AllowUserToAddRows=false;this.gridLines.AutoSizeColumnsMode=System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;this.gridLines.BackgroundColor=System.Drawing.Color.White;this.gridLines.SetBounds(24,150,806,350);this.gridLines.Anchor=System.Windows.Forms.AnchorStyles.Top|System.Windows.Forms.AnchorStyles.Bottom|System.Windows.Forms.AnchorStyles.Left|System.Windows.Forms.AnchorStyles.Right;this.btnSave.Text="Receive";this.btnSave.SetBounds(690,515,140,36);this.btnSave.Anchor=System.Windows.Forms.AnchorStyles.Bottom|System.Windows.Forms.AnchorStyles.Right;this.btnSave.Click+=new System.EventHandler(this.btnSave_Click);this.btnCancel.Text="Cancel";this.btnCancel.DialogResult=System.Windows.Forms.DialogResult.Cancel;this.btnCancel.SetBounds(540,515,140,36);this.btnCancel.Anchor=System.Windows.Forms.AnchorStyles.Bottom|System.Windows.Forms.AnchorStyles.Right;this.ClientSize=new System.Drawing.Size(860,570);this.Controls.AddRange(new System.Windows.Forms.Control[]{lblTitle,lblOrder,cmbOrder,lblDr,txtDrNumber,lblRemarks,txtRemarks,gridLines,btnSave,btnCancel});this.Text="Receiving";this.StartPosition=System.Windows.Forms.FormStartPosition.CenterParent;this.BackColor=System.Drawing.Color.FromArgb(248,250,252);((System.ComponentModel.ISupportInitialize)(this.gridLines)).EndInit();            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblOrder.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblDr.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.txtDrNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblRemarks.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gridLines.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.gridLines.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.gridLines.RowTemplate.Height = 34;
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);

            this.Font = new System.Drawing.Font("Segoe UI", 9F);
this.ClientSize = new System.Drawing.Size(1080, 650);
this.MinimumSize = new System.Drawing.Size(900, 550);
this.gridLines.RowHeadersVisible = false;
this.gridLines.ColumnHeadersHeight = 42;
this.CancelButton = this.btnCancel;
this.ResumeLayout(false);this.PerformLayout();}
  private System.Windows.Forms.Label lblTitle,lblOrder,lblDr,lblRemarks;private System.Windows.Forms.ComboBox cmbOrder;private System.Windows.Forms.TextBox txtDrNumber,txtRemarks;private System.Windows.Forms.DataGridView gridLines;private System.Windows.Forms.Button btnSave,btnCancel;
 }
}
