using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Premier_System
{
    // Keeps standard Button events, accessibility, and Designer properties.
    public class PremierButton : Button
    {
        private bool hovered;
        private bool pressed;

        [DefaultValue(false)]
        public bool IsActive { get; set; }

        [DefaultValue(9)]
        public int CornerRadius { get; set; } = 9;

        public PremierButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e) { hovered = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hovered = false; pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { pressed = e.Button == MouseButtons.Left; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { pressed = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnKeyDown(KeyEventArgs e) { if (e.KeyCode == Keys.Space) { pressed = true; Invalidate(); } base.OnKeyDown(e); }
        protected override void OnKeyUp(KeyEventArgs e) { pressed = false; Invalidate(); base.OnKeyUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { pressed = false; Invalidate(); base.OnLostFocus(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width < 3 || Height < 3) return;
            var graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.Clear(Parent == null ? BackColor : Parent.BackColor);
            var bounds = new Rectangle(1, 1, Width - 3, Height - 3);
            Color fill = !Enabled ? Color.FromArgb(239, 242, 246) :
                pressed ? FlatAppearance.MouseDownBackColor :
                IsActive ? BackColor :
                hovered ? FlatAppearance.MouseOverBackColor : BackColor;
            if (fill.IsEmpty) fill = BackColor;
            using (var path = PremierTheme.RoundedPath(bounds, CornerRadius))
            using (var brush = new SolidBrush(fill))
            using (var pen = new Pen(Enabled ? FlatAppearance.BorderColor : Color.FromArgb(224, 229, 236)))
            {
                graphics.FillPath(brush, path);
                if (FlatAppearance.BorderSize > 0) graphics.DrawPath(pen, path);
            }
            var textBounds = Rectangle.Inflate(bounds, -7, -3);
            if (Image != null)
            {
                var imageBounds = new Rectangle(bounds.Left + 11, bounds.Top + (bounds.Height - Image.Height) / 2, Image.Width, Image.Height);
                if (Enabled) graphics.DrawImage(Image, imageBounds);
                else ControlPaint.DrawImageDisabled(graphics, Image, imageBounds.X, imageBounds.Y, fill);
                textBounds.X += Image.Width + 10;
                textBounds.Width -= Image.Width + 10;
            }
            var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;
            flags |= TextAlign == ContentAlignment.MiddleLeft || TextAlign == ContentAlignment.TopLeft ||
                TextAlign == ContentAlignment.BottomLeft ? TextFormatFlags.Left : TextFormatFlags.HorizontalCenter;
            if (!UseMnemonic) flags |= TextFormatFlags.NoPrefix;
            if (!ShowKeyboardCues) flags |= TextFormatFlags.HidePrefix;
            TextRenderer.DrawText(graphics, Text, Font, textBounds,
                Enabled ? ForeColor : Color.FromArgb(133, 144, 159), flags);
            if (Focused && ShowFocusCues)
            {
                var focusBounds = Rectangle.Inflate(bounds, -4, -4);
                using (var path = PremierTheme.RoundedPath(focusBounds, Math.Max(2, CornerRadius - 3)))
                using (var pen = new Pen(ForeColor) { DashStyle = DashStyle.Dot }) graphics.DrawPath(pen, path);
            }
        }
    }
}
