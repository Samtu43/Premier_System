using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class RequisitionForm : Form
    {
        private TableLayoutPanel formLayout;
        private Panel contentPanel;
        private Panel actionsPanel;
        private TableLayoutPanel actionsLayout;

        public RequisitionForm()
        {
            InitializeComponent();
            BuildResponsiveLayout();
            ApplyDashboardStyle();
        }

        private void BuildResponsiveLayout()
        {
            // Move the existing controls into layout containers. The controls themselves
            // are retained so their names, bindings, and event handlers remain intact.
            contentPanel = new Panel
            {
                Name = "pnlScrollableContent",
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = BackColor,
                Margin = Padding.Empty
            };

            actionsPanel = new Panel
            {
                Name = "pnlActions",
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(S(12), S(8), S(12), S(8)),
                Margin = Padding.Empty
            };

            actionsLayout = new TableLayoutPanel
            {
                Name = "tlpActions",
                Dock = DockStyle.Fill,
                ColumnCount = 5,
                RowCount = 1,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize
            };
            actionsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            actionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
            actionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27F));
            actionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17F));
            actionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21F));
            actionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21F));

            AddActionButton(btnClose, 0);
            AddActionButton(btnCancelRequisition, 1);
            AddActionButton(btnPrint, 2);
            AddActionButton(btnResubmit, 3);
            AddActionButton(btnSubmit, 4);
            actionsPanel.Controls.Add(actionsLayout);

            // Reparent the section controls. Existing section contents and behavior stay intact.
            contentPanel.Controls.Add(lblFormTitle);
            contentPanel.Controls.Add(pnlDetails);
            contentPanel.Controls.Add(panel1);
            contentPanel.Controls.Add(panel2);
            contentPanel.Controls.Add(panel3);

            formLayout = new TableLayoutPanel
            {
                Name = "tlpFormLayout",
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize
            };
            formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, S(64)));
            formLayout.Controls.Add(contentPanel, 0, 0);
            formLayout.Controls.Add(actionsPanel, 0, 1);

            Controls.Clear();
            Controls.Add(formLayout);

            lblFormTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            pnlDetails.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            pnlDetails.Padding = new Padding(0);
            panel1.Padding = new Padding(0);
            panel2.Padding = new Padding(0);
            panel3.Padding = new Padding(0);

            // Keep detail fields aligned while the section grows or shrinks horizontally.
            txtRequisitionNo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtRequestDate.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtRequestor.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboDepartment.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPurpose.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            dgvItems.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            dataGridView2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

            contentPanel.Resize += (sender, e) => LayoutSections();
            DpiChanged += (sender, e) =>
            {
                formLayout.RowStyles[1].Height = S(64);
                LayoutSections();
            };
            LayoutSections();
        }

        private void AddActionButton(Button button, int column)
        {
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(S(4));
            button.MinimumSize = new Size(0, S(34));
            actionsLayout.Controls.Add(button, column, 0);
        }

        private void LayoutSections()
        {
            if (contentPanel == null || contentPanel.IsDisposed) return;

            var sideMargin = S(20);
            var sectionGap = S(12);
            var sectionWidth = Math.Max(S(700), contentPanel.ClientSize.Width - sideMargin * 2);
            var left = sideMargin;
            var y = S(16);

            lblFormTitle.Location = new Point(left, y);
            y += S(42);

            pnlDetails.SetBounds(left, y, sectionWidth, S(243));
            LayoutDetails(sectionWidth);
            y += pnlDetails.Height + sectionGap;

            panel1.SetBounds(left, y, sectionWidth, S(216));
            LayoutItems(sectionWidth);
            y += panel1.Height + sectionGap;

            panel2.SetBounds(left, y, sectionWidth, S(112));
            dataGridView1.SetBounds(S(16), S(43), sectionWidth - S(34), S(59));
            y += panel2.Height + sectionGap;

            panel3.SetBounds(left, y, sectionWidth, S(112));
            dataGridView2.SetBounds(S(16), S(43), sectionWidth - S(34), S(59));
        }

        private void LayoutDetails(int sectionWidth)
        {
            var left = S(15);
            var gap = S(12);
            var contentWidth = sectionWidth - left * 2 - gap * 2;
            var columnWidth = contentWidth / 3;
            var x1 = left;
            var x2 = x1 + columnWidth + gap;
            var x3 = x2 + columnWidth + gap;
            var lastWidth = sectionWidth - left - x3;

            lblRequisitionNo.Location = new Point(x1, S(49));
            txtRequisitionNo.SetBounds(x1, S(66), columnWidth, S(23));
            lblRequestDate.Location = new Point(x2, S(49));
            txtRequestDate.SetBounds(x2, S(66), columnWidth, S(23));
            lblRequestor.Location = new Point(x3, S(49));
            txtRequestor.SetBounds(x3, S(66), lastWidth, S(23));

            lblDepartment.Location = new Point(left, S(100));
            cboDepartment.SetBounds(left, S(115), sectionWidth - left * 2, S(24));
            lblPurpose.Location = new Point(left, S(150));
            txtPurpose.SetBounds(left, S(165), sectionWidth - left * 2, S(64));
        }

        private void LayoutItems(int sectionWidth)
        {
            var left = S(15);
            var gap = S(8);
            var quantityWidth = S(72);
            var addWidth = S(84);
            var removeWidth = S(96);
            var itemWidth = sectionWidth - left * 2 - quantityWidth - addWidth - removeWidth - gap * 3;
            itemWidth = Math.Max(S(180), itemWidth);

            label6.Location = new Point(left, S(49));
            cboItem.SetBounds(left, S(66), itemWidth, S(24));
            label5.Location = new Point(left + itemWidth + gap, S(49));
            txtQuantity.SetBounds(left + itemWidth + gap, S(66), quantityWidth, S(24));
            btnAddItem.SetBounds(left + itemWidth + gap + quantityWidth + gap, S(62), addWidth, S(32));
            btnRemoveItem.SetBounds(left + itemWidth + gap + quantityWidth + gap + addWidth + gap, S(62), removeWidth, S(32));
            dgvItems.SetBounds(left, S(104), sectionWidth - left * 2, S(98));
        }

        private int S(int logicalPixels)
        {
            return (int)Math.Round(logicalPixels * DeviceDpi / 96.0);
        }

        private void ApplyDashboardStyle()
        {
            var slate = Color.FromArgb(43, 53, 61);
            var blue = Color.FromArgb(43, 83, 125);
            BackColor = Color.FromArgb(251, 244, 238);
            Font = new Font("Microsoft Sans Serif", 9F);

            lblFormTitle.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            lblFormTitle.ForeColor = slate;

            foreach (var card in new[] { pnlDetails, panel1, panel2, panel3 })
            {
                card.BackColor = Color.White;
                card.BorderStyle = BorderStyle.FixedSingle;
            }

            foreach (var heading in new[] { lblRequestDetails, lblItemsRequested, label13, label14 })
            {
                heading.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
                heading.ForeColor = blue;
            }

            foreach (var label in new[] { lblRequisitionNo, lblRequestDate, lblRequestor, lblDepartment, lblPurpose, label5, label6 })
            {
                label.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
                label.ForeColor = Color.FromArgb(83, 93, 100);
            }

            StyleGrid(dgvItems);
            StyleGrid(dataGridView1);
            StyleGrid(dataGridView2);

            StyleButton(btnSubmit, blue, Color.White);
            StyleButton(btnResubmit, blue, Color.White);
            StyleButton(btnAddItem, blue, Color.White);
            StyleButton(btnRemoveItem, Color.FromArgb(232, 239, 246), slate);
            StyleButton(btnClose, Color.FromArgb(232, 239, 246), slate);
            StyleButton(btnCancelRequisition, Color.FromArgb(232, 239, 246), slate);
            StyleButton(btnPrint, Color.FromArgb(232, 239, 246), slate);
        }

        private void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(43, 83, 125);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 239, 246);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(43, 53, 61);
        }

        private void StyleButton(Button button, Color background, Color foreground)
        {
            button.BackColor = background;
            button.ForeColor = foreground;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.UseVisualStyleBackColor = false;
            button.Resize += (sender, e) => SetRoundedRegion(button);
            SetRoundedRegion(button);
        }

        private static void SetRoundedRegion(Control control)
        {
            if (control.Width < 2 || control.Height < 2) return;
            var diameter = Math.Min(12, control.Height);
            using (var path = new GraphicsPath())
            {
                var bounds = new Rectangle(0, 0, control.Width, control.Height);
                path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
                path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
                path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
                path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();
                var oldRegion = control.Region;
                control.Region = new Region(path);
                if (oldRegion != null) oldRegion.Dispose();
            }
        }
    }
}
