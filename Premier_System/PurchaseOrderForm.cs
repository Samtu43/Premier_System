using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class PurchaseOrderForm : Form
    {
        public PurchaseOrderForm()
        {
            InitializeComponent();
            cboSupplierQuotation.DataSource = PurchasingDemoData.Quotations.ToList();
            cboSupplierQuotation.DisplayMember = "DisplayText";
        }

        private void DetailValueChanged(object sender, EventArgs e)
        {
            decimal unitPrice;
            decimal.TryParse(txtUnitPrice.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out unitPrice);

            decimal subtotal = nudQuantityOrdered.Value * unitPrice;
            txtSubtotal.Text = subtotal.ToString("N2", CultureInfo.CurrentCulture);
            txtTotalAmount.Text = subtotal.ToString("N2", CultureInfo.CurrentCulture);
        }
    }
}
