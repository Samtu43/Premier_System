using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class InventoryRecordDetailsForm : Form
    {
        private InventoryRecordDetails record;
        private BusinessDocumentKind? printKind;
        private int printId;
        public InventoryRecordDetailsForm()
        {
            InitializeComponent();
            PremierTheme.Apply(this);
            btnClose.Click += (sender, e) => Close();
            btnPrint.Click += PrintRecord;
        }
        internal InventoryRecordDetailsForm(InventoryRecordDetails details) : this()
        {
            record = details;
            Text = details.Title;
            lblTitle.Text = details.Title;
            txtHeader.Text = String.Join(Environment.NewLine, details.Header.Columns.Cast<DataColumn>()
                .Where(c => !c.ColumnName.StartsWith("_")).Select(c => c.ColumnName + ": " + Display(details.Header.Rows[0][c])));
            dgvLines.DataSource = details.Lines.Copy();
            dgvReferences.DataSource = details.References.Copy();
            FormatGrid(dgvLines);
            FormatGrid(dgvReferences);
            btnPrint.Text = details.Title == "Issuance Slip" ? "Print Issuance Slip" : "Print Record";
            if (details.Title == "Received Items")
            {
                printKind = BusinessDocumentKind.ReceivingMemo;
                printId = Convert.ToInt32(details.Header.Rows[0]["_id"]);
                btnPrint.Text = "Print Receiving Memo";
            }
            btnPrint.Enabled = true;
            lblHint.Text = "Read-only saved record. " + (details.References.Rows.Count == 0 ? "No linked purchasing documents for this record." : "Linked documents include their saved statuses.");
            Load += (sender, e) =>
            {
                var area = Screen.FromControl(this).WorkingArea;
                Size = new Size(Math.Min(Width, area.Width - 32), Math.Min(Height, area.Height - 32));
            };
        }
        internal InventoryRecordDetailsForm(BusinessDocumentKind kind, int id) : this()
        {
            var saved = BusinessDocumentPrinting.Load(kind, id);
            printKind = kind;
            printId = id;
            Text = saved.Title + " - " + saved.Number;
            lblTitle.Text = saved.Title;
            txtHeader.Text = String.Join(Environment.NewLine, saved.Header.Columns.Cast<DataColumn>()
                .Select(c => c.ColumnName + ": " + BusinessDocumentPrinting.Display(saved.Header.Rows[0][c])));
            dgvLines.DataSource = saved.Lines;
            FormatGrid(dgvLines);
            tabsDetails.TabPages.Remove(tabReferences);
            btnPrint.Text = kind == BusinessDocumentKind.ReceivingMemo ? "Print Receiving Memo" : "Print Quotation Record";
            btnPrint.Enabled = true;
            lblHint.Text = "Read-only saved record. Print Preview reloads saved values; choose a printer or Microsoft Print to PDF.";
        }

        private static string Display(object value)
        {
            if (value == null || value == DBNull.Value) return "-";
            if (value is DateTime) return ((DateTime)value).ToString("dd MMM yyyy, HH:mm");
            if (value is decimal) return ((decimal)value).ToString("N2");
            return Convert.ToString(value);
        }
        private static void FormatGrid(DataGridView grid)
        {
            foreach (DataGridViewColumn column in grid.Columns)
            {
                column.Visible = !column.Name.StartsWith("_");
                column.Width = Math.Max(120, Math.Min(240, column.Name.Length * 8 + 35));
                if (column.Name == "Item") column.Width = 220;
                if (column.ValueType == typeof(DateTime)) column.DefaultCellStyle.Format = "dd MMM yyyy, HH:mm";
                if (column.ValueType == typeof(decimal)) column.DefaultCellStyle.Format = "N2";
            }
        }
        internal static List<string> PrintLines(InventoryRecordDetails details)
        {
            var lines = new List<string>();
            foreach (DataColumn column in details.Header.Columns)
                if (!column.ColumnName.StartsWith("_")) lines.Add(column.ColumnName + ": " + Display(details.Header.Rows[0][column]));
            lines.Add("");
            lines.Add("ITEMS / TRANSACTION DETAILS");
            AddTable(lines, details.Lines);
            if (details.References.Rows.Count > 0)
            {
                lines.Add("");
                lines.Add("LINKED DOCUMENTS");
                AddTable(lines, details.References);
            }
            if (details.Title == "Issuance Slip")
            {
                lines.Add("");
                lines.Add("Received by: ____________________    Signature: ____________________");
            }
            return lines;
        }
        private static void AddTable(List<string> lines, DataTable table)
        {
            foreach (DataRow row in table.Rows)
            {
                lines.Add(String.Join(" | ", table.Columns.Cast<DataColumn>().Where(c => !c.ColumnName.StartsWith("_"))
                    .Select(c => c.ColumnName + ": " + Display(row[c]))));
                lines.Add("");
            }
        }
        internal static IEnumerable<string> WrapLine(Graphics graphics, Font font, string text, int width)
        {
            if (String.IsNullOrEmpty(text)) { yield return ""; yield break; }
            string line = "";
            foreach (char character in text)
            {
                if (line.Length > 0 && (character == '\n' || graphics.MeasureString(line + character, font).Width > width))
                { yield return line; line = ""; }
                if (character != '\n' && character != '\r') line += character;
            }
            if (line.Length > 0) yield return line;
        }
        private void PrintRecord(object sender, EventArgs e)
        {
            if (printKind.HasValue)
            {
                BusinessDocumentPrinting.Preview(this, printKind.Value, printId);
                return;
            }
            if (record == null) return;
            try
            {
                var source = PrintLines(record);
                using (var document = new PrintDocument())
                using (var body = new Font("Segoe UI", 9F))
                using (var heading = new Font("Segoe UI", 16F, FontStyle.Bold))
                using (var preview = new PrintPreviewDialog())
                {
                    document.DocumentName = "Premier " + record.Title;
                    document.DefaultPageSettings.Margins = new Margins(50, 50, 50, 50);
                    int index = 0, page = 0;
                    List<string> wrapped = null;
                    document.BeginPrint += (s, args) => { index = 0; page = 0; wrapped = null; };
                    document.PrintPage += (s, args) =>
                    {
                        var bounds = args.MarginBounds;
                        if (bounds.Width < 120 || bounds.Height < 180) throw new InvalidOperationException("Use a larger paper size or smaller printer margins.");
                        if (wrapped == null) wrapped = source.SelectMany(line => WrapLine(args.Graphics, body, line, bounds.Width)).ToList();
                        float y = bounds.Top;
                        args.Graphics.DrawString("Premier - " + record.Title, heading, Brushes.Black, bounds.Left, y);
                        y += heading.GetHeight(args.Graphics) + 8;
                        args.Graphics.DrawString("Page " + (++page), body, Brushes.Black, bounds.Left, y);
                        y += body.GetHeight(args.Graphics) + 16;
                        float step = body.GetHeight(args.Graphics) + 6;
                        while (index < wrapped.Count && y + step <= bounds.Bottom)
                        { args.Graphics.DrawString(wrapped[index++], body, Brushes.Black, bounds.Left, y); y += step; }
                        args.HasMorePages = index < wrapped.Count;
                    };
                    preview.Document = document;
                    preview.Width = Math.Min(1050, Screen.FromControl(this).WorkingArea.Width);
                    preview.Height = Math.Min(800, Screen.FromControl(this).WorkingArea.Height);
                    preview.ShowDialog(this);
                }
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Unable to preview record", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}
