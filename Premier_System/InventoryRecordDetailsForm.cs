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
        private bool compactSummary;
        private BusinessDocumentKind? printKind;
        private int printId;
        private Panel summaryPanel;
        private Label summaryNumber, summaryMeta, summaryStatus, referencesEmpty, linesEmpty;
        private TextBox summaryNotes;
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
            btnRevise.Click += ReviseRequest;
            SizeChanged += (sender, e) => LayoutDetails();
            Shown += (sender, e) => LayoutDetails();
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
                foreach (var name in new[] { "Available at Submission", "Reorder Point at Submission", "Stock at Submission" })
                    if (dgvLines.Columns.Contains(name)) dgvLines.Columns[name].Visible = false;
                dgvLines.Columns["Code"].HeaderText = "ITEM CODE";
                dgvLines.Columns["Requested Quantity"].HeaderText = "QUANTITY";
                tabsDetails.TabPages.Remove(tabReferences);
                bool canRevise = UserSession.CanManageStock &&
                    (Convert.ToString(details.Header.Rows[0]["Status"]) == "Returned" ||
                     Convert.ToBoolean(details.Header.Rows[0]["_can_edit_pending"]));
                btnRevise.Visible = canRevise;
                bool pendingEdit = Convert.ToBoolean(details.Header.Rows[0]["_can_edit_pending"]);
                if(pendingEdit) btnRevise.Text = "Edit Request";
                LoadRevisionHistory(Convert.ToInt32(details.Header.Rows[0]["_id"]));
                tabLines.Text = "Requested items";
                btnPrint.Text = "Print Replenishment Request";
                lblHint.Text = canRevise && !pendingEdit
                    ? "Returned by Purchasing. Read the Purchasing remarks above, then choose Revise & Resubmit."
                    : "";
            }
            else
            {
                tabsDetails.TabPages.Remove(tabReferences);
                lblHint.Text = "";
            }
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
            summaryNotes = new TextBox { Font = new Font("Segoe UI", 9F), ForeColor = PremierTheme.Ink, BackColor = Color.White, ReadOnly = true, Multiline = true, ScrollBars = ScrollBars.Vertical, BorderStyle = BorderStyle.None, TabStop = false };
            summaryPanel.Controls.AddRange(new Control[] { summaryNumber, summaryMeta, summaryStatus, summaryNotes });
            for (int i = 0; i < metricCards.Length; i++)
            {
                metricCards[i] = new Panel { BackColor = PremierTheme.SteelAccent, BorderStyle = BorderStyle.None };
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
            double scale = DeviceDpi / 96.0;
            Func<int,int> px = n => (int)Math.Round(n * scale);
            int width = summaryPanel.ClientSize.Width;
            summaryNumber.SetBounds(px(16),px(10),width-px(210),px(26));
            summaryStatus.SetBounds(width-px(174),px(10),px(156),px(26));
            summaryMeta.SetBounds(px(16),px(37),width-px(32),px(20));
            int gap=px(8), cardWidth=(width-px(32)-gap*3)/4;
            for (int i=0;i<metricCards.Length;i++)
            {
                metricCards[i].SetBounds(px(16)+i*(cardWidth+gap),px(62),cardWidth,px(48));
                metricCaptions[i].SetBounds(px(9),px(5),cardWidth-px(18),px(14));
                metricValues[i].SetBounds(px(9),px(20),cardWidth-px(18),px(22));
            }
            summaryNotes.SetBounds(px(16),px(compactSummary ? 62 : 117),width-px(32),px(42));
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
            compactSummary = replenishment;
            foreach (var card in metricCards) card.Visible = !compactSummary;
            summaryStatus.Text = Pick("Status", "Activity");
            if (PremierTheme.StatusColors(summaryStatus.Text, out var statusBack, out var statusFore))
            {
                summaryStatus.BackColor = statusBack;
                summaryStatus.ForeColor = statusFore;
                PremierTheme.Round(summaryStatus, 7);
            }
            bool movement = header.Columns.Contains("Previous Balance");
            metricCaptionText = movement
                ? new[] { "PREVIOUS BALANCE", "QUANTITY CHANGE", "NEW BALANCE", "UNIT" }
                : replenishment
                    ? new[] { "ITEM LINES", "REQUESTED BY", "LATEST PURCHASE ORDER", "ORDER STATUS" }
                    : new[] { "RECORD DATE", "ITEM LINES", "SUPPLIER / REQUESTOR", "SOURCE REFERENCE" };
            metricValueText = movement
                ? new[] { Pick("Previous Balance"), Convert.ToInt64(row["Change"]).ToString("+#,##0;-#,##0;0"), Pick("Balance"), Pick("Unit") }
                : replenishment
                    ? new[] { record == null ? "—" : record.Lines.Rows.Count.ToString(), Pick("Requested By"), Pick("Latest PO"), Pick("Latest PO Status") }
                    : new[] { Pick("Date", "Request Date"), Pick("Item Lines"), Pick("Supplier", "Requestor", "Requested By"), Pick("Source Reference", "RF Number", "PR Number") };
            for (int i = 0; i < metricCards.Length; i++)
            {
                metricCaptions[i].Text = metricCaptionText[i];
                metricValues[i].Text = metricValueText[i];
            }
            var notes = new List<string>();
            string requestRemarks = Pick("Request Remarks", "Remarks");
            string reviewRemarks = Pick("Review Remarks");
            if (requestRemarks != "—" && !String.IsNullOrWhiteSpace(requestRemarks))
                notes.Add("Remarks: " + requestRemarks);
            if (reviewRemarks != "—" && !String.IsNullOrWhiteSpace(reviewRemarks))
                notes.Add("Purchasing remarks: " + reviewRemarks);
            summaryNotes.Text = notes.Count == 0 ? "" : String.Join(Environment.NewLine, notes);
            summaryNotes.ForeColor = summaryStatus.Text == "Returned" ? Color.FromArgb(145, 70, 20) : PremierTheme.Muted;
            LayoutDetails();
        }

        private void LayoutDetails()
        {
            if (summaryPanel == null) return;
            double scale = DeviceDpi / 96.0;
            Func<int,int> px = n => (int)Math.Round(n * scale);
            summaryPanel.SetBounds(px(24), px(74), ClientSize.Width-px(48), px(compactSummary ? 120 : 174));
            tabsDetails.SetBounds(px(24),summaryPanel.Bottom+px(12),ClientSize.Width-px(48),
                Math.Max(px(100),lblHint.Top-summaryPanel.Bottom-px(24)));
            LayoutSummary();
        }
        private void LoadRevisionHistory(int id)
        {
            var history = new InventoryRecordsRepository().RevisionHistory(id);
            if (history.Columns.Count == 0) return;
            var compact = new DataTable();
            compact.Columns.Add("Date / Time (PH)", typeof(DateTime));
            compact.Columns.Add("Revised By");
            compact.Columns.Add("Changes");
            compact.Columns.Add("_index", typeof(int));
            for (int i = 0; i < history.Rows.Count; i++)
            {
                var revision = history.Rows[i];
                var changes = ReplenishmentRevisionDetailsForm.QuantityChanges(revision, record.Lines);
                bool quantitiesUnavailable = changes.Rows.Count == 1 &&
                    Convert.ToString(changes.Rows[0]["Item"]) == "Quantity history unavailable";
                bool quantityChanged = !quantitiesUnavailable && changes.Rows.Count > 0;
                bool remarksChanged = Convert.ToString(revision["Previous Reason / Remarks"]) !=
                    Convert.ToString(revision["Revised Reason / Remarks"]);
                string summary = quantitiesUnavailable ? "View details" : quantityChanged
                    ? remarksChanged ? "Quantity & remarks updated" : "Quantity updated"
                    : remarksChanged ? "Remarks updated" : "Resubmitted";
                compact.Rows.Add(DateTime.SpecifyKind(Convert.ToDateTime(revision["Resubmitted On (UTC)"]), DateTimeKind.Utc).AddHours(8),
                    revision["Resubmitted By"], summary, i);
            }
            var page = new TabPage("Revision history") { BackColor = Color.White };
            var grid = new DataGridView { Name="dgvRevisionHistory", Dock=DockStyle.Fill, ReadOnly=true,
                AllowUserToAddRows=false,AllowUserToDeleteRows=false,RowHeadersVisible=false,DataSource=compact };
            page.Controls.Add(grid);
            tabsDetails.TabPages.Add(page);
            PremierTheme.StyleGrid(grid);
            FormatGrid(grid);
            grid.Columns["Changes"].FillWeight = 300;
            grid.Columns.Add(GridActionIcon.CreateViewColumn());
            grid.Columns["ViewAction"].HeaderText = "VIEW";
            grid.Columns["ViewAction"].Width = 60;
            GridActionIcon.EnableViewAction(grid, "ViewAction", false);
            Action<int> view = rowIndex =>
            {
                if (rowIndex < 0 || rowIndex >= grid.Rows.Count) return;
                var bound = (DataRowView)grid.Rows[rowIndex].DataBoundItem;
                using (var dialog = new ReplenishmentRevisionDetailsForm(history.Rows[(int)bound["_index"]], record.Lines))
                    dialog.ShowDialog(this);
            };
            grid.CellContentClick += (sender, e) => { if (e.ColumnIndex >= 0 && grid.Columns[e.ColumnIndex].Name == "ViewAction") view(e.RowIndex); };
            grid.CellDoubleClick += (sender, e) => view(e.RowIndex);
            grid.KeyDown += (sender, e) => { if (e.KeyCode == Keys.Enter && grid.CurrentRow != null) { e.Handled = e.SuppressKeyPress = true; view(grid.CurrentRow.Index); } };
            grid.CellToolTipTextNeeded += (sender, e) => { if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && grid.Columns[e.ColumnIndex].Name == "ViewAction") e.ToolTipText = "View revision details"; };
            if (history.Rows.Count == 0) { var empty = CreateEmptyState(page); empty.Text = "No revisions"; empty.Visible = true; }
        }

        private void ReviseRequest(object sender, EventArgs e)
        {
            if (record == null || record.Title != "Replenishment Request") return;
            try
            {
                UserSession.Require(UserSession.CanManageStock);
                using (var editor = new ReplenishmentRequestForm(Convert.ToInt32(record.Header.Rows[0]["_id"])))
                {
                    if (editor.ShowDialog(this) == DialogResult.OK)
                    {
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message,"Unable to revise replenishment",MessageBoxButtons.OK,MessageBoxIcon.Warning); }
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
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            grid.AllowUserToResizeRows = false;
            grid.ColumnHeadersHeight = 42;
            grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            grid.ShowCellToolTips = true;
            foreach (DataGridViewColumn column in grid.Columns)
            {
                column.Visible = !column.Name.StartsWith("_");
                if (!column.Visible) continue;
                bool numeric = column.ValueType == typeof(int) || column.ValueType == typeof(long) || column.ValueType == typeof(decimal);
                column.MinimumWidth = column.Name == "Item" ? 210 : numeric ? 105 : 125;
                column.FillWeight = column.Name == "Item" ? 220 : numeric ? 105 : 150;
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                if (column.ValueType == typeof(DateTime)) column.DefaultCellStyle.Format = "dd MMM yyyy, HH:mm";
                if (column.ValueType == typeof(decimal)) column.DefaultCellStyle.Format = "N2";
                if (column.Name == "Available at Submission" || column.Name == "Reorder Point at Submission")
                    column.DefaultCellStyle.NullValue = "Unavailable";
                if (column.Name == "Change") column.DefaultCellStyle.Format = "+#,##0;-#,##0;0";
                column.DefaultCellStyle.Alignment = numeric ? DataGridViewContentAlignment.MiddleRight : DataGridViewContentAlignment.MiddleLeft;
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
