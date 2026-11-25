namespace Premier_System
{
    partial class DeliveryFollowupForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle, lblReason, lblHint;
        private System.Windows.Forms.TextBox txtSummary, txtCancelReason;
        private System.Windows.Forms.DataGridView dgvReceipts;
        private System.Windows.Forms.Button btnReceive, btnCancelRemaining, btnClose;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblReason = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.txtSummary = new System.Windows.Forms.TextBox();
            this.txtCancelReason = new System.Windows.Forms.TextBox();
            this.dgvReceipts = new System.Windows.Forms.DataGridView();
            this.btnReceive = new Premier_System.PremierButton();
            this.btnCancelRemaining = new Premier_System.PremierButton();
            this.btnClose = new Premier_System.PremierButton();
            ((System.ComponentModel.ISupportInitialize)this.dgvReceipts).BeginInit();
            this.SuspendLayout();
            this.lblTitle.SetBounds(24, 20, 900, 38);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Text = "Delivery follow-up";
            this.txtSummary.SetBounds(24, 74, 912, 180);
            this.txtSummary.Multiline = this.txtSummary.ReadOnly = true;
            this.txtSummary.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSummary.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvReceipts.SetBounds(24, 270, 912, 210);
            this.dgvReceipts.ReadOnly = true;
            this.dgvReceipts.AllowUserToAddRows = this.dgvReceipts.AllowUserToDeleteRows = false;
            this.dgvReceipts.RowHeadersVisible = false;
            this.dgvReceipts.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblReason.SetBounds(24, 492, 400, 22);
            this.lblReason.Text = "Cancellation reason (required to cancel the balance)";
            this.lblReason.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.txtCancelReason.SetBounds(24, 518, 912, 26);
            this.txtCancelReason.MaxLength = 255;
            this.txtCancelReason.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblHint.SetBounds(24, 550, 912, 30);
            this.lblHint.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.btnReceive.SetBounds(24, 590, 190, 38);
            this.btnReceive.Text = "Receive Replacement";
            this.btnReceive.Enabled = false;
            this.btnCancelRemaining.SetBounds(230, 590, 190, 38);
            this.btnCancelRemaining.Text = "Cancel Remaining";
            this.btnCancelRemaining.Enabled = false;
            this.btnClose.SetBounds(806, 590, 130, 38);
            this.btnClose.Text = "Close";
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnReceive.Anchor = this.btnCancelRemaining.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblTitle, this.txtSummary, this.dgvReceipts, this.lblReason, this.txtCancelReason, this.lblHint, this.btnReceive, this.btnCancelRemaining, this.btnClose });
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(960, 650);
            this.MinimumSize = new System.Drawing.Size(850, 560);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.CancelButton = this.btnClose;
            this.Text = "Delivery Follow-up";
            ((System.ComponentModel.ISupportInitialize)this.dgvReceipts).EndInit();
            this.lblTitle.Name = "lblTitle";
this.lblReason.Name = "lblReason";
this.lblHint.Name = "lblHint";
this.txtSummary.Name = "txtSummary";
this.txtCancelReason.Name = "txtCancelReason";
this.dgvReceipts.Name = "dgvReceipts";
this.btnReceive.Name = "btnReceive";
this.btnCancelRemaining.Name = "btnCancelRemaining";
this.btnClose.Name = "btnClose";
this.Name = "DeliveryFollowupForm";
this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
