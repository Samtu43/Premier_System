using System;
using System.Drawing;
using System.Windows.Forms;

namespace Premier_System
{
    /// <summary>Shared visual language for Premier System WinForms screens.</summary>
    internal static class PremierTheme
    {
        internal static readonly Color Canvas = Color.FromArgb(248, 250, 252);
        internal static readonly Color Surface = Color.White;
        internal static readonly Color Ink = Color.FromArgb(15, 23, 42);
        internal static readonly Color Muted = Ink;
        internal static readonly Color Accent = Color.FromArgb(0, 120, 212); // #0078D4 Microsoft blue
        internal static readonly Color ActiveAccent = Color.FromArgb(199, 224, 244); // #C7E0F4
        internal static readonly Color DarkAccent = Color.FromArgb(0, 120, 212); // #0078D4
        internal static readonly Color SteelAccent = Color.FromArgb(239, 246, 252); // #EFF6FC
        internal static readonly Color HoverAccent = Color.FromArgb(222, 236, 249); // #DEECF9
        internal static readonly Color SkyTint = Color.FromArgb(239, 246, 252); // #EFF6FC
        internal static readonly Color SelectionTint = Color.FromArgb(222, 236, 249); // #DEECF9
        internal static readonly Color Border = Color.FromArgb(199, 224, 244); // #C7E0F4
        internal static readonly Color GridHeader = Color.FromArgb(239, 246, 252); // #EFF6FC
        internal static readonly Color Success = DarkAccent;
        internal static readonly Color Warning = SteelAccent;
        internal static readonly Color Danger = DarkAccent;
        private static readonly Font BodyFont = new Font("Segoe UI", 9F, FontStyle.Regular);
        private static readonly Font TitleFont = new Font("Segoe UI", 18F, FontStyle.Bold);

        internal static void Apply(Control root)
        {
            if (root == null) return;
            var form = root as Form;
            if (form != null)
            {
                form.BackColor = Canvas;
                form.ForeColor = Ink;
                form.Font = BodyFont;
                form.AutoScaleMode = AutoScaleMode.Font;
            }
            ApplyChildren(root, false);
        }

        /// <summary>Applies the Cool Blues palette without changing bounds, spacing, docking, or fonts.</summary>
        internal static void ApplyPalette(Control root)
        {
            if (root == null) return;
            var form = root as Form;
            if (form != null) { form.BackColor = Canvas; form.ForeColor = Ink; }
            ApplyColorChildren(root, false);
        }

        private static void ApplyColorChildren(Control parent, bool darkSurface)
        {
            var parentName = parent.Name ?? String.Empty;
            var parentIsNavigation = parentName.IndexOf("sidebar", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                                     parentName.IndexOf("navigation", System.StringComparison.OrdinalIgnoreCase) >= 0;
            foreach (Control control in parent.Controls)
            {
                var name = control.Name ?? String.Empty;
                var isNavigation = name.IndexOf("sidebar", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                                   name.IndexOf("navigation", System.StringComparison.OrdinalIgnoreCase) >= 0;
                var isHeader = name.IndexOf("header", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                               name.IndexOf("brand", System.StringComparison.OrdinalIgnoreCase) >= 0;
                control.ForeColor = darkSurface ? Color.White : Ink;
                if (control is Panel || control is GroupBox || control is TableLayoutPanel || control is FlowLayoutPanel)
                    control.BackColor = isNavigation || isHeader ? SteelAccent :
                        (control is GroupBox ? Surface : Canvas);

                var label = control as Label;
                if (label != null && (label.Name.IndexOf("title", System.StringComparison.OrdinalIgnoreCase) >= 0 || label.Font.Size >= 16F))
                    label.ForeColor = darkSurface ? Color.White : DarkAccent;
                var button = control as Button;
                if (button != null)
                {
                    var secondary = button.Text.IndexOf("cancel", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                                    button.Text.IndexOf("close", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                                    button.Text.IndexOf("back", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                                    button.Text.IndexOf("view all", System.StringComparison.OrdinalIgnoreCase) >= 0;
                    button.BackColor = secondary || parentIsNavigation ? HoverAccent : (darkSurface ? DarkAccent : Accent);
                    button.ForeColor = secondary || parentIsNavigation ? Ink : Color.White;
                    button.FlatStyle = FlatStyle.Flat;
                    button.UseVisualStyleBackColor = false;
                    button.FlatAppearance.BorderColor = secondary || parentIsNavigation ? Border : DarkAccent;
                    button.FlatAppearance.MouseOverBackColor = secondary || parentIsNavigation ? ActiveAccent : DarkAccent;
                }
                if (control is TextBox || control is ComboBox || control is NumericUpDown ||
                    control is DateTimePicker || control is CheckBox || control is RadioButton)
                { control.BackColor = Surface; control.ForeColor = Ink; }
                var grid = control as DataGridView;
                if (grid != null) StyleGridColors(grid);
                ApplyColorChildren(control, false);
            }
        }

        private static void ApplyChildren(Control parent, bool darkSurface)
        {
            var parentName = parent.Name ?? String.Empty;
            var parentIsNavigation = parentName.IndexOf("sidebar", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                                     parentName.IndexOf("navigation", System.StringComparison.OrdinalIgnoreCase) >= 0;
            foreach (Control control in parent.Controls)
            {
                control.Font = BodyFont;
                var panel = control as Panel;
                var name = control.Name ?? String.Empty;
                var isNavigation = name.IndexOf("sidebar", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                                   name.IndexOf("navigation", System.StringComparison.OrdinalIgnoreCase) >= 0;
                var isHeader = name.IndexOf("header", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                               name.IndexOf("brand", System.StringComparison.OrdinalIgnoreCase) >= 0;
                control.ForeColor = darkSurface ? Color.White : Ink;
                if (panel != null || control is GroupBox || control is TableLayoutPanel || control is FlowLayoutPanel)
                    control.BackColor = isNavigation || isHeader ? SteelAccent :
                        (control is GroupBox ? Surface : Canvas);
                if (control is Label)
                {
                    var label = (Label)control;
                    if (label.Name.IndexOf("title", System.StringComparison.OrdinalIgnoreCase) >= 0 || label.Font.Size >= 16F)
                    {
                        label.Font = TitleFont;
                        label.ForeColor = darkSurface ? Color.White : DarkAccent;
                        label.Margin = new Padding(0, 0, 0, 8);
                    }
                    else if (label.Name.IndexOf("subtitle", System.StringComparison.OrdinalIgnoreCase) >= 0)
                        label.ForeColor = darkSurface ? Color.White : Ink;
                }
                var button = control as Button;
                if (button != null)
                {
                    var secondary = button.Text.IndexOf("cancel", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                                    button.Text.IndexOf("close", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                                    button.Text.IndexOf("back", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                                    button.Text.IndexOf("view all", System.StringComparison.OrdinalIgnoreCase) >= 0;
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderColor = secondary || parentIsNavigation ? Border : DarkAccent;
                    button.FlatAppearance.MouseOverBackColor = secondary || parentIsNavigation ? ActiveAccent : DarkAccent;
                    button.BackColor = secondary || parentIsNavigation ? HoverAccent : (darkSurface ? DarkAccent : Accent);
                    button.ForeColor = secondary || parentIsNavigation ? Ink : Color.White;
                    button.Padding = new Padding(12, 5, 12, 5);
                    button.Margin = new Padding(4);
                    button.MinimumSize = new Size(84, 34);
                    button.Cursor = Cursors.Hand;
                }
                var textBox = control as TextBox;
                if (textBox != null) { textBox.BackColor = Surface; textBox.ForeColor = Ink; textBox.Margin = new Padding(3, 5, 8, 5); }
                var combo = control as ComboBox;
                if (combo != null) { combo.BackColor = Surface; combo.ForeColor = Ink; combo.FlatStyle = FlatStyle.Flat; combo.Margin = new Padding(3, 5, 8, 5); }
                var numeric = control as NumericUpDown;
                if (numeric != null) { numeric.BackColor = Surface; numeric.ForeColor = Ink; numeric.Margin = new Padding(3, 5, 8, 5); }
                if (control is RichTextBox || control is DateTimePicker || control is CheckBox || control is RadioButton)
                { control.BackColor = Surface; control.ForeColor = Ink; }
                var grid = control as DataGridView;
                if (grid != null) StyleGrid(grid);
                ApplyChildren(control, false);
            }
        }

        internal static void StyleGrid(DataGridView grid)
        {
            StyleGridColors(grid);
            grid.ColumnHeadersHeight = Math.Max(38, grid.ColumnHeadersHeight);
            grid.RowTemplate.Height = Math.Max(32, grid.RowTemplate.Height);
            grid.Margin = new Padding(0, 8, 0, 8);
        }

        private static void StyleGridColors(DataGridView grid)
        {
            grid.BackgroundColor = Surface;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Border;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = GridHeader;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Ink;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.DefaultCellStyle.BackColor = Surface;
            grid.DefaultCellStyle.ForeColor = Ink;
            grid.DefaultCellStyle.SelectionBackColor = SelectionTint;
            grid.DefaultCellStyle.SelectionForeColor = Ink;
            grid.DefaultCellStyle.Padding = new Padding(6, 3, 6, 3);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Canvas;
        }
    }
}



