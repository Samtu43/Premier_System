namespace Premier_System
{
    partial class ReplenishmentRevisionDetailsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle, lblMeta, lblEmpty;
        private System.Windows.Forms.Label txtPurchasing;
        private System.Windows.Forms.DataGridView dgvChanges;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.FlowLayoutPanel remarksLayout;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblMeta = new System.Windows.Forms.Label();
            this.lblEmpty = new System.Windows.Forms.Label();
            this.txtPurchasing = new System.Windows.Forms.Label();
            this.dgvChanges = new System.Windows.Forms.DataGridView();
            this.btnClose = new Premier_System.PremierButton();
            this.remarksLayout = new System.Windows.Forms.FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)this.dgvChanges).BeginInit();
            this.SuspendLayout();
            this.lblTitle.Text = "Revision details";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.SetBounds(24, 20, 740, 40);
            this.lblMeta.SetBounds(26, 64, 740, 24);
            this.lblMeta.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblMeta.AutoEllipsis = true;
            this.dgvChanges.SetBounds(24, 104, 752, 220);
            this.dgvChanges.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvChanges.AllowUserToAddRows = this.dgvChanges.AllowUserToDeleteRows = false;
            this.dgvChanges.ReadOnly = true;
            this.dgvChanges.RowHeadersVisible = false;
            this.dgvChanges.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChanges.Name = "dgvChanges";
            this.lblEmpty.Text = "No quantity changes";
            this.lblEmpty.SetBounds(40, 160, 680, 24);
            this.lblEmpty.Visible = false;
            this.remarksLayout.SetBounds(24, 340, 752, 150);
            this.remarksLayout.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.remarksLayout.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.remarksLayout.WrapContents = false;
            this.remarksLayout.AutoScroll = true;
            this.txtPurchasing.AutoSize = true;
            this.txtPurchasing.UseMnemonic = false;
            this.txtPurchasing.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.remarksLayout.Controls.AddRange(new System.Windows.Forms.Control[] { this.txtPurchasing });
            this.btnClose.Text = "Close";
            this.btnClose.SetBounds(646, 510, 130, 38);
            this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CancelButton = this.btnClose;
            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblTitle, this.lblMeta, this.dgvChanges, this.lblEmpty, this.remarksLayout, this.btnClose });
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ClientSize = new System.Drawing.Size(800, 572);
            this.MinimumSize = new System.Drawing.Size(650, 520);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ShowInTaskbar = false;
            this.Text = "Revision details";
            ((System.ComponentModel.ISupportInitialize)this.dgvChanges).EndInit();
            this.ResumeLayout(false);
        }
    }
}
