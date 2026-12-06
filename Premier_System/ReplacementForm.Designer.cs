namespace Premier_System
{
    partial class ReplacementForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle, lblSubtitle, lblDelivery, lblSummary, lblQty, lblRemarks;
        private System.Windows.Forms.Label lblEligibilityTitle, lblEligibilityStatus, lblQuantityHint;
        private System.Windows.Forms.Panel pnlSelection, pnlEligibility, pnlQuantity;
        private System.Windows.Forms.ComboBox cmbDelivery;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.Button btnSave, btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblDelivery = new System.Windows.Forms.Label();
            this.lblSummary = new System.Windows.Forms.Label();
            this.lblQty = new System.Windows.Forms.Label();
            this.lblRemarks = new System.Windows.Forms.Label();
            this.lblEligibilityTitle = new System.Windows.Forms.Label();
            this.lblEligibilityStatus = new System.Windows.Forms.Label();
            this.lblQuantityHint = new System.Windows.Forms.Label();
            this.pnlSelection = new System.Windows.Forms.Panel();
            this.pnlEligibility = new System.Windows.Forms.Panel();
            this.pnlQuantity = new System.Windows.Forms.Panel();
            this.cmbDelivery = new System.Windows.Forms.ComboBox();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.btnSave = new Premier_System.PremierButton();
            this.btnCancel = new Premier_System.PremierButton();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            this.SuspendLayout();

            this.lblTitle.SetBounds(28, 22, 820, 38);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = Premier_System.PremierTheme.Ink;
            this.lblTitle.Text = "Request replacement or shortage";
            this.lblSubtitle.SetBounds(30, 62, 820, 28);
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = Premier_System.PremierTheme.Muted;
            this.lblSubtitle.Text = "Choose a delivery number with damage or shortage and request the remaining eligible quantity.";
            this.lblSubtitle.AutoEllipsis = true;

            this.pnlSelection.SetBounds(28, 104, 820, 74);
            this.pnlSelection.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlSelection.BackColor = System.Drawing.Color.White;
            this.pnlSelection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDelivery.SetBounds(16, 24, 104, 22);
            this.lblDelivery.Text = "Delivery Number";
            this.lblDelivery.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDelivery.ForeColor = Premier_System.PremierTheme.Ink;
            this.cmbDelivery.SetBounds(132, 20, 668, 28);
            this.cmbDelivery.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.cmbDelivery.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.pnlSelection.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblDelivery, this.cmbDelivery });

            this.pnlEligibility.SetBounds(28, 192, 820, 136);
            this.pnlEligibility.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlEligibility.BackColor = Premier_System.PremierTheme.SkyTint;
            this.pnlEligibility.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblEligibilityTitle.SetBounds(16, 12, 260, 20);
            this.lblEligibilityTitle.Text = "ISSUE AND REQUEST SUMMARY";
            this.lblEligibilityTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblEligibilityTitle.ForeColor = Premier_System.PremierTheme.Muted;
            this.lblEligibilityStatus.SetBounds(640, 8, 160, 28);
            this.lblEligibilityStatus.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblEligibilityStatus.Text = "Select a delivery";
            this.lblEligibilityStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEligibilityStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSummary.SetBounds(16, 38, 784, 88);
            this.lblSummary.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblSummary.Text = "Select a delivery number to review its issue quantities and request progress.";
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSummary.ForeColor = Premier_System.PremierTheme.Ink;
            this.lblSummary.AutoEllipsis = true;
            this.pnlEligibility.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblEligibilityTitle, this.lblEligibilityStatus, this.lblSummary });

            this.pnlQuantity.SetBounds(28, 342, 820, 70);
            this.pnlQuantity.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlQuantity.BackColor = System.Drawing.Color.White;
            this.pnlQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblQty.SetBounds(16, 22, 110, 22);
            this.lblQty.Text = "Request quantity";
            this.lblQty.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblQty.ForeColor = Premier_System.PremierTheme.Ink;
            this.numQuantity.SetBounds(132, 18, 150, 30);
            this.numQuantity.Minimum = 0;
            this.numQuantity.Maximum = 0;
            this.numQuantity.Enabled = false;
            this.numQuantity.ThousandsSeparator = true;
            this.lblQuantityHint.SetBounds(298, 22, 500, 22);
            this.lblQuantityHint.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblQuantityHint.Text = "Choose an eligible delivery issue to set a request quantity.";
            this.lblQuantityHint.ForeColor = Premier_System.PremierTheme.Muted;
            this.pnlQuantity.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblQty, this.numQuantity, this.lblQuantityHint });

            this.lblRemarks.SetBounds(28, 428, 320, 22);
            this.lblRemarks.Text = "Remarks (optional)";
            this.lblRemarks.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRemarks.ForeColor = Premier_System.PremierTheme.Ink;
            this.txtRemarks.SetBounds(28, 454, 820, 82);
            this.txtRemarks.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtRemarks.Multiline = true;
            this.txtRemarks.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemarks.MaxLength = 255;
            this.btnCancel.SetBounds(572, 554, 126, 38);
            this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnSave.SetBounds(712, 554, 136, 38);
            this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnSave.Text = "Submit Request";
            this.btnSave.Enabled = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblTitle, this.lblSubtitle, this.pnlSelection, this.pnlEligibility, this.pnlQuantity, this.lblRemarks, this.txtRemarks, this.btnCancel, this.btnSave });
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(880, 680);
            this.MinimumSize = new System.Drawing.Size(880, 680);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.CancelButton = this.btnCancel;
            this.Name = "ReplacementForm";
            this.Text = "Request Replacement";
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
