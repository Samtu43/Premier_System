namespace Premier_System
{
    partial class ReplacementForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle, lblDelivery, lblDetail, lblSummary, lblQty, lblRemarks;
        private System.Windows.Forms.ComboBox cmbDelivery, cmbDetail;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.Button btnSave, btnCancel;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDelivery = new System.Windows.Forms.Label();
            this.lblDetail = new System.Windows.Forms.Label();
            this.lblSummary = new System.Windows.Forms.Label();
            this.lblQty = new System.Windows.Forms.Label();
            this.lblRemarks = new System.Windows.Forms.Label();
            this.cmbDelivery = new System.Windows.Forms.ComboBox();
            this.cmbDetail = new System.Windows.Forms.ComboBox();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.btnSave = new Premier_System.PremierButton();
            this.btnCancel = new Premier_System.PremierButton();
            ((System.ComponentModel.ISupportInitialize)this.numQuantity).BeginInit();
            this.SuspendLayout();
            this.lblTitle.SetBounds(28, 22, 700, 40);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Text = "Request replacement";
            this.lblDelivery.SetBounds(28, 90, 130, 24);
            this.lblDelivery.Text = "Delivery";
            this.cmbDelivery.SetBounds(180, 86, 570, 28);
            this.cmbDelivery.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.lblDetail.SetBounds(28, 132, 130, 24);
            this.lblDetail.Text = "Item";
            this.cmbDetail.SetBounds(180, 128, 570, 28);
            this.cmbDetail.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.lblSummary.SetBounds(180, 170, 570, 92);
            this.lblSummary.Text = "Select a delivery and item. Automatic requests are shown in Delivery Follow-ups.";
            this.lblQty.SetBounds(28, 276, 140, 24);
            this.lblQty.Text = "Request quantity";
            this.numQuantity.SetBounds(180, 272, 180, 28);
            this.numQuantity.Maximum = 0;
            this.numQuantity.Enabled = false;
            this.lblRemarks.SetBounds(28, 322, 140, 24);
            this.lblRemarks.Text = "Remarks";
            this.txtRemarks.SetBounds(180, 318, 570, 90);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.MaxLength = 255;
            this.btnCancel.SetBounds(420, 430, 150, 38);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnSave.SetBounds(590, 430, 160, 38);
            this.btnSave.Text = "Submit Request";
            this.btnSave.Enabled = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblTitle, this.lblDelivery, this.lblDetail, this.lblSummary, this.lblQty, this.lblRemarks, this.cmbDelivery, this.cmbDetail, this.numQuantity, this.txtRemarks, this.btnCancel, this.btnSave });
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(790, 490);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.CancelButton = this.btnCancel;
            this.Name = "ReplacementForm";
            this.Text = "Request Replacement";
            ((System.ComponentModel.ISupportInitialize)this.numQuantity).EndInit();
            this.lblTitle.Name = "lblTitle";
this.lblDelivery.Name = "lblDelivery";
this.lblDetail.Name = "lblDetail";
this.lblSummary.Name = "lblSummary";
this.lblQty.Name = "lblQty";
this.lblRemarks.Name = "lblRemarks";
this.cmbDelivery.Name = "cmbDelivery";
this.cmbDetail.Name = "cmbDetail";
this.numQuantity.Name = "numQuantity";
this.txtRemarks.Name = "txtRemarks";
this.btnSave.Name = "btnSave";
this.btnCancel.Name = "btnCancel";
this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
