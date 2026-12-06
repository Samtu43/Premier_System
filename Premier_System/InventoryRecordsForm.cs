using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class InventoryRecordsForm : Form
    {
        private readonly InventoryRecordsRepository repository = new InventoryRecordsRepository();
        private readonly Dictionary<int, DataTable> loaded = new Dictionary<int, DataTable>();
        private bool ready;
        public InventoryRecordsForm()
        {
            InitializeComponent();
            PremierTheme.Apply(this);
            PremierTheme.EnableRowHover(dgvRecords);
            GridActionIcon.EnableViewAction(dgvRecords,"ViewAction",false);
            Load += (sender, e) =>
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
                var area = Screen.FromControl(this).WorkingArea;
                Size = new Size(Math.Min(Width, area.Width - 32), Math.Min(Height, area.Height - 32));
                ready = true;
                LoadSelectedTab(false);
            };
            tabs.SelectedIndexChanged += (sender, e) =>
            {
                tabs.SelectedTab.Controls.Add(dgvRecords);
                LoadSelectedTab(false);
            };
            txtSearch.TextChanged += (sender, e) => ApplyFilters();
            chkDates.CheckedChanged += (sender, e) => { dtpFrom.Enabled = dtpTo.Enabled = chkDates.Checked; ApplyFilters(); };
            dtpFrom.ValueChanged += (sender, e) => ApplyFilters();
            dtpTo.ValueChanged += (sender, e) => ApplyFilters();
            btnRefresh.Click += (sender, e) => LoadSelectedTab(true);
            btnDetails.Click += (sender, e) => OpenRecord();
            btnClose.Click += (sender, e) => Close();
            dgvRecords.CellContentClick += (sender, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvRecords.Columns[e.ColumnIndex].Name == "ViewAction")
                { if (GridActionIcon.SelectVisibleRow(dgvRecords,e.RowIndex)) OpenRecord(e.RowIndex); }
            };
            dgvRecords.SelectionChanged += (sender, e) => btnDetails.Enabled = dgvRecords.CurrentRow != null;
        }
        private void LoadSelectedTab(bool refresh)
        {
            if (!ready || tabs.SelectedIndex < 0) return;
            try
            {
                int index = tabs.SelectedIndex;
                if (refresh || !loaded.ContainsKey(index)) loaded[index] = repository.Load((InventoryRecordType)index);
                ApplyFilters();
            }
            catch (Exception ex)
            {
                loaded.Remove(tabs.SelectedIndex);
                dgvRecords.DataSource = null;
                btnDetails.Enabled = false;
                lblCount.Text = "Records unavailable";
                lblHint.Text = "Unable to load records. Click Refresh to retry.";
                MessageBox.Show(this, ex.Message, "Inventory Records", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void ApplyFilters()
        {
            if (!ready || !loaded.ContainsKey(tabs.SelectedIndex)) return;
            var source = loaded[tabs.SelectedIndex];
            var filtered = FilterRows(source, txtSearch.Text, chkDates.Checked ? (DateTime?)dtpFrom.Value.Date : null,
                chkDates.Checked ? (DateTime?)dtpTo.Value.Date : null);
            dgvRecords.CurrentCell = null;
            dgvRecords.DataSource = filtered;
            if (!dgvRecords.Columns.Contains("ViewAction"))
                dgvRecords.Columns.Add(GridActionIcon.CreateViewColumn());
            dgvRecords.Columns["ViewAction"].DisplayIndex = 0;
            foreach (DataGridViewColumn column in dgvRecords.Columns)
            {
                column.Visible = !column.Name.StartsWith("_", StringComparison.Ordinal);
                if (column.Name == "ViewAction")
                {
                    column.Width = 38;
                    column.MinimumWidth = 38;
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    column.HeaderText = "";
                    continue;
                }
                column.Width = column.ValueType == typeof(DateTime) ? 160 : Math.Max(115, Math.Min(240, column.HeaderText.Length * 8 + 28));
                if (column.Name == "Item" || column.Name.Contains("Remarks")) column.Width = 230;
                if (column.ValueType == typeof(DateTime)) column.DefaultCellStyle.Format = "dd MMM yyyy, HH:mm";
                if (column.ValueType == typeof(decimal)) column.DefaultCellStyle.Format = "N2";
                if (column.Name == "Change") column.DefaultCellStyle.Format = "+#,##0;-#,##0;0";
            }
            lblCount.Text = filtered.Rows.Count + " record(s)";
            lblHint.Text = chkDates.Checked && dtpFrom.Value.Date > dtpTo.Value.Date
                ? "The From date must be on or before the To date."
                : filtered.Rows.Count == 0 ? "No saved records match these filters." : "";
            foreach (DataGridViewRow row in dgvRecords.Rows)
                row.Cells["ViewAction"].ToolTipText = "View saved record details";
            btnDetails.Enabled = dgvRecords.CurrentRow != null;
        }
        internal static DataTable FilterRows(DataTable source, string search, DateTime? from, DateTime? to)
        {
            string term = (search ?? "").Trim();
            var result = source.Clone();
            if (from.HasValue && to.HasValue && from.Value.Date > to.Value.Date) return result;
            foreach (DataRow row in source.Rows)
            {
                if (from.HasValue || to.HasValue)
                {
                    if (row.IsNull("Date")) continue;
                    var date = Convert.ToDateTime(row["Date"]).Date;
                    if ((from.HasValue && date < from.Value.Date) || (to.HasValue && date > to.Value.Date)) continue;
                }
                if (term.Length > 0 && !source.Columns.Cast<DataColumn>().Any(c => !c.ColumnName.StartsWith("_") &&
                    Convert.ToString(row[c]).IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)) continue;
                result.ImportRow(row);
            }
            return result;
        }
        private void OpenRecord(int? rowIndex = null)
        {
            var selected = rowIndex.HasValue ? dgvRecords.Rows[rowIndex.Value] : dgvRecords.CurrentRow;
            var row = selected?.DataBoundItem as DataRowView;
            if (row == null) return;
            try
            {
                var details = repository.Details((InventoryRecordType)tabs.SelectedIndex, Convert.ToInt32(row["_id"]));
                using (var form = new InventoryRecordDetailsForm(details))
                    if (form.ShowDialog(this) == DialogResult.OK) LoadSelectedTab(true);
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Unable to open record", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}
