using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class InventoryRecordDetailsForm : Form
    {
        private InventoryRecordDetails record;
        private BusinessDocumentKind? printKind;
        private int printId;
        private Panel summaryPanel;
        private Label summaryNumber, summaryMeta, summaryNotes, summaryStatus, referencesEmpty, linesEmpty;
        private readonly Label[] metricCaptions = new Label[4];
        private readonly Label[] metricValues = new Label[4];
        private readonly Panel[] metricCards = new Panel[4];
        private string[] metricCaptionText = new string[4];
        private string[] metricValueText = new string[4];
        public InventoryRecordDetailsForm()
        {
            InitializeComponent();
            PremierTheme.Apply(this);
            BuildSummarySurface();
            StyleDetailsSurface();
            btnClose.Click += (sender, e) => Close();
            btnPrint.Click += PrintRecord;
        }
        internal InventoryRecordDetailsForm(InventoryRecordDetails details) : this()
        {
            record = details;
            Text = details.Title;
            lblTitle.Text = details.Title;
            ConfigureSummary(details.Title, details.Header);
            dgvLines.DataSource = details.Lines.Copy();
            dgvReferences.DataSource = details.References.Copy();
            FormatGrid(dgvLines);
            FormatGrid(dgvReferences);
            SetEmptyState(dgvLines, linesEmpty, "There are no saved item details for this record.");
            SetEmptyState(dgvReferences, referencesEmpty, "No linked purchasing documents yet. They will appear here when created.");
            btnPrint.Text = details.Title == "Issuance Slip" ? "Print Issuance Slip" : "Print Record";
            if (details.Title == "Received Items")
            {
                printKind = BusinessDocumentKind.ReceivingMemo;
                printId = Convert.ToInt32(details.Header.Rows[0]["_id"]);
                btnPrint.Text = "Print Receiving Memo";
            }
            btnPrint.Enabled = true;
            if (details.Title == "Replenishment Request")
            {
                tabLines.Text = "Requested items";
                tabReferences.Text = "Purchasing progress";
                btnPrint.Text = "Print Replenishment Request";
                lblHint.Text = "Saved replenishment request. Purchasing orders and delivery progress appear in Purchasing progress.";
            }
            else lblHint.Text = "Read-only saved record. " + (details.References.Rows.Count == 0 ? "No linked purchasing documents for this record." : "Linked documents include their saved statuses.");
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
            ConfigureSummary(saved.Title, saved.Header);
            dgvLines.DataSource = saved.Lines;
            FormatGrid(dgvLines);
            SetEmptyState(dgvLines, linesEmpty, "There are no saved item details for this record.");
            tabsDetails.TabPages.Remove(tabReferences);
            btnPrint.Text = kind == BusinessDocumentKind.ReceivingMemo ? "Print Receiving Memo" : "Print Quotation Record";
            btnPrint.Enabled = true;
            lblHint.Text = "Read-only saved record. Print Preview reloads saved values; choose a printer or Microsoft Print to PDF.";
        }

        private void BuildSummarySurface()
        {
            txtHeader.Visible = false;
            summaryPanel = new Panel
            {
                Name = "pnlRecordSummary",
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(24, 74),
                Size = new Size(1052, 174),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            summaryNumber = new Label { Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = PremierTheme.Ink, AutoEllipsis = true };
            summaryMeta = new Label { Font = new Font("Segoe UI", 9F), ForeColor = PremierTheme.Muted, AutoEllipsis = true };
            summaryStatus = new Label { Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter, AutoEllipsis = true };
            summaryNotes = new Label { Font = new Font("Segoe UI", 9F), ForeColor = PremierTheme.Ink, AutoEllipsis = true };
            summaryPanel.Controls.AddRange(new Control[] { summaryNumber, summaryMeta, summaryStatus, summaryNotes });
            for (int i = 0; i < metricCards.Length; i++)
            {
                metricCards[i] = new Panel { BackColor = PremierTheme.SteelAccent, BorderStyle = BorderStyle.FixedSingle };
                metricCaptions[i] = new Label { Font = new Font("Segoe UI", 7.5F, FontStyle.Bold), ForeColor = PremierTheme.Muted, AutoEllipsis = true };
                metricValues[i] = new Label { Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = PremierTheme.Ink, AutoEllipsis = true };
                metricCards[i].Controls.AddRange(new Control[] { metricCaptions[i], metricValues[i] });
                summaryPanel.Controls.Add(metricCards[i]);
            }
            summaryPanel.SizeChanged += (sender, e) => LayoutSummary();
            Controls.Add(summaryPanel);
            summaryPanel.BringToFront();
            referencesEmpty = CreateEmptyState(tabReferences);
            linesEmpty = CreateEmptyState(tabLines);
            lblTitle.ForeColor = PremierTheme.Ink;
            lblHint.ForeColor = PremierTheme.Muted;
            tabLines.BackColor = Color.White;
            tabReferences.BackColor = Color.White;
            LayoutSummary();
        }

        private static Label CreateEmptyState(TabPage page)
        {
            var label = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = PremierTheme.Muted,
                BackColor = Color.White,
                Visible = false,
                Padding = new Padding(24)
            };
            page.Controls.Add(label);
            label.BringToFront();
            return label;
        }

        private void LayoutSummary()
        {
            if (summaryPanel == null || summaryPanel.IsDisposed) return;
            int width = summaryPanel.ClientSize.Width;
            summaryNumber.SetBounds(16, 10, Math.Max(180, width - 210), 26);
            summaryStatus.SetBounds(width - 174, 10, 156, 26);
            summaryMeta.SetBounds(16, 37, Math.Max(180, width - 32), 20);
            int gap = 8;
            int cardWidth = Math.Max(110, (width - 32 - gap * 3) / 4);
            for (int i = 0; i < metricCards.Length; i++)
            {
                int x = 16 + i * (cardWidth + gap);
                metricCards[i].SetBounds(x, 62, cardWidth, 48);
                metricCaptions[i].SetBounds(9, 5, cardWidth - 20, 14);
                metricValues[i].SetBounds(9, 20, cardWidth - 20, 22);
            }
            summaryNotes.SetBounds(16, 117, Math.Max(160, width - 32), 42);
        }

        private void ConfigureSummary(string title, DataTable header)
        {
            if (header == null || header.Rows.Count == 0) return;
            var row = header.Rows[0];
            string Pick(params string[] names)
            {
                foreach (var name in names)
                    if (header.Columns.Contains(name) && !row.IsNull(name)) return Display(row[name]);
                return "—";
            }
            summaryNumber.Text = Pick("RQ Number", "Issuance Number", "Receiving Memo", "Reference", "PR Number", "PO Number", "Document Number");
            if (summaryNumber.Text == "—") summaryNumber.Text = title;
            summaryMeta.Text = String.Join("   ·   ", new[]
            {
                Pick("PR Number", "RF Number", "PO Number", "Supplier DR"),
                Pick("Requested By", "Requestor", "Received By", "Issued By", "Performed By"),
                Pick("Date", "Request Date", "Received On", "Issued On")
            }.Where(value => value != "—"));
            bool replenishment = header.Columns.Contains("RQ Number");
            summaryStatus.Text = Pick("Status", "Activity");
            if (PremierTheme.StatusColors(summaryStatus.Text, out var statusBack, out var statusFore))
            {
                summaryStatus.BackColor = statusBack;
                summaryStatus.ForeColor = statusFore;
                PremierTheme.Round(summaryStatus, 7);
            }
            metricCaptionText = replenishment
                ? new[] { "BUDGET STATUS", "TOTAL AMOUNT", "LATEST PURCHASE ORDER", "PURCHASE ORDER STATUS" }
                : new[]
                {
                    header.Columns.Contains("Activity") ? "ACTIVITY" : "RECORD DATE",
                    header.Columns.Contains("Total Amount") ? "TOTAL AMOUNT" : (header.Columns.Contains("Item Lines") ? "ITEM LINES" : "REQUESTOR"),
                    header.Columns.Contains("Reference") ? "REFERENCE" : (header.Columns.Contains("PR Number") ? "PURCHASE REQUEST" : "SUPPLIER"),
                    header.Columns.Contains("Department") ? "DEPARTMENT" : "RECORD TYPE"
                };
            metricValueText = replenishment
                ? new[] { Pick("Budget Status"), "PHP " + Pick("Total Amount"), Pick("Latest PO"), Pick("Latest PO Status") }
                : new[]
                {
                    header.Columns.Contains("Activity") ? Pick("Activity") : Pick("Date", "Request Date", "Received On", "Issued On"),
                    header.Columns.Contains("Total Amount") ? "PHP " + Pick("Total Amount") : (header.Columns.Contains("Item Lines") ? Pick("Item Lines") : Pick("Requested By", "Requestor")),
                    header.Columns.Contains("Reference") ? Pick("Reference") : (header.Columns.Contains("PR Number") ? Pick("PR Number") : Pick("Supplier")),
                    header.Columns.Contains("Department") ? Pick("Department") : title
                };
            for (int i = 0; i < metricCards.Length; i++)
            {
                metricCaptions[i].Text = metricCaptionText[i];
                metricValues[i].Text = metricValueText[i];
            }
            var notes = new[] { Pick("Request Remarks", "Remarks"), Pick("Review Remarks") }
                .Where(value => value != "—" && !String.IsNullOrWhiteSpace(value)).ToArray();
            summaryNotes.Text = notes.Length == 0 ? "Saved record details" : String.Join("   |   ", notes);
            tabsDetails.Top = summaryPanel.Bottom + 10;
            tabsDetails.Height = Math.Max(220, lblHint.Top - tabsDetails.Top - 12);
        }

        private static void SetEmptyState(DataGridView grid, Label empty, string text)
        {
            bool hasRows = grid.Rows.Count > 0;
            grid.Visible = hasRows;
            empty.Visible = !hasRows;
            empty.Text = text;
        }

        private void StyleDetailsSurface()
        {
            foreach (var button in new[] { btnPrint, btnClose })
            {
                button.Cursor = Cursors.Hand;
                PremierTheme.StyleButton(button);
                if (button == btnPrint)
                {
                    button.BackColor = PremierTheme.Accent;
                    button.ForeColor = Color.White;
                    button.FlatAppearance.BorderColor = PremierTheme.Accent;
                    button.FlatAppearance.MouseOverBackColor = PremierTheme.DarkAccent;
                    button.FlatAppearance.MouseDownBackColor = Color.FromArgb(12, 61, 127);
                }
            }
            PremierTheme.StyleGrid(dgvLines);
            PremierTheme.StyleGrid(dgvReferences);
            dgvLines.BackgroundColor = dgvReferences.BackgroundColor = Color.White;
            dgvLines.BorderStyle = dgvReferences.BorderStyle = BorderStyle.None;
            dgvLines.AutoSizeColumnsMode = dgvReferences.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLines.RowTemplate.Height = dgvReferences.RowTemplate.Height = 34;
            tabsDetails.Appearance = TabAppearance.Normal;
            tabsDetails.Padding = new Point(14, 5);
            btnPrint.Text = "Print Record";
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
                column.HeaderText = column.HeaderText.ToUpperInvariant();
            }
            grid.ClearSelection();
            grid.CurrentCell = null;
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
            if (record != null) BusinessDocumentPrinting.PreviewInventory(this, record);
        }
    }
}
