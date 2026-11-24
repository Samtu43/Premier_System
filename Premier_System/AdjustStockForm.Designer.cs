namespace Premier_System
{
    partial class AdjustStockForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle, lblItem, lblStock, lblChange, lblHint;
        private System.Windows.Forms.NumericUpDown numChange;
        private System.Windows.Forms.Button btnSave, btnCancel;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblItem = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.lblChange = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.numChange = new System.Windows.Forms.NumericUpDown();
            this.btnSave = new Premier_System.PremierButton();
            this.btnCancel = new Premier_System.PremierButton();
            ((System.ComponentModel.ISupportInitialize)this.numChange).BeginInit();
            this.SuspendLayout();
            this.lblTitle.SetBounds(28, 24, 540, 38);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Text = "Adjust stock";
            this.lblItem.SetBounds(28, 82, 540, 26);
            this.lblItem.Text = "Selected item";
            this.lblStock.SetBounds(28, 116, 540, 26);
            this.lblChange.SetBounds(28, 166, 170, 26);
            this.lblChange.Text = "Quantity change (+ / -)";
            this.numChange.SetBounds(210, 164, 170, 28);
            this.numChange.Minimum = -2147483647M;
            this.numChange.Maximum = 2147483647M;
            this.lblHint.SetBounds(28, 216, 540, 54);
            this.lblHint.Text = "Positive adds stock; negative removes stock. Reserved stock cannot be removed. Use Receive Delivery for supplier deliveries.";
            this.btnCancel.SetBounds(292, 294, 120, 38);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnSave.SetBounds(424, 294, 148, 38);
            this.btnSave.Text = "Save Adjustment";
            this.btnSave.Enabled = false;
            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblTitle, this.lblItem, this.lblStock, this.lblChange, this.numChange, this.lblHint, this.btnCancel, this.btnSave });
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(600, 360);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.CancelButton = this.btnCancel;
            this.Text = "Adjust Stock";
            ((System.ComponentModel.ISupportInitialize)this.numChange).EndInit();
            this.lblTitle.Name = "lblTitle";
this.lblItem.Name = "lblItem";
this.lblStock.Name = "lblStock";
this.lblChange.Name = "lblChange";
this.lblHint.Name = "lblHint";
this.numChange.Name = "numChange";
this.btnSave.Name = "btnSave";
this.btnCancel.Name = "btnCancel";
this.ResumeLayout(false);
        }
    }
}
