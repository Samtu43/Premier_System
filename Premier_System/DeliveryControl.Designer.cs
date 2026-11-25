namespace Premier_System
{
    public sealed partial class DeliveryControl
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            this.title = new System.Windows.Forms.Label();
            this.sub = new System.Windows.Forms.Label();
            this.receiving = new Premier_System.PremierButton();
            this.replacements = new Premier_System.PremierButton();
            this.section = new System.Windows.Forms.Label();
            this.add = new Premier_System.PremierButton();
            this.grid = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            this.title.Name = "title";
            this.title.SetBounds(28, 24, 600, 38);
            this.Controls.Add(this.title);
            this.sub.Name = "sub";
            this.sub.SetBounds(28, 65, 600, 24);
            this.Controls.Add(this.sub);
            this.receiving.Name = "receiving";
            this.receiving.SetBounds(28, 102, 150, 38);
            this.Controls.Add(this.receiving);
            this.replacements.Name = "replacements";
            this.replacements.SetBounds(186, 102, 150, 38);
            this.Controls.Add(this.replacements);
            this.section.Name = "section";
            this.section.SetBounds(28, 166, 600, 28);
            this.Controls.Add(this.section);
            this.add.Name = "add";
            this.add.SetBounds(810, 156, 202, 38);
            this.Controls.Add(this.add);
            this.grid.Name = "grid";
            this.grid.SetBounds(28, 210, 984, 510);
            this.Controls.Add(this.grid);
            this.title.Text = "Delivery";
            this.title.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.sub.Text = "Receive supplier deliveries and track replacement requests.";
            this.receiving.Text = "Receive Delivery";
            this.replacements.Text = "Follow-ups";
            this.section.Text = "Receive Delivery";
            this.section.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.add.Text = "+ Receive Delivery";
            this.add.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.add.Click += new System.EventHandler(this.Add);
            this.grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grid.ReadOnly = true;
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.RowHeadersVisible = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.None;
            this.grid.RowTemplate.Height = 38;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.MultiSelect = false;
            this.grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Details);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Size = new System.Drawing.Size(1040, 750);
            this.MinimumSize = new System.Drawing.Size(700, 440);
            this.Name = "DeliveryControl";
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
        }
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.Label sub;
        private System.Windows.Forms.Button receiving;
        private System.Windows.Forms.Button replacements;
        private System.Windows.Forms.Label section;
        private System.Windows.Forms.Button add;
        private System.Windows.Forms.DataGridView grid;
    }
}
