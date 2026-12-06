namespace Premier_System
{
    partial class InventoryRecordDetailsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle, lblHint;
        private System.Windows.Forms.TextBox txtHeader;
        private System.Windows.Forms.TabControl tabsDetails;
        private System.Windows.Forms.TabPage tabLines, tabReferences;
        private System.Windows.Forms.DataGridView dgvLines, dgvReferences;
        private System.Windows.Forms.Button btnPrint, btnClose, btnRevise;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.txtHeader = new System.Windows.Forms.TextBox();
            this.tabsDetails = new System.Windows.Forms.TabControl();
            this.tabLines = new System.Windows.Forms.TabPage("Items / Details");
            this.tabReferences = new System.Windows.Forms.TabPage("Linked Documents");
            this.dgvLines = new System.Windows.Forms.DataGridView();
            this.dgvReferences = new System.Windows.Forms.DataGridView();
            this.btnRevise = new Premier_System.PremierButton();
            this.btnRevise.Name = "btnRevise";
            this.btnRevise.Text = "Revise & Resubmit";
            this.btnRevise.UseMnemonic = false;
            this.btnRevise.SetBounds(24, 680, 190, 38);
            this.btnRevise.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnRevise.Visible = false;
            this.Controls.Add(this.btnRevise);
            this.btnPrint = new Premier_System.PremierButton();
            this.btnClose = new Premier_System.PremierButton();
            ((System.ComponentModel.ISupportInitialize)this.dgvLines).BeginInit();
            ((System.ComponentModel.ISupportInitialize)this.dgvReferences).BeginInit();
            this.SuspendLayout();
            this.lblTitle.SetBounds(24, 20, 1000, 38);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Text = "Inventory record details";
            this.txtHeader.SetBounds(24, 74, 1052, 168);
            this.txtHeader.ReadOnly = true;
            this.txtHeader.Multiline = true;
            this.txtHeader.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.tabsDetails.SetBounds(24, 258, 1052, 366);
            this.tabsDetails.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.tabsDetails.Controls.AddRange(new System.Windows.Forms.Control[] { this.tabLines, this.tabReferences });
            this.tabLines.Controls.Add(this.dgvLines);
            this.tabReferences.Controls.Add(this.dgvReferences);
            this.dgvLines.Dock = this.dgvReferences.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLines.ReadOnly = this.dgvReferences.ReadOnly = true;
            this.dgvLines.AllowUserToAddRows = this.dgvReferences.AllowUserToAddRows = false;
            this.dgvLines.AllowUserToDeleteRows = this.dgvReferences.AllowUserToDeleteRows = false;
            this.dgvLines.RowHeadersVisible = this.dgvReferences.RowHeadersVisible = false;
            this.dgvLines.AutoSizeColumnsMode = this.dgvReferences.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.None;
            this.lblHint.SetBounds(24, 641, 1052, 24);
            this.lblHint.Text = "Read-only saved record.";
            this.lblHint.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.btnPrint.SetBounds(748, 680, 180, 38);
            this.btnPrint.Text = "Print Record";
            this.btnPrint.Enabled = false;
            this.btnPrint.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnClose.SetBounds(946, 680, 130, 38);
            this.btnClose.Text = "Close";
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblTitle, this.txtHeader, this.tabsDetails, this.lblHint, this.btnPrint, this.btnClose });
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1100, 740);
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Inventory Record Details";
            this.CancelButton = this.btnClose;
            ((System.ComponentModel.ISupportInitialize)this.dgvLines).EndInit();
            ((System.ComponentModel.ISupportInitialize)this.dgvReferences).EndInit();
            this.lblTitle.Name = "lblTitle";
this.lblHint.Name = "lblHint";
this.txtHeader.Name = "txtHeader";
this.tabsDetails.Name = "tabsDetails";
this.tabLines.Name = "tabLines";
this.tabReferences.Name = "tabReferences";
this.dgvLines.Name = "dgvLines";
this.dgvReferences.Name = "dgvReferences";
this.btnPrint.Name = "btnPrint";
this.btnClose.Name = "btnClose";
this.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
this.lblTitle.AutoEllipsis = true;
this.Name = "InventoryRecordDetailsForm";
this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
