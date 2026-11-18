using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class SupplierQuotationForm : Form
    {
        public SupplierQuotationForm()
        {
            InitializeComponent();
            validUntilPicker.Value = DateTime.Today.AddDays(30);
            LoadPurchaseRequests();
            LoadSuppliers();
            LoadRequestItems();
        }

        private void LoadPurchaseRequests()
        {
            purchaseRequestComboBox.DataSource = PurchasingDemoData.PurchaseRequests
                .Where(request => request.ApprovalStatus == "Approved").ToList();
            purchaseRequestComboBox.DisplayMember = "Number";
        }

        private void LoadSuppliers()
        {
            suppliersCheckedListBox.Items.AddRange(PurchasingDemoData.Suppliers.Cast<object>().ToArray());
        }

        private void PurchaseRequestComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRequestItems();
        }

        private void LoadRequestItems()
        {
            if (itemsGrid.Columns.Count == 0) return;
            itemsGrid.Rows.Clear();
            var request = purchaseRequestComboBox.SelectedItem as DemoPurchaseRequest;
            if (request == null) return;
            foreach (var line in request.Lines)
                itemsGrid.Rows.Add(line.PrDetailId, line.ItemName, line.RequestedQuantity,
                    line.RequestedQuantity, line.UnitPrice, line.Subtotal);
        }

        private void SaveQuotations(object sender, EventArgs e)
        {
            itemsGrid.EndEdit();
            var request = purchaseRequestComboBox.SelectedItem as DemoPurchaseRequest;
            var selectedSuppliers = suppliersCheckedListBox.CheckedItems.Cast<string>().ToList();
            if (request == null || selectedSuppliers.Count == 0)
            {
                MessageBox.Show(this, "Select a purchase request and at least one supplier.", "Missing details",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (validUntilPicker.Value.Date < quoteDatePicker.Value.Date)
            {
                MessageBox.Show(this, "Valid Until must be on or after the quotation issue date.", "Invalid dates",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var quoteLines = new List<DemoQuotationLine>();
            foreach (DataGridViewRow row in itemsGrid.Rows)
            {
                int quantity;
                decimal price;
                if (!int.TryParse(Convert.ToString(row.Cells["QuotedQuantity"].Value), out quantity) || quantity <= 0 ||
                    !decimal.TryParse(Convert.ToString(row.Cells["QuotedUnitPrice"].Value), out price) || price < 0)
                {
                    MessageBox.Show(this, "Enter a positive quoted quantity and a valid unit price for every item.",
                        "Invalid item values", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                quoteLines.Add(new DemoQuotationLine
                {
                    PrDetailId = Convert.ToInt32(row.Cells["PrDetailId"].Value),
                    ItemName = Convert.ToString(row.Cells["ItemName"].Value),
                    RequestedQuantity = Convert.ToInt32(row.Cells["RequestedQuantity"].Value),
                    QuotedQuantity = quantity,
                    UnitPrice = price
                });
            }
            foreach (var supplier in selectedSuppliers)
                PurchasingDemoData.AddQuotation(request, supplier, quoteDatePicker.Value.Date, validUntilPicker.Value.Date,
                    quoteLines.Select(line => new DemoQuotationLine
                    {
                        PrDetailId = line.PrDetailId,
                        ItemName = line.ItemName,
                        RequestedQuantity = line.RequestedQuantity,
                        QuotedQuantity = line.QuotedQuantity,
                        UnitPrice = line.UnitPrice
                    }).ToList());
            DialogResult = DialogResult.OK;
            Close();
        }

        private void ItemsGrid_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            UpdateGridSubtotal(itemsGrid, e.RowIndex);
        }

        internal static void UpdateGridSubtotal(DataGridView grid, int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= grid.Rows.Count) return;
            int quantity;
            decimal price;
            var row = grid.Rows[rowIndex];
            if (int.TryParse(Convert.ToString(row.Cells["QuotedQuantity"].Value), out quantity) &&
                decimal.TryParse(Convert.ToString(row.Cells["QuotedUnitPrice"].Value), out price))
                row.Cells["Subtotal"].Value = (quantity * price).ToString("N2");
        }
    }
}
