using System;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class StockAlertsForm : Form
    {
        public StockAlertsForm()
        {
            InitializeComponent();
        }
        private void btnRequestReplenishment_Click(object sender, EventArgs e)
        {
            using (var form = new ReplenishmentRequestForm())
            {
                form.ShowDialog(this);
            }
        }
    }
}
