namespace Premier_System
{
    partial class SupplierForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.GroupBox grpSupplier;
        private System.Windows.Forms.Label lblSupplierCode;
        private System.Windows.Forms.Label lblSupplierName;
        private System.Windows.Forms.Label lblContactPerson;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtSupplierCode;
        private System.Windows.Forms.TextBox txtSupplierName;
        private System.Windows.Forms.TextBox txtContactPerson;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.CheckBox chkIsActive;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.grpSupplier = new System.Windows.Forms.GroupBox();
            this.lblSupplierCode = new System.Windows.Forms.Label();
            this.lblSupplierName = new System.Windows.Forms.Label();
            this.lblContactPerson = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtSupplierCode = new System.Windows.Forms.TextBox();
            this.txtSupplierName = new System.Windows.Forms.TextBox();
            this.txtContactPerson = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.chkIsActive = new System.Windows.Forms.CheckBox();
            this.btnSave = new Premier_System.PremierButton();
            this.btnCancel = new Premier_System.PremierButton();
            this.headerPanel.SuspendLayout();
            this.grpSupplier.SuspendLayout();
            this.SuspendLayout();
            //
            // headerPanel
            //
            this.headerPanel.BackColor = System.Drawing.Color.White;
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Controls.Add(this.lblSubtitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1100, 104);
            this.headerPanel.TabIndex = 0;
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTitle.Location = new System.Drawing.Point(28, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(287, 38);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Supplier Information";
            //
            // lblSubtitle
            //
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblSubtitle.Location = new System.Drawing.Point(31, 62);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(330, 19);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Enter the supplier company and contact details";
            //
            // grpSupplier
            //
            this.grpSupplier.BackColor = System.Drawing.Color.White;
            this.grpSupplier.Controls.Add(this.lblSupplierCode);
            this.grpSupplier.Controls.Add(this.lblSupplierName);
            this.grpSupplier.Controls.Add(this.lblContactPerson);
            this.grpSupplier.Controls.Add(this.lblPhone);
            this.grpSupplier.Controls.Add(this.lblEmail);
            this.grpSupplier.Controls.Add(this.lblAddress);
            this.grpSupplier.Controls.Add(this.txtSupplierCode);
            this.grpSupplier.Controls.Add(this.txtSupplierName);
            this.grpSupplier.Controls.Add(this.txtContactPerson);
            this.grpSupplier.Controls.Add(this.txtPhone);
            this.grpSupplier.Controls.Add(this.txtEmail);
            this.grpSupplier.Controls.Add(this.txtAddress);
            this.grpSupplier.Controls.Add(this.chkIsActive);
            this.grpSupplier.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpSupplier.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.grpSupplier.Location = new System.Drawing.Point(28, 126);
            this.grpSupplier.Name = "grpSupplier";
            this.grpSupplier.Padding = new System.Windows.Forms.Padding(14);
            this.grpSupplier.Size = new System.Drawing.Size(1044, 498);
            this.grpSupplier.TabIndex = 1;
            this.grpSupplier.TabStop = false;
            this.grpSupplier.Text = "Supplier Details";
            //
            // Labels
            //
            this.lblSupplierCode.AutoSize = true;
            this.lblSupplierCode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSupplierCode.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblSupplierCode.Location = new System.Drawing.Point(24, 48);
            this.lblSupplierCode.Name = "lblSupplierCode";
            this.lblSupplierCode.Text = "Supplier Code";
            this.lblSupplierName.AutoSize = true;
            this.lblSupplierName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSupplierName.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblSupplierName.Location = new System.Drawing.Point(364, 48);
            this.lblSupplierName.Name = "lblSupplierName";
            this.lblSupplierName.Text = "Supplier Name";
            this.lblContactPerson.AutoSize = true;
            this.lblContactPerson.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblContactPerson.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblContactPerson.Location = new System.Drawing.Point(704, 48);
            this.lblContactPerson.Name = "lblContactPerson";
            this.lblContactPerson.Text = "Contact Person";
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblPhone.Location = new System.Drawing.Point(24, 144);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Text = "Phone";
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblEmail.Location = new System.Drawing.Point(364, 144);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Text = "Email";
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblAddress.Location = new System.Drawing.Point(24, 240);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Text = "Address";
            //
            // Text fields
            //
            this.txtSupplierCode.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSupplierCode.Location = new System.Drawing.Point(24, 74);
            this.txtSupplierCode.Name = "txtSupplierCode";
            this.txtSupplierCode.Size = new System.Drawing.Size(300, 25);
            this.txtSupplierCode.TabIndex = 0;
            this.txtSupplierName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSupplierName.Location = new System.Drawing.Point(364, 74);
            this.txtSupplierName.Name = "txtSupplierName";
            this.txtSupplierName.Size = new System.Drawing.Size(300, 25);
            this.txtSupplierName.TabIndex = 1;
            this.txtContactPerson.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtContactPerson.Location = new System.Drawing.Point(704, 74);
            this.txtContactPerson.Name = "txtContactPerson";
            this.txtContactPerson.Size = new System.Drawing.Size(300, 25);
            this.txtContactPerson.TabIndex = 2;
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPhone.Location = new System.Drawing.Point(24, 170);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(300, 25);
            this.txtPhone.TabIndex = 3;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.Location = new System.Drawing.Point(364, 170);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(640, 25);
            this.txtEmail.TabIndex = 4;
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAddress.Location = new System.Drawing.Point(24, 266);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAddress.Size = new System.Drawing.Size(980, 150);
            this.txtAddress.TabIndex = 5;
            //
            // chkIsActive
            //
            this.chkIsActive.AutoSize = true;
            this.chkIsActive.Checked = true;
            this.chkIsActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIsActive.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.chkIsActive.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.chkIsActive.Location = new System.Drawing.Point(24, 435);
            this.chkIsActive.Name = "chkIsActive";
            this.chkIsActive.Size = new System.Drawing.Size(120, 21);
            this.chkIsActive.TabIndex = 6;
            this.chkIsActive.Text = "Active Supplier";
            this.chkIsActive.UseVisualStyleBackColor = true;
            //
            // btnSave
            //
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(842, 660);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(210, 38);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Save Supplier";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnCancel
            //
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCancel.Location = new System.Drawing.Point(722, 660);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 38);
            this.btnCancel.TabIndex = 8;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // SupplierForm
            //
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(1100, 730);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.grpSupplier);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(950, 650);
            this.Name = "SupplierForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Supplier Information";
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.grpSupplier.ResumeLayout(false);
            this.grpSupplier.PerformLayout();
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
this.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.btnSave.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnSave.ForeColor = System.Drawing.Color.White;
this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnSave.UseVisualStyleBackColor = false;
this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnSave.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 120, 212);
this.btnCancel.BackColor = System.Drawing.Color.FromArgb(222, 236, 249);
this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
this.btnCancel.UseVisualStyleBackColor = false;
this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.btnCancel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(199, 224, 244);
this.txtSupplierCode.BackColor = System.Drawing.Color.White;
this.txtSupplierCode.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.txtSupplierName.BackColor = System.Drawing.Color.White;
this.txtSupplierName.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.txtContactPerson.BackColor = System.Drawing.Color.White;
this.txtContactPerson.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.txtPhone.BackColor = System.Drawing.Color.White;
this.txtPhone.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.txtEmail.BackColor = System.Drawing.Color.White;
this.txtEmail.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
this.txtAddress.BackColor = System.Drawing.Color.White;
this.txtAddress.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
                        this.headerPanel.BackColor = System.Drawing.Color.White;
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(88, 101, 121);
            this.grpSupplier.BackColor = System.Drawing.Color.White;
            this.lblSupplierCode.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblSupplierName.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblContactPerson.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(24, 35, 56);
            this.txtSupplierCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSupplierName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtContactPerson.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);

            this.ResumeLayout(false);
        }
    }
}
