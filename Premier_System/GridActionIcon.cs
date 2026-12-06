using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Premier_System
{
    /// <summary>Shared view and edit actions used in data grids.</summary>
    internal static class GridActionIcon
    {
        private static readonly Image EditImage = CreateEditImage();
        internal static readonly Image ViewImage = CreateViewImage();

        internal static DataGridViewImageColumn CreateViewColumn()
        {
            var column = CreateEditColumn();
            column.Name = "ViewAction";
            column.Image = ViewImage;
            column.Description = "View saved record details";
            return column;
        }

        internal static bool SelectVisibleRow(DataGridView grid, int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= grid.Rows.Count || !grid.Rows[rowIndex].Visible) return false;
            var column = grid.Columns.GetFirstColumn(DataGridViewElementStates.Visible);
            if (column == null) return false;
            grid.CurrentCell = grid.Rows[rowIndex].Cells[column.Index];
            grid.Rows[rowIndex].Selected = true;
            return true;
        }

        internal static void EnableViewAction(DataGridView grid, string columnName, bool showText)
        {
            grid.CellMouseMove += (sender,e) =>
            {
                bool action = e.RowIndex >= 0 && e.ColumnIndex >= 0 && grid.Columns[e.ColumnIndex].Name == columnName;
                if (action && showText)
                    action = grid.Rows[e.RowIndex].Cells[e.ColumnIndex] is DataGridViewLinkCell;
                grid.Cursor = action ? Cursors.Hand : Cursors.Default;
            };
            grid.MouseLeave += (sender,e) => grid.Cursor = Cursors.Default;
            if (!showText) return;
            grid.CellPainting += (sender,e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0 || grid.Columns[e.ColumnIndex].Name != columnName ||
                    !(grid.Rows[e.RowIndex].Cells[e.ColumnIndex] is DataGridViewLinkCell)) return;
                e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground |
                    DataGridViewPaintParts.Border | DataGridViewPaintParts.Focus);
                int iconSize = System.Math.Min(24, e.CellBounds.Height - 4);
                var icon = new Rectangle(e.CellBounds.Left + 5, e.CellBounds.Top + (e.CellBounds.Height-iconSize)/2, iconSize, iconSize);
                var text = new Rectangle(icon.Right + 5, e.CellBounds.Top, System.Math.Max(0,e.CellBounds.Right-icon.Right-8), e.CellBounds.Height);
                e.Graphics.DrawImage(ViewImage, icon);
                TextRenderer.DrawText(e.Graphics, System.Convert.ToString(e.FormattedValue), e.CellStyle.Font, text,
                    Color.FromArgb(21,91,181), TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                e.Handled = true;
            };
        }

        private static Image CreateViewImage()
        {
            var image = new Bitmap(24,24);
            using (var graphics = Graphics.FromImage(image))
            using (var background = new SolidBrush(Color.FromArgb(235,243,255)))
            using (var pen = new Pen(Color.FromArgb(21,91,181),1.5F))
            using (var path = new GraphicsPath())
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.Clear(Color.Transparent);
                graphics.FillEllipse(background,1,1,22,22);
                path.AddBezier(4,12,8,5,16,5,20,12);
                path.AddBezier(20,12,16,19,8,19,4,12);
                graphics.DrawPath(pen,path);
                graphics.DrawEllipse(pen,9,9,6,6);
            }
            return image;
        }


        internal static DataGridViewImageColumn CreateEditColumn()
        {
            return new DataGridViewImageColumn
            {
                Name = "EditAction",
                HeaderText = "",
                Image = EditImage,
                ImageLayout = DataGridViewImageCellLayout.Normal,
                Width = 38,
                MinimumWidth = 38,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter, Padding = new Padding(0), BackColor = Color.White, NullValue = null }
            };
        }

        private static Image CreateEditImage()
        {
            var image = new Bitmap(24, 24);
            using (var graphics = Graphics.FromImage(image))
            using (var background = new SolidBrush(Color.FromArgb(235, 243, 255)))
            using (var pen = new Pen(Color.FromArgb(21, 91, 181), 1.8F))
            using (var fill = new SolidBrush(Color.FromArgb(21, 91, 181)))
            using (var path = new GraphicsPath())
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.Clear(Color.Transparent);
                graphics.FillEllipse(background, 1, 1, 22, 22);
                // Fluent-style edit glyph: tilted pencil, sharpened tip, and short baseline.
                path.AddPolygon(new[] { new PointF(7, 15), new PointF(15.2F, 6.8F), new PointF(18F, 9.6F), new PointF(9.8F, 17.8F), new PointF(6.5F, 18.5F) });
                graphics.DrawPath(pen, path);
                graphics.DrawLine(pen, 7, 20, 17.5F, 20);
                graphics.FillPolygon(fill, new[] { new PointF(6.5F, 18.5F), new PointF(7, 15), new PointF(9.8F, 17.8F) });
            }
            return image;
        }
    }
}
