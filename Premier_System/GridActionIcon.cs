using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Premier_System
{
    /// <summary>Shared edit affordance used in data grids.</summary>
    internal static class GridActionIcon
    {
        private static readonly Image EditImage = CreateEditImage();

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
