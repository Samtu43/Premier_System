namespace Premier_System
{
    partial class AdjustStockForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle, lblItem, lblStock, lblChange, lblHint;
        private System.Windows.Forms.NumericUpDown numChange;
        private System.Windows.Forms.Panel pnlSummary, pnlAdjustment;
        private System.Windows.Forms.Label lblSubtitle, lblPreview, lblOnHand, lblReserved, lblAvailable;
        private System.Windows.Forms.Button btnSave, btnCancel;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.pnlSummary = new System.Windows.Forms.Panel { Name = "pnlSummary", BackColor = System.Drawing.Color.White };
            this.pnlAdjustment = new System.Windows.Forms.Panel { Name = "pnlAdjustment", BackColor = System.Drawing.Color.White };
            this.lblSubtitle = new System.Windows.Forms.Label { Name = "lblSubtitle", Text = "Correct counted stock and review the balance before saving." };
            this.lblPreview = new System.Windows.Forms.Label { Name = "lblPreview", Text = "Enter a change to preview the new balance." };
            this.lblOnHand = new System.Windows.Forms.Label { Name = "lblOnHand", Text = "ON HAND\n0" };
            this.lblReserved = new System.Windows.Forms.Label { Name = "lblReserved", Text = "RESERVED\n0" };
            this.lblAvailable = new System.Windows.Forms.Label { Name = "lblAvailable", Text = "AVAILABLE\n0" };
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
            this.lblTitle.SetBounds(28, 22, 540, 38);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Text = "Adjust stock";
            this.lblSubtitle.SetBounds(30, 66, 540, 24);
            this.pnlSummary.SetBounds(28, 106, 544, 142);
            this.lblItem.SetBounds(18, 16, 508, 28);
            this.lblItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblItem.Text = "Selected item";
            this.lblStock.Visible = false;
            this.lblOnHand.SetBounds(18, 60, 160, 62);
            this.lblReserved.SetBounds(190, 60, 160, 62);
            this.lblAvailable.SetBounds(362, 60, 164, 62);
            this.pnlSummary.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblItem, this.lblStock, this.lblOnHand, this.lblReserved, this.lblAvailable });
            this.pnlAdjustment.SetBounds(28, 264, 544, 144);
            this.lblChange.SetBounds(18, 18, 250, 24);
            this.lblChange.Text = "Quantity change (+ / -)";
            this.lblChange.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.numChange.SetBounds(18, 50, 190, 32);
            this.numChange.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.numChange.Minimum = -2147483647M;
            this.numChange.Maximum = 2147483647M;
            this.lblPreview.SetBounds(230, 47, 296, 78);
            this.pnlAdjustment.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblChange, this.numChange, this.lblPreview });
            this.lblHint.SetBounds(30, 424, 540, 55);
            this.lblHint.Text = "Positive adds stock; negative removes stock. Reserved stock is protected. Record supplier shipments through Delivery.";
            this.btnCancel.SetBounds(292, 494, 120, 40);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnSave.SetBounds(424, 494, 148, 40);
            this.btnSave.Text = "Save Adjustment";
            this.btnSave.Enabled = false;
            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblTitle, this.lblSubtitle, this.pnlSummary, this.pnlAdjustment, this.lblHint, this.btnCancel, this.btnSave });
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(600, 558);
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
