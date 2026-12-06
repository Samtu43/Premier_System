using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Premier_System
{
    internal static class PremierTheme
    {
        internal static readonly Color Canvas = Color.FromArgb(244, 246, 249);
        internal static readonly Color Surface = Color.White;
        internal static readonly Color Ink = Color.FromArgb(24, 35, 56);
        internal static readonly Color Muted = Color.FromArgb(88, 101, 121);
        internal static readonly Color Accent = Color.FromArgb(21, 91, 181);
        internal static readonly Color DarkAccent = Color.FromArgb(16, 75, 153);
        internal static readonly Color ActiveAccent = Color.FromArgb(226, 237, 252);
        internal static readonly Color SteelAccent = Color.FromArgb(248, 250, 252);
        internal static readonly Color HoverAccent = Color.FromArgb(240, 244, 249);
        internal static readonly Color SkyTint = Color.FromArgb(237, 244, 255);
        internal static readonly Color SelectionTint = Color.FromArgb(237, 243, 250);
        internal static readonly Color Border = Color.FromArgb(220, 227, 237);
        internal static readonly Color GridHeader = Color.White;
        internal static readonly Color Success = Color.FromArgb(37, 100, 67);
        internal static readonly Color Warning = Color.FromArgb(134, 81, 0);
        internal static readonly Color Danger = Color.FromArgb(152, 43, 55);

        private static readonly ConditionalWeakTable<Control, object> styled =
            new ConditionalWeakTable<Control, object>();
        private static readonly Font HeaderFont = new Font("Segoe UI", 8F, FontStyle.Bold);

        internal static Image Asset(string name)
        {
            return Properties.Resources.ResourceManager.GetObject(name) as Image;
        }

        internal static void Apply(Control root)
        {
            ApplyPalette(root);
        }

        internal static void ApplyPalette(Control root)
        {
            if (root == null) return;
            root.ForeColor = Ink;
            if (root is Form || root is UserControl) root.BackColor = Canvas;
            StyleControl(root);
            foreach (Control child in root.Controls) ApplyPalette(child);
        }

        private static bool Once(Control control)
        {
            object marker;
            if (styled.TryGetValue(control, out marker)) return false;
            styled.Add(control, new object());
            return true;
        }

        private static void StyleControl(Control control)
        {
            string name = control.Name.ToLowerInvariant();
            var panel = control as Panel;
            if (panel != null)
            {
                panel.BackColor = Surface;
                if (name.Contains("canvas") || name == "pnlcontent") panel.BackColor = Canvas;
                if (panel.BorderStyle == BorderStyle.FixedSingle)
                {
                    panel.BorderStyle = BorderStyle.None;
                    if (Once(panel)) panel.Paint += Surface_Paint;
                }
            }
            if (control is GroupBox) control.BackColor = Surface;
            var label = control as Label;
            if (label != null)
            {
                label.ForeColor = name.Contains("hint") || name.Contains("subtitle") ||
                    name.Contains("notice") ? Muted : Ink;
                if (name.Contains("subtitle") && label.Font.Size > 12)
                    label.Font = new Font("Segoe UI", 9F);
            }
            if (control is TextBox || control is ComboBox || control is NumericUpDown ||
                control is DateTimePicker || control is RichTextBox)
            {
                control.BackColor = Surface;
                control.ForeColor = Ink;
            }
            var button = control as Button;
            if (button != null) StyleButton(button);
            var grid = control as DataGridView;
            if (grid != null) StyleGrid(grid);
        }

        internal static void StyleButton(Button button)
        {
            string text = button.Text.ToLowerInvariant();
            bool primary = text.Contains("save") || text.Contains("submit") ||
                text.Contains("confirm") || text.StartsWith("+") ||
                text == "sign in" || text == "receive" || text.StartsWith("create") ||
                text == "add item" || text == "add category" || text == "request replenishment";
            button.FlatStyle = FlatStyle.Flat;
            button.UseVisualStyleBackColor = false;
            button.BackColor = primary ? Accent : Surface;
            button.ForeColor = primary ? Color.White : Ink;
            button.FlatAppearance.BorderColor = primary ? Accent : Border;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.MouseOverBackColor = primary ? DarkAccent : HoverAccent;
            button.FlatAppearance.MouseDownBackColor = primary ? Color.FromArgb(12, 61, 127) : ActiveAccent;
            button.Cursor = Cursors.Hand;
            if (Once(button))
            {
                button.Resize += Rounded_Resize;
                button.Paint += Button_Paint;
                Round(button, 8);
            }
        }

        private static void Button_Paint(object sender, PaintEventArgs e)
        {
            var button = (Button)sender;
            if (!button.Focused) return;
            var bounds = button.ClientRectangle;
            bounds.Inflate(-4, -4);
            ControlPaint.DrawFocusRectangle(e.Graphics, bounds);
        }

        private static void Surface_Paint(object sender, PaintEventArgs e)
        {
            var control = (Control)sender;
            if (control.Width < 2 || control.Height < 2) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = RoundedPath(new Rectangle(0, 0, control.Width - 1, control.Height - 1), 10))
            using (var pen = new Pen(Border))
                e.Graphics.DrawPath(pen, path);
        }

        internal static GraphicsPath RoundedPath(Rectangle bounds, int radius)
        {
            int diameter = Math.Max(1, Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height)));
            var path = new GraphicsPath();
            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        internal static void Round(Control control, int radius)
        {
            if (control.Width < 2 || control.Height < 2) return;
            using (var path = RoundedPath(control.ClientRectangle, radius))
            {
                var oldRegion = control.Region;
                control.Region = new Region(path);
                if (oldRegion != null) oldRegion.Dispose();
            }
        }

        private static void Rounded_Resize(object sender, EventArgs e)
        {
            Round((Control)sender, 8);
        }

        internal static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Surface;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Color.FromArgb(230, 234, 240);
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersDefaultCellStyle.BackColor = GridHeader;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Surface;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.Black;
            grid.ColumnHeadersDefaultCellStyle.Font = HeaderFont;
            grid.ColumnHeadersHeight = Math.Max(38, grid.ColumnHeadersHeight);
            grid.DefaultCellStyle.BackColor = Surface;
            grid.DefaultCellStyle.ForeColor = Ink;
            grid.DefaultCellStyle.SelectionBackColor = SelectionTint;
            grid.DefaultCellStyle.SelectionForeColor = Ink;
            grid.DefaultCellStyle.Padding = new Padding(5, 3, 5, 3);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Surface;
            grid.RowTemplate.Height = Math.Max(34, grid.RowTemplate.Height);
            if (!Once(grid)) return;
            grid.ColumnAdded += (sender, e) => e.Column.HeaderText = e.Column.HeaderText.ToUpperInvariant();
            grid.DataBindingComplete += (sender, e) =>
            {
                foreach (DataGridViewColumn column in grid.Columns)
                    column.HeaderText = column.HeaderText.ToUpperInvariant();
            };
            foreach (DataGridViewColumn column in grid.Columns)
                column.HeaderText = column.HeaderText.ToUpperInvariant();
            grid.CellPainting += Grid_CellPainting;
        }

        private sealed class RowHoverState
        {
            internal DataGridViewRow Row;
        }
        private static readonly ConditionalWeakTable<DataGridView, RowHoverState> hoverRows =
            new ConditionalWeakTable<DataGridView, RowHoverState>();

        internal static void EnableRowHover(DataGridView grid)
        {
            RowHoverState existing;
            if (hoverRows.TryGetValue(grid, out existing)) return;
            var state = new RowHoverState();
            hoverRows.Add(grid, state);
            Action<DataGridViewRow> update = row =>
            {
                if (state.Row == row) return;
                var previous = state.Row;
                state.Row = row;
                if (previous != null && previous.DataGridView == grid && previous.Index >= 0)
                    grid.InvalidateRow(previous.Index);
                if (row != null && row.Index >= 0) grid.InvalidateRow(row.Index);
                grid.Cursor = row == null ? Cursors.Default : Cursors.Hand;
            };
            grid.MouseMove += (sender, e) =>
            {
                int index = grid.HitTest(e.X, e.Y).RowIndex;
                update(index >= 0 && index < grid.Rows.Count && !grid.Rows[index].IsNewRow
                    ? grid.Rows[index] : null);
            };
            grid.MouseLeave += (sender, e) => update(null);
            grid.Scroll += (sender, e) => update(null);
            grid.DataBindingComplete += (sender, e) => update(null);
        }

        internal static bool StatusColors(string text, out Color background, out Color foreground)
        {
            switch ((text ?? "").Trim().ToLowerInvariant())
            {
                case "pending": background = Color.FromArgb(255, 245, 235); foreground = Color.FromArgb(151, 73, 29); break;
                case "approved": case "fulfilled": case "in stock": case "active":
                case "complete": case "completed": case "delivered": case "good": case "within budget":
                    background = Color.FromArgb(237, 248, 239); foreground = Success; break;
                case "reserved": case "open": case "received": case "on order":
                    background = Color.FromArgb(238, 245, 255); foreground = Color.FromArgb(33, 87, 151); break;
                case "for procurement": background = Color.FromArgb(246, 240, 252); foreground = Color.FromArgb(98, 54, 138); break;
                case "partially fulfilled": background = Color.FromArgb(237, 249, 247); foreground = Color.FromArgb(34, 101, 96); break;
                case "for revision": case "returned": case "low stock": case "over budget":
                    background = Color.FromArgb(255, 247, 233); foreground = Warning; break;
                case "cancelled": case "out of stock": case "damaged": case "with damage": case "all damaged":
                    background = Color.FromArgb(253, 241, 241); foreground = Danger; break;
                case "inactive": case "not received": background = Color.FromArgb(241, 243, 245); foreground = Muted; break;
                case "issuance": case "released": case "issued":
                    background = Color.FromArgb(255, 241, 237); foreground = Color.FromArgb(155, 72, 53); break;
                case "adjustment": case "adjusted":
                    background = Color.FromArgb(238, 241, 244); foreground = Color.FromArgb(72, 88, 104); break;
                case "receipt": background = Color.FromArgb(238, 245, 255); foreground = Color.FromArgb(33, 87, 151); break;
                case "partially received": case "partially delivered": case "partial":
                    background = Color.FromArgb(242, 245, 233); foreground = Color.FromArgb(88, 99, 41); break;
                case "replacement pending": case "requested": background = Color.FromArgb(245, 240, 235); foreground = Color.FromArgb(114, 85, 65); break;
                default: background = Surface; foreground = Ink; return false;
            }
            return true;
        }

        internal static void DrawBadge(Graphics graphics, string text, Font font, Rectangle bounds)
        {
            Color background, foreground;
            if (!StatusColors(text, out background, out foreground)) return;
            int width = Math.Min(bounds.Width - 8, TextRenderer.MeasureText(text, font).Width + 12);
            if (width <= 0 || bounds.Height < 8) return;
            var badge = new Rectangle(bounds.X + 4, bounds.Y + (bounds.Height - 25) / 2, width, 25);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = RoundedPath(badge, 6))
            using (var brush = new SolidBrush(background)) graphics.FillPath(brush, path);
            TextRenderer.DrawText(graphics, text, font, badge, foreground,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private static void Grid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            var grid = (DataGridView)sender;
            var column = grid.Columns[e.ColumnIndex];
            RowHoverState hover;
            bool isHovered = hoverRows.TryGetValue(grid, out hover) && hover.Row == grid.Rows[e.RowIndex];
            if (isHovered)
            {
                using (var brush = new SolidBrush(grid.Rows[e.RowIndex].Selected ? ActiveAccent : SkyTint))
                    e.Graphics.FillRectangle(brush, Rectangle.Intersect(e.CellBounds, e.ClipBounds));
            }
            string key = (column.Name + column.DataPropertyName + column.HeaderText).ToLowerInvariant();
            bool statusColumn = key.Contains("status") || key.Contains("movement") || key.Contains("activity") || key.Contains("decision") || key.Contains("condition");
            Color background, foreground;
            string value = Convert.ToString(e.FormattedValue);
            if (!statusColumn || !StatusColors(value, out background, out foreground))
            {
                if (isHovered)
                {
                    e.Paint(e.ClipBounds, DataGridViewPaintParts.ContentForeground | DataGridViewPaintParts.Border |
                        DataGridViewPaintParts.Focus | DataGridViewPaintParts.ErrorIcon);
                    e.Handled = true;
                }
                return;
            }
            string text = Convert.ToString(e.FormattedValue);
            if (grid.Name.IndexOf("replacement", StringComparison.OrdinalIgnoreCase) >= 0 && text == "Pending")
                text = "Replacement Pending";
            if (!StatusColors(text, out background, out foreground)) return;
            if (!isHovered) e.PaintBackground(e.ClipBounds, true);
            DrawBadge(e.Graphics, text, e.CellStyle.Font ?? grid.Font, e.CellBounds);
            e.Paint(e.ClipBounds, DataGridViewPaintParts.Border | DataGridViewPaintParts.Focus);
            e.Handled = true;
        }
    }

}
