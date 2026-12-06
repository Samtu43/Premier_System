using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Premier_System
{
    public sealed partial class DeliveryControl : UserControl
    {
        private readonly DeliveryRepository repo = new DeliveryRepository();
        private string mode = "Receiving";
        private DataTable followupRows;
        private readonly TextBox txtFollowupSearch = new TextBox();
        private readonly ComboBox cboFollowupStatus = new ComboBox();
        private const string FollowupSearchPlaceholder = "Search delivery #, RM #, PO #, supplier...";
        private bool showingSearchPlaceholder = true;

        public DeliveryControl()
        {
            InitializeComponent();
            PremierTheme.EnableRowHover(grid);
            grid.DataBindingComplete += (sender, e) => NormalizeDeliveryRows();
            grid.CellContentClick += (sender, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && grid.Columns[e.ColumnIndex].Name == "EditAction") Details(sender, e);
            };
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            grid.RowTemplate.Height = 38;
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            grid.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.ColumnHeadersHeight = 46;
            PremierTheme.ApplyPalette(this);
            ConfigureFollowupFilters();
            receiving.Click += (sender, e) => LoadDeliveries();
            replacements.Click += (sender, e) => LoadReplacements();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime) LoadDeliveries();
        }

        private void UpdateTabStyle()
        {
            receiving.BackColor = mode == "Receiving" ? PremierTheme.SkyTint : Color.White;
            replacements.BackColor = mode == "Replacement" ? PremierTheme.SkyTint : Color.White;
            receiving.ForeColor = mode == "Receiving" ? PremierTheme.Accent : PremierTheme.Ink;
            replacements.ForeColor = mode == "Replacement" ? PremierTheme.Accent : PremierTheme.Ink;
        }

        private void ConfigureFollowupFilters()
        {
            txtFollowupSearch.Name = "txtFollowupSearch";
            txtFollowupSearch.SetBounds(500, 156, 300, 34);
            txtFollowupSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtFollowupSearch.Font = new Font("Segoe UI", 9F);
            txtFollowupSearch.BorderStyle = BorderStyle.FixedSingle;
            txtFollowupSearch.ForeColor = PremierTheme.Muted;
            txtFollowupSearch.Text = FollowupSearchPlaceholder;
            txtFollowupSearch.Enter += (sender, e) =>
            {
                if (!showingSearchPlaceholder) return;
                showingSearchPlaceholder = false;
                txtFollowupSearch.Text = "";
                txtFollowupSearch.ForeColor = PremierTheme.Ink;
            };
            txtFollowupSearch.Leave += (sender, e) =>
            {
                if (!String.IsNullOrWhiteSpace(txtFollowupSearch.Text)) return;
                showingSearchPlaceholder = true;
                txtFollowupSearch.Text = FollowupSearchPlaceholder;
                txtFollowupSearch.ForeColor = PremierTheme.Muted;
            };
            txtFollowupSearch.TextChanged += (sender, e) =>
            {
                if (!showingSearchPlaceholder && mode == "Replacement") ApplyFollowupFilters();
            };

            cboFollowupStatus.Name = "cboFollowupStatus";
            cboFollowupStatus.SetBounds(810, 156, 202, 34);
            cboFollowupStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboFollowupStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFollowupStatus.Font = new Font("Segoe UI", 9F);
            cboFollowupStatus.SelectedIndexChanged += FollowupStatusChanged;

            Controls.Add(txtFollowupSearch);
            Controls.Add(cboFollowupStatus);
            txtFollowupSearch.Visible = false;
            cboFollowupStatus.Visible = false;
        }

        private void LoadFollowupStatuses()
        {
            cboFollowupStatus.SelectedIndexChanged -= FollowupStatusChanged;
            cboFollowupStatus.Items.Clear();
            cboFollowupStatus.Items.Add("Status: All");
            if (followupRows != null && followupRows.Columns.Contains("Status"))
            {
                foreach (var status in followupRows.AsEnumerable()
                    .Where(row => !row.IsNull("Status"))
                    .Select(row => Convert.ToString(row["Status"]))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(value => value))
                    cboFollowupStatus.Items.Add("Status: " + status);
            }
            cboFollowupStatus.SelectedIndex = 0;
            cboFollowupStatus.SelectedIndexChanged += FollowupStatusChanged;
        }

        private void FollowupStatusChanged(object sender, EventArgs e)
        {
            if (mode == "Replacement") ApplyFollowupFilters();
        }

        private void ApplyFollowupFilters()
        {
            if (followupRows == null) return;

            string search = showingSearchPlaceholder ? "" : txtFollowupSearch.Text.Trim();
            string selectedStatus = Convert.ToString(cboFollowupStatus.SelectedItem);
            string status = selectedStatus != null && selectedStatus.StartsWith("Status: ", StringComparison.Ordinal)
                ? selectedStatus.Substring("Status: ".Length)
                : "All";
            var searchableColumns = new[] { "_delivery_id", "Receiving Memo", "PO Number", "Supplier", "Item", "Type" };
            var filtered = followupRows.Clone();

            foreach (DataRow row in followupRows.Rows)
            {
                if (!String.Equals(status, "All", StringComparison.OrdinalIgnoreCase) &&
                    !String.Equals(Convert.ToString(row["Status"]), status, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (search.Length > 0 && !searchableColumns
                    .Where(column => followupRows.Columns.Contains(column))
                    .Any(column => !row.IsNull(column) && Convert.ToString(row[column])
                        .IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0))
                    continue;

                filtered.ImportRow(row);
            }

            grid.DataSource = filtered;
            RenameColumns();
            NormalizeDeliveryRows();
        }

        private void LoadDeliveries()
        {
            mode = "Receiving";
            followupRows = null;
            txtFollowupSearch.Visible = false;
            cboFollowupStatus.Visible = false;
            section.Text = "Receive Delivery";
            add.Text = "+ Receive Delivery";
            add.Visible = UserSession.CanManageStock;
            grid.Name = "deliveryRecords";
            UpdateTabStyle();
            try { grid.DataSource = repo.Deliveries(); RenameColumns(); NormalizeDeliveryRows(); }
            catch (Exception ex) { Error(ex); }
        }

        private void LoadReplacements()
        {
            mode = "Replacement";
            txtFollowupSearch.Visible = true;
            cboFollowupStatus.Visible = true;
            section.Text = "Delivery Follow-ups";
            add.Visible = false;
            grid.Name = "deliveryReplacementRecords";
            UpdateTabStyle();
            try
            {
                followupRows = repo.Followups();
                LoadFollowupStatuses();
                ApplyFollowupFilters();
            }
            catch (Exception ex) { Error(ex); }
        }

        private void RenameColumns()
        {
            if (!grid.Columns.Contains("EditAction"))
                grid.Columns.Add(GridActionIcon.CreateEditColumn());
            grid.Columns["EditAction"].DisplayIndex = 0;
            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (column.Name == "EditAction")
                {
                    column.HeaderText = "";
                    column.Width = 38;
                    column.MinimumWidth = 38;
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    continue;
                }
                column.HeaderText = column.Name.Replace("_", " ").ToUpperInvariant();
                column.Visible = !column.Name.StartsWith("_");
                if (column.ValueType == typeof(DateTime)) column.DefaultCellStyle.Format = "dd MMM yyyy, HH:mm";
                column.MinimumWidth = Math.Min(90, Math.Max(60, column.HeaderText.Length * 6));
                column.FillWeight = column.Name.IndexOf("remarks", StringComparison.OrdinalIgnoreCase) >= 0 ? 155F :
                    column.Name.IndexOf("name", StringComparison.OrdinalIgnoreCase) >= 0 ? 145F :
                    column.Name.IndexOf("date", StringComparison.OrdinalIgnoreCase) >= 0 ? 140F :
                    column.Name.IndexOf("status", StringComparison.OrdinalIgnoreCase) >= 0 ? 125F : 95F;
            }
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        }

        private void NormalizeDeliveryRows()
        {
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            grid.RowTemplate.Height = 38;
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            grid.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow) continue;
                row.MinimumHeight = 38;
                row.Height = 38;
                row.Resizable = DataGridViewTriState.False;
            }
        }

        private void Add(object sender, EventArgs e)
        {
            if (!UserSession.CanManageStock || mode == "Replacement") return;
            try
            {
                using (var form = new ReceivingForm())
                {
                    if (form.ShowDialog(FindForm()) != DialogResult.OK) return;
                    LoadDeliveries();
                }
            }
            catch (Exception ex) { Error(ex); }
        }

        private void Details(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (mode == "Replacement")
            {
                try
                {
                    using (var form = new DeliveryFollowupForm(Convert.ToInt32(grid.Rows[e.RowIndex].Cells["_id"].Value))) form.ShowDialog(FindForm());
                    LoadReplacements();
                }
                catch (Exception ex) { Error(ex); }
                return;
            }
            var value = grid.Rows[e.RowIndex].Cells["delivery_id"].Value;
            if (value == null || value == DBNull.Value) return;
            try
            {
                var lines = repo.DeliveryLines(Convert.ToInt32(value));
                var delivery = grid.Rows[e.RowIndex].DataBoundItem as DataRowView;
                ShowDeliveryDetails(lines, delivery);
            }
            catch (Exception ex) { Error(ex); }
        }

        private static string HeaderValue(DataRowView row, string column)
        {
            if (row == null || !row.Row.Table.Columns.Contains(column) || row.Row.IsNull(column)) return "—";
            var value = row[column];
            if (value is DateTime) return ((DateTime)value).ToString("dd MMM yyyy, HH:mm");
            return Convert.ToString(value);
        }

        private static int SumColumn(DataTable table, string column)
        {
            if (!table.Columns.Contains(column)) return 0;
            int total = 0;
            foreach (DataRow row in table.Rows)
                if (!row.IsNull(column)) total += Convert.ToInt32(row[column]);
            return total;
        }

        private static Panel MetricCard(string caption, string value)
        {
            var card = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 10, 0), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            var label = new Label { Text = caption.ToUpperInvariant(), Font = new Font("Segoe UI", 8F, FontStyle.Bold), ForeColor = PremierTheme.Muted, Location = new Point(12, 8), Size = new Size(190, 16), AutoEllipsis = true };
            var amount = new Label { Text = value, Font = new Font("Segoe UI", 15F, FontStyle.Bold), ForeColor = PremierTheme.Ink, Location = new Point(12, 25), Size = new Size(190, 28), AutoEllipsis = true };
            card.Controls.Add(label);
            card.Controls.Add(amount);
            card.SizeChanged += (sender, e) =>
            {
                label.Width = Math.Max(50, card.ClientSize.Width - 24);
                amount.Width = Math.Max(50, card.ClientSize.Width - 24);
            };
            return card;
        }

        private void ShowDeliveryDetails(DataTable source, DataRowView delivery)
        {
            var columns = new[]
            {
                new[] { "item_name", "Item" },
                new[] { "quantity_ordered", "Ordered" },
                new[] { "quantity_received", "Received" },
                new[] { "quantity_accepted", "Accepted" },
                new[] { "quantity_damaged", "Damaged" },
                new[] { "quantity_short", "Short" },
                new[] { "condition_status", "Condition" },
                new[] { "remarks", "Remarks" }
            };
            var visible = new DataTable();
            foreach (var pair in columns)
                if (source.Columns.Contains(pair[0])) visible.Columns.Add(pair[1], source.Columns[pair[0]].DataType);
            foreach (DataRow row in source.Rows)
            {
                var values = columns.Where(pair => source.Columns.Contains(pair[0])).Select(pair => row[pair[0]]).ToArray();
                visible.Rows.Add(values);
            }
            int received = SumColumn(source, "quantity_received");
            int accepted = SumColumn(source, "quantity_accepted");
            int damaged = SumColumn(source, "quantity_damaged");
            string status = HeaderValue(delivery, "delivery_status");
            var dialog = new Form
            {
                Text = "Received delivery details",
                Size = new Size(1120, 680),
                MinimumSize = new Size(820, 560),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = PremierTheme.Canvas,
                Font = new Font("Segoe UI", 9F)
            };
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(22),
                ColumnCount = 1,
                RowCount = 4,
                BackColor = PremierTheme.Canvas
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            var header = new Panel { Dock = DockStyle.Fill, BackColor = PremierTheme.Canvas };
            var title = new Label { Text = "Received delivery details", Font = new Font("Segoe UI", 20F, FontStyle.Bold), ForeColor = PremierTheme.Ink, Location = new Point(0, 0), Size = new Size(700, 36) };
            var subtitle = new Label
            {
                Text = "Review accepted, damaged, and short quantities recorded for this receipt.",
                Font = new Font("Segoe UI", 9F), ForeColor = PremierTheme.Muted,
                Location = new Point(2, 40), Size = new Size(800, 22), AutoEllipsis = true
            };
            var badge = new Label { Text = status, Font = new Font("Segoe UI", 9F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter, Size = new Size(148, 28), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            Color statusBack, statusFore;
            if (PremierTheme.StatusColors(status, out statusBack, out statusFore)) { badge.BackColor = statusBack; badge.ForeColor = statusFore; PremierTheme.Round(badge, 7); }
            badge.Location = new Point(0, 4);
            header.Controls.AddRange(new Control[] { title, subtitle, badge });
            header.Resize += (sender, e) => badge.Left = header.ClientSize.Width - badge.Width;
            var metrics = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, BackColor = PremierTheme.Canvas, Margin = new Padding(0, 0, 0, 10) };
            for (int i = 0; i < 4; i++) metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            metrics.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            metrics.Controls.Add(MetricCard("Item lines", source.Rows.Count.ToString("N0")), 0, 0);
            metrics.Controls.Add(MetricCard("Received units", received.ToString("N0")), 1, 0);
            metrics.Controls.Add(MetricCard("Accepted units", accepted.ToString("N0")), 2, 0);
            metrics.Controls.Add(MetricCard("Damaged units", damaged.ToString("N0")), 3, 0);
            var detailsGrid = new DataGridView
            {
                DataSource = visible,
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None,
                RowTemplate = { Height = 40 },
                DefaultCellStyle = { WrapMode = DataGridViewTriState.False },
                ColumnHeadersDefaultCellStyle = { WrapMode = DataGridViewTriState.True },
                ColumnHeadersHeight = 42,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            };
            PremierTheme.StyleGrid(detailsGrid);
            detailsGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            detailsGrid.RowTemplate.Height = 40;
            foreach (DataGridViewColumn column in detailsGrid.Columns)
            {
                column.MinimumWidth = column.Name == "ITEM" ? 150 : 90;
                column.FillWeight = column.Name == "ITEM" ? 165F : column.Name == "REMARKS" ? 150F : 100F;
                if (column.ValueType == typeof(int)) column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            foreach (DataGridViewRow row in detailsGrid.Rows) { row.Height = 40; row.MinimumHeight = 40; row.Resizable = DataGridViewTriState.False; }
            detailsGrid.ClearSelection();
            var footer = new Panel { Dock = DockStyle.Fill, BackColor = PremierTheme.Canvas };
            var hint = new Label { Text = "Accepted units are added to inventory. Damaged and short quantities remain visible for follow-up.", ForeColor = PremierTheme.Muted, Location = new Point(0, 12), Size = new Size(760, 24), Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top, AutoEllipsis = true };
            var close = new PremierButton { Text = "Close", Size = new Size(120, 36), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            close.Location = new Point(0, 4);
            PremierTheme.StyleButton(close);
            close.Click += (sender, e) => dialog.Close();
            footer.Controls.AddRange(new Control[] { hint, close });
            footer.Resize += (sender, e) => { close.Left = footer.ClientSize.Width - close.Width; hint.Width = Math.Max(100, close.Left - 18); };
            layout.Controls.Add(header, 0, 0);
            layout.Controls.Add(metrics, 0, 1);
            layout.Controls.Add(detailsGrid, 0, 2);
            layout.Controls.Add(footer, 0, 3);
            dialog.Controls.Add(layout);
            PremierTheme.ApplyPalette(dialog);
            PremierTheme.StyleGrid(detailsGrid);
            title.ForeColor = PremierTheme.Ink;
            subtitle.ForeColor = hint.ForeColor = PremierTheme.Muted;
            foreach (Control card in metrics.Controls)
                foreach (Control label in card.Controls)
                    if (label is Label) label.ForeColor = label.Top < 20 ? PremierTheme.Muted : PremierTheme.Ink;
            if (PremierTheme.StatusColors(status, out statusBack, out statusFore))
            {
                badge.BackColor = statusBack;
                badge.ForeColor = statusFore;
                PremierTheme.Round(badge, 7);
            }
            PremierTheme.EnableRowHover(detailsGrid);
            detailsGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            detailsGrid.RowTemplate.Height = 40;
            foreach (DataGridViewRow row in detailsGrid.Rows) { row.Height = 40; row.MinimumHeight = 40; row.Resizable = DataGridViewTriState.False; }
            dialog.ShowDialog(FindForm());
            dialog.Dispose();
        }

        private void Error(Exception exception)
        {
            MessageBox.Show(this, "Could not load or save delivery records.\n\n" + exception.Message,
                "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    internal class DeliveryEntryForm : Form
    {
        readonly DeliveryRepository repo; readonly bool replacement; readonly ComboBox choice=new ComboBox(); readonly TextBox dr=new TextBox(),remarks=new TextBox(); readonly NumericUpDown qty=new NumericUpDown(); readonly DataGridView lines=new DataGridView(); readonly Button save=new PremierButton(); readonly DateTimePicker date=new DateTimePicker();
        public DeliveryEntryForm(DeliveryRepository repository,bool isReplacement)
        {
            repo=repository;replacement=isReplacement;Text=isReplacement?"Request Replacement":"Receive Delivery";Size=new Size(850,570);StartPosition=FormStartPosition.CenterParent;BackColor=PremierTheme.Canvas;
            AddLabel("Purchase order / delivery line",20,20);choice.SetBounds(220,18,580,28);choice.DropDownStyle=ComboBoxStyle.DropDownList;Controls.Add(choice);
            AddLabel(isReplacement?"Replacement quantity":"Supplier DR number",20,58);dr.SetBounds(220,56,240,28);Controls.Add(dr);qty.SetBounds(220,56,160,28);qty.Minimum=1;qty.Maximum=100000;qty.Visible=isReplacement;Add(qty);
            AddLabel("Delivery date",20,96);date.SetBounds(220,94,240,28);date.Enabled=false;Add(date);
            AddLabel("Remarks",20,134);remarks.SetBounds(220,132,580,28);Controls.Add(remarks);
            lines.SetBounds(20,180,790,290);lines.Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right;lines.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;lines.AllowUserToAddRows=false;lines.BackgroundColor=Color.White;Add(lines);
            save.Text=isReplacement?"Submit request":"Receive delivery";save.SetBounds(650,485,160,36);save.Anchor=AnchorStyles.Bottom|AnchorStyles.Right;save.Click+=Save;Add(save);
            if(isReplacement){var t=repo.DeliveryDetailsForReplacement();choice.DataSource=t;choice.DisplayMember="label";choice.ValueMember="delivery_detail_id";lines.Visible=false;}
            else{choice.DataSource=repo.Orders();choice.DisplayMember="po_number";choice.ValueMember="purchase_order_id";choice.SelectedIndexChanged+=(s,e)=>LoadLines();}
            PremierTheme.ApplyPalette(this);
        }
        void AddLabel(string text,int x,int y){var l=new Label{Text=text,Left=x,Top=y+4,Width=195};Controls.Add(l);} void Add(Control c){Controls.Add(c);}
        void LoadLines(){if(choice.SelectedValue==null||!(choice.SelectedValue is int))return;var t=repo.OrderLines((int)choice.SelectedValue);lines.DataSource=t;if(t.Columns.Contains("po_detail_id")){} }
        void Save(object s,EventArgs e){try{if(choice.SelectedValue==null)throw new InvalidOperationException("Select a record first.");if(replacement)repo.Request(Convert.ToInt32(choice.SelectedValue),Convert.ToInt32(qty.Value),remarks.Text);else{var data=lines.DataSource as DataTable;if(data==null||data.Rows.Count==0)throw new InvalidOperationException("Selected purchase order has no lines.");var payload=new DataTable();payload.Columns.Add("po_detail_id",typeof(int));payload.Columns.Add("quantity_received",typeof(int));payload.Columns.Add("quantity_damaged",typeof(int));payload.Columns.Add("condition_status",typeof(string));payload.Columns.Add("remarks",typeof(string));foreach(DataRow row in data.Rows){payload.Rows.Add(Convert.ToInt32(row["po_detail_id"]),0,0,"Good","");}var form=new ReceiveLinesForm(data);if(form.ShowDialog(this)!=DialogResult.OK)return;payload=form.Result;var result=repo.Receive(Convert.ToInt32(choice.SelectedValue),dr.Text,UserSession.Current.UserId,remarks.Text,payload);MessageBox.Show("Delivery received. Delivery ID: "+result.Rows[0]["delivery_id"]+"; RM: "+result.Rows[0]["rm_number"]);}
            DialogResult=DialogResult.OK;Close();}catch(Exception ex){MessageBox.Show(this,ex.Message,"Delivery",MessageBoxButtons.OK,MessageBoxIcon.Error);}}
    }
    internal sealed class ReceiveLinesForm:Form{public DataTable Result{get;private set;}public ReceiveLinesForm(DataTable po){Text="Received quantities";Size=new Size(800,420);var g=new DataGridView{Dock=DockStyle.Top,Height=320,DataSource=po,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill};Controls.Add(g);var b=new PremierButton{Text="Continue",Dock=DockStyle.Bottom,Height=36};b.Click+=(s,e)=>{Result=new DataTable();Result.Columns.Add("po_detail_id",typeof(int));Result.Columns.Add("quantity_received",typeof(int));Result.Columns.Add("quantity_damaged",typeof(int));Result.Columns.Add("condition_status",typeof(string));Result.Columns.Add("remarks",typeof(string));foreach(DataGridViewRow r in g.Rows)if(!r.IsNewRow){var v=r.Cells["po_detail_id"].Value;Result.Rows.Add(Convert.ToInt32(v),1,0,"Good","");}DialogResult=DialogResult.OK;Close();};Controls.Add(b);PremierTheme.ApplyPalette(this);}}
}
