namespace Premier_System
{
 partial class ReceivingForm
 {
  private System.ComponentModel.IContainer components=null;
  protected override void Dispose(bool disposing){if(disposing&&components!=null)components.Dispose();base.Dispose(disposing);}
  private void InitializeComponent(){this.lblTitle=new System.Windows.Forms.Label();this.lblOrder=new System.Windows.Forms.Label();this.cmbOrder=new System.Windows.Forms.ComboBox();this.lblDr=new System.Windows.Forms.Label();this.txtDrNumber=new System.Windows.Forms.TextBox();this.gridLines=new System.Windows.Forms.DataGridView();this.btnSave=new Premier_System.PremierButton();this.btnCancel=new Premier_System.PremierButton();((System.ComponentModel.ISupportInitialize)(this.gridLines)).BeginInit();this.pnlQuantityEditor = new System.Windows.Forms.Panel();
this.lblQuantityItem = new System.Windows.Forms.Label();
this.lblQuantityCaption = new System.Windows.Forms.Label();
this.numItemQuantity = new System.Windows.Forms.NumericUpDown();
this.lblDamagedQuantity = new System.Windows.Forms.Label();
this.numDamagedQuantity = new System.Windows.Forms.NumericUpDown();
this.lblShortQuantity = new System.Windows.Forms.Label();
this.numShortQuantity = new System.Windows.Forms.NumericUpDown();
this.txtLineRemarks = new System.Windows.Forms.TextBox();
this.lblAcceptedQuantity = new System.Windows.Forms.Label();
this.lblItemRemarks = new System.Windows.Forms.Label();
this.SuspendLayout();this.lblTitle.Text="Receive Delivery";this.lblTitle.Font=new System.Drawing.Font("Microsoft Sans Serif",18F,System.Drawing.FontStyle.Bold);this.lblTitle.SetBounds(24,18,400,36);this.lblOrder.Text="Purchase Order";this.lblOrder.SetBounds(24,70,120,25);this.cmbOrder.DropDownStyle=System.Windows.Forms.ComboBoxStyle.DropDownList;this.cmbOrder.SetBounds(150,66,300,28);this.lblDr.Text="Supplier DR number (optional)";this.lblDr.SetBounds(475,70,130,25);this.txtDrNumber.SetBounds(610,66,220,28);this.gridLines.AllowUserToAddRows=false;this.gridLines.AutoSizeColumnsMode=System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;this.gridLines.BackgroundColor=System.Drawing.Color.White;this.gridLines.SetBounds(24,108,806,392);this.gridLines.Anchor=System.Windows.Forms.AnchorStyles.Top|System.Windows.Forms.AnchorStyles.Bottom|System.Windows.Forms.AnchorStyles.Left|System.Windows.Forms.AnchorStyles.Right;this.btnSave.Text="Receive";this.btnSave.SetBounds(690,515,140,36);this.btnSave.Anchor=System.Windows.Forms.AnchorStyles.Bottom|System.Windows.Forms.AnchorStyles.Right;this.btnSave.Click+=new System.EventHandler(this.btnSave_Click);this.btnCancel.Text="Cancel";this.btnCancel.DialogResult=System.Windows.Forms.DialogResult.Cancel;this.btnCancel.SetBounds(540,515,140,36);this.btnCancel.Anchor=System.Windows.Forms.AnchorStyles.Bottom|System.Windows.Forms.AnchorStyles.Right;this.ClientSize=new System.Drawing.Size(860,570);this.Controls.AddRange(new System.Windows.Forms.Control[]{lblTitle,lblOrder,cmbOrder,lblDr,txtDrNumber,gridLines,btnSave,btnCancel});this.Text="Receiving";this.StartPosition=System.Windows.Forms.FormStartPosition.CenterParent;this.BackColor=System.Drawing.Color.FromArgb(248,250,252);((System.ComponentModel.ISupportInitialize)(this.gridLines)).EndInit();            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblOrder.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblDr.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.txtDrNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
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
this.gridLines.ReadOnly = true;
this.gridLines.MultiSelect = false;
this.gridLines.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
this.pnlQuantityEditor.Name = "pnlQuantityEditor";
this.pnlQuantityEditor.SetBounds(28, 0, 864, 104);
this.pnlQuantityEditor.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
this.lblQuantityItem.SetBounds(0, 0, 820, 22);
this.lblQuantityItem.Text = "Select an item to set its quantity.";
this.lblQuantityItem.AutoEllipsis = true;
this.lblQuantityItem.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
this.lblQuantityCaption.SetBounds(0, 30, 130, 24);
this.lblQuantityCaption.Text = "Received";
this.numItemQuantity.SetBounds(140, 29, 130, 26);
this.numItemQuantity.Maximum = 2147483647M;
this.gridLines.CurrentCellChanged += new System.EventHandler(this.QuantitySelectionChanged);
this.pnlQuantityEditor.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblQuantityItem, this.lblQuantityCaption, this.numItemQuantity });
this.Controls.Add(this.pnlQuantityEditor);
this.gridLines.Height -= 112;
this.pnlQuantityEditor.SetBounds(this.gridLines.Left, this.gridLines.Bottom + 8, this.gridLines.Width, 104);
this.pnlQuantityEditor.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
this.lblQuantityCaption.SetBounds(0, 30, 82, 24);
this.numItemQuantity.SetBounds(86, 29, 110, 26);
this.lblDamagedQuantity.SetBounds(214, 30, 85, 24);
this.lblDamagedQuantity.Text = "Damaged";
this.numDamagedQuantity.SetBounds(304, 29, 110, 26);
this.numDamagedQuantity.Maximum = 2147483647M;
this.lblShortQuantity.SetBounds(430, 30, 46, 24);
this.lblShortQuantity.Text = "Short";
this.numShortQuantity.SetBounds(480, 29, 100, 26);
this.numShortQuantity.Maximum = 2147483647M;
this.numShortQuantity.ReadOnly = true;
this.numShortQuantity.TabStop = false;
this.txtLineRemarks.SetBounds(0, 68, 650, 24);
this.txtLineRemarks.AccessibleName = "Selected item remarks";
this.txtLineRemarks.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
this.pnlQuantityEditor.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblDamagedQuantity, this.numDamagedQuantity, this.lblShortQuantity, this.numShortQuantity, this.txtLineRemarks });
this.numItemQuantity.ValueChanged += new System.EventHandler(this.DeliveryNumericValueChanged);
this.numItemQuantity.TextChanged += new System.EventHandler(this.DeliveryEditorChanged);
this.numDamagedQuantity.ValueChanged += new System.EventHandler(this.DeliveryNumericValueChanged);
this.numDamagedQuantity.TextChanged += new System.EventHandler(this.DeliveryEditorChanged);
this.txtLineRemarks.TextChanged += new System.EventHandler(this.DeliveryEditorChanged);
this.lblAcceptedQuantity.Name = "lblAcceptedQuantity";
this.lblAcceptedQuantity.SetBounds(600, 30, 210, 24);
this.lblAcceptedQuantity.Text = "Accepted: 0";
this.lblItemRemarks.Name = "lblItemRemarks";
this.lblItemRemarks.SetBounds(0, 68, 94, 24);
this.lblItemRemarks.Text = "Item Remarks";
this.txtLineRemarks.SetBounds(98, 68, this.pnlQuantityEditor.Width - 102, 24);
this.pnlQuantityEditor.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblAcceptedQuantity, this.lblItemRemarks });
this.ResumeLayout(false);this.PerformLayout();}
  private System.Windows.Forms.Label lblTitle,lblOrder,lblDr;private System.Windows.Forms.ComboBox cmbOrder;private System.Windows.Forms.TextBox txtDrNumber;private System.Windows.Forms.DataGridView gridLines;private System.Windows.Forms.Button btnSave,btnCancel;
private System.Windows.Forms.Panel pnlQuantityEditor;
private System.Windows.Forms.Label lblQuantityItem, lblQuantityCaption;
private System.Windows.Forms.NumericUpDown numItemQuantity;

private System.Windows.Forms.Label lblDamagedQuantity;
private System.Windows.Forms.NumericUpDown numDamagedQuantity;
private System.Windows.Forms.Label lblShortQuantity;
private System.Windows.Forms.NumericUpDown numShortQuantity;
private System.Windows.Forms.TextBox txtLineRemarks;


private System.Windows.Forms.Label lblAcceptedQuantity, lblItemRemarks;

 }
}
