using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;

namespace Premier_System
{
    public partial class ReplenishmentRevisionDetailsForm : Form
    {
        public ReplenishmentRevisionDetailsForm()
        {
            InitializeComponent();
            PremierTheme.Apply(this);
            PremierTheme.StyleGrid(dgvChanges);
            remarksLayout.ClientSizeChanged += (sender, e) => LayoutRemarks();
            Shown += (sender, e) => LayoutRemarks();
            btnClose.Click += (sender, e) => Close();
        }

        internal ReplenishmentRevisionDetailsForm(DataRow revision, DataTable items) : this()
        {
            var date = Convert.ToDateTime(revision["Resubmitted On (UTC)"]).AddHours(8);
            lblMeta.Text = date.ToString("dd MMM yyyy, HH:mm") + " (PH) · " + Convert.ToString(revision["Resubmitted By"]);
            string purchasing = Convert.ToString(revision["Purchasing Remarks"]);
            txtPurchasing.Text = "Purchasing: " + purchasing;
            txtPurchasing.Visible = !String.IsNullOrWhiteSpace(purchasing);
            var changes = QuantityChanges(revision, items);
            dgvChanges.DataSource = changes;
            foreach (DataGridViewColumn column in dgvChanges.Columns)
            {
                column.HeaderText = column.HeaderText.ToUpperInvariant();
                column.MinimumWidth = column.Name == "Item" ? 180 : 90;
                column.FillWeight = column.Name == "Item" ? 240 : 100;
            }
            lblEmpty.Visible = changes.Rows.Count == 0;
            if (lblEmpty.Visible) lblEmpty.BringToFront();
            Shown += (sender,e) => { dgvChanges.ClearSelection(); dgvChanges.CurrentCell = null; };
        }

        private void LayoutRemarks()
        {
            int width = Math.Max(100, remarksLayout.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 8);
            foreach (Control label in remarksLayout.Controls)
                label.MaximumSize = new Size(width, 0);
        }

        internal static DataTable QuantityChanges(DataRow revision, DataTable items)
        {
            var table = new DataTable();
            foreach (var name in new[] { "Item", "Before", "After", "Unit" }) table.Columns.Add(name);
            try
            {
                var before = ParseQuantities(Convert.ToString(revision["Previous Quantities"]));
                var after = ParseQuantities(Convert.ToString(revision["Revised Quantities"]));
                foreach (var id in before.Keys.Union(after.Keys))
                {
                    decimal previous, revised;
                    bool had = before.TryGetValue(id, out previous), has = after.TryGetValue(id, out revised);
                    if (had && has && previous == revised) continue;
                    var item = items.AsEnumerable().FirstOrDefault(row => items.Columns.Contains("_item_id") && Convert.ToString(row["_item_id"]) == id);
                    table.Rows.Add(item == null ? "Item #" + id : Convert.ToString(item["Item"]),
                        had ? previous.ToString("0.####", CultureInfo.CurrentCulture) : "—",
                        has ? revised.ToString("0.####", CultureInfo.CurrentCulture) : "—",
                        item == null ? "—" : Convert.ToString(item["Unit"]));
                }
            }
            catch (Exception ex) when (ex is XmlException || ex is FormatException || ex is InvalidOperationException || ex is OverflowException)
            {
                table.Clear();
                table.Rows.Add("Quantity history unavailable", "—", "—", "—");
            }
            return table;
        }

        private static Dictionary<string, decimal> ParseQuantities(string xml)
        {
            if (String.IsNullOrWhiteSpace(xml)) throw new FormatException("Missing saved quantities.");
            return XDocument.Parse(xml).Descendants("Line").ToDictionary(
                line => (string)line.Element("ItemId") ?? throw new FormatException("Missing item."),
                line => Decimal.Parse((string)line.Element("Quantity"), CultureInfo.InvariantCulture));
        }
    }
}
