using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class SupplierQuotationForm : Form
    {
        private readonly SupplierQuotationRepository repository = new SupplierQuotationRepository();
        private TextBox quotationNumberTextBox;

        public SupplierQuotationForm()
        {
            InitializeComponent();
            PremierTheme.Apply(this);
            ConfigureQuotationNumberControl();
            validUntilPicker.Value = DateTime.Today.AddDays(30);
            LoadPurchaseRequests();
            LoadSuppliers();
            LoadRequestItems();
        }

        private void ConfigureQuotationNumberControl()
        {
            suppliersLabel.Text = "Suppliers";
            suppliersCheckedListBox.Size = new System.Drawing.Size(390, 48);
            var quoteNumberLabel = new Label
            {
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                ForeColor = PremierTheme.Ink,
                Location = new System.Drawing.Point(440, 105),
                Text = "Supplier Quotation Number"
            };
            quotationNumberTextBox = new TextBox
            {
                Font = new System.Drawing.Font("Segoe UI", 10F),
                Location = new System.Drawing.Point(440, 130),
                MaxLength = 50,
                Size = new System.Drawing.Size(450, 27)
            };
            detailsGroupBox.Controls.Add(quoteNumberLabel);
            detailsGroupBox.Controls.Add(quotationNumberTextBox);
            quoteNumberLabel.BringToFront();
            quotationNumberTextBox.BringToFront();
        }

        private void LoadPurchaseRequests()
        {
            purchaseRequestComboBox.DataSource = repository.GetApprovedPurchaseRequests();
            purchaseRequestComboBox.DisplayMember = "Number";
        }

        private void LoadSuppliers()
        {
            suppliersCheckedListBox.Items.Clear();
            suppliersCheckedListBox.Items.AddRange(repository.GetActiveSuppliers().Cast<object>().ToArray());
        }

        private void PurchaseRequestComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRequestItems();
        }

        private void LoadRequestItems()
        {
            if (itemsGrid.Columns.Count == 0) return;
            itemsGrid.Rows.Clear();
            var request = purchaseRequestComboBox.SelectedItem as QuotationPurchaseRequest;
            if (request == null) return;
            try
            {
                foreach (DataRow line in repository.GetRequestLines(request.Id).Rows)
                {
                    var quantity = Convert.ToInt32(line["quantity"]);
                    var price = Convert.ToDecimal(line["estimated_unit_price"]);
                    var rowIndex = itemsGrid.Rows.Add(line["pr_detail_id"], line["item_name"], quantity,
                        quantity, price, (quantity * price).ToString("N2"));
                    itemsGrid.Rows[rowIndex].Tag = Convert.ToInt32(line["item_id"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not load the purchase request lines.\n\n" + ex.Message,
                    "Supplier quotation", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveQuotations(object sender, EventArgs e)
        {
            itemsGrid.EndEdit();
            var request = purchaseRequestComboBox.SelectedItem as QuotationPurchaseRequest;
            var selectedSuppliers = suppliersCheckedListBox.CheckedItems.Cast<QuotationSupplier>().ToList();
            if (request == null || selectedSuppliers.Count == 0)
            {
                MessageBox.Show(this, "Select an approved purchase request and at least one supplier.", "Missing details",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (String.IsNullOrWhiteSpace(quotationNumberTextBox.Text))
            {
                MessageBox.Show(this, "Enter the quotation number provided by the supplier.", "Missing quotation number",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                quotationNumberTextBox.Focus();
                return;
            }
            if (validUntilPicker.Value.Date < quoteDatePicker.Value.Date)
            {
                MessageBox.Show(this, "Valid Until must be on or after the quotation issue date.", "Invalid dates",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var quoteLines = new List<QuotationLineInput>();
            foreach (DataGridViewRow row in itemsGrid.Rows)
            {
                int quantity;
                decimal price;
                if (row.Tag == null || !int.TryParse(Convert.ToString(row.Cells["QuotedQuantity"].Value), out quantity) || quantity <= 0 ||
                    !decimal.TryParse(Convert.ToString(row.Cells["QuotedUnitPrice"].Value), out price) || price < 0)
                {
                    MessageBox.Show(this, "Enter a positive quoted quantity and a non-negative unit price for every item.",
                        "Invalid item values", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                quoteLines.Add(new QuotationLineInput
                {
                    PurchaseRequestDetailId = Convert.ToInt32(row.Cells["PrDetailId"].Value),
                    ItemId = Convert.ToInt32(row.Tag),
                    Quantity = quantity,
                    UnitPrice = price
                });
            }

            try
            {
                repository.CreateForSuppliers(request.Id, selectedSuppliers.Select(supplier => supplier.Id),
                    quotationNumberTextBox.Text.Trim(), quoteDatePicker.Value.Date, validUntilPicker.Value.Date, quoteLines);
                MessageBox.Show(this, "Supplier quotation(s) saved successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not save the supplier quotation(s). Check the supplier quotation number and try again.\n\n" + ex.Message,
                    "Supplier quotation", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
