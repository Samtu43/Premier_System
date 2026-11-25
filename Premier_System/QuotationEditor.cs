using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class QuotationEditor : Form
    {
        private readonly DemoSupplierQuotation quotation;

        public QuotationEditor(DemoSupplierQuotation quotation)
        {
            InitializeComponent();
            PremierTheme.Apply(this);
            AutoScroll = true;
            this.quotation = quotation;
            PopulateQuotation();
        }

        private void PopulateQuotation()
        {
            numberTextBox.Text = quotation.Number;
            purchaseRequestTextBox.Text = quotation.PurchaseRequest.Number;
            supplierTextBox.Text = quotation.Supplier;
            quoteDateTextBox.Text = quotation.QuoteDate.ToShortDateString();
            validUntilPicker.Value = quotation.ValidUntil;

            var index = statusComboBox.Items.IndexOf(quotation.Status);
            statusComboBox.SelectedIndex = index >= 0 ? index : 0;

            foreach (var line in quotation.Lines)
                itemsGrid.Rows.Add(line.PrDetailId, line.ItemName, line.RequestedQuantity,
                    line.QuotedQuantity, line.UnitPrice, line.Subtotal.ToString("N2"));
        }

        private void Save(object sender, EventArgs e)
        {
            itemsGrid.EndEdit();
            if (validUntilPicker.Value.Date < quotation.QuoteDate.Date)
            {
                MessageBox.Show(this, "Valid Until must be on or after the quotation date.", "Invalid date",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var lines = new List<DemoQuotationLine>();
            foreach (DataGridViewRow row in itemsGrid.Rows)
            {
                int quantity;
                decimal price;
                if (!int.TryParse(Convert.ToString(row.Cells["QuotedQuantity"].Value), out quantity) || quantity <= 0 ||
                    !decimal.TryParse(Convert.ToString(row.Cells["QuotedUnitPrice"].Value), out price) || price < 0)
                {
                    MessageBox.Show(this, "Enter a positive quoted quantity and valid unit price for every item.", "Invalid item values",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                lines.Add(new DemoQuotationLine
                {
                    PrDetailId = Convert.ToInt32(row.Cells["PrDetailId"].Value),
                    ItemName = Convert.ToString(row.Cells["ItemName"].Value),
                    RequestedQuantity = Convert.ToInt32(row.Cells["RequestedQuantity"].Value),
                    QuotedQuantity = quantity,
                    UnitPrice = price
                });
            }

            quotation.ValidUntil = validUntilPicker.Value.Date;
            quotation.Status = Convert.ToString(statusComboBox.SelectedItem);
            quotation.Lines = lines;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void ItemsGrid_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            SupplierQuotationForm.UpdateGridSubtotal(itemsGrid, e.RowIndex);
        }
    }
}
