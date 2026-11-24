using System;
using System.Windows.Forms;

namespace Premier_System
{
    internal partial class PurchaseRequestReviewDialog : Form
    {
        public string BudgetStatus { get { return Convert.ToString(budgetStatus.SelectedItem); } }
        public string ApprovalStatus { get { return Convert.ToString(approvalStatus.SelectedItem); } }

        public PurchaseRequestReviewDialog(string forRf, string preparedBy, string requestDate,
            string totalAmount, string budget, string approval)
        {
            InitializeComponent();
            PremierTheme.Apply(this);
            AutoScroll = true;
            txtForRf.Text = forRf;
            txtRequestedBy.Text = preparedBy;
            txtRequestDate.Text = requestDate;
            SetSelectedValue(budgetStatus, budget);
            SetSelectedValue(approvalStatus, approval);
            UpdateAmounts();
        }

        private static void SetSelectedValue(ComboBox combo, string value)
        {
            var index = combo.Items.IndexOf(value);
            combo.SelectedIndex = index >= 0 ? index : 0;
        }

        private void Amount_ValueChanged(object sender, EventArgs e)
        {
            UpdateAmounts();
        }

        private void UpdateAmounts()
        {
            var amount = quantity.Value * estimatedUnitPrice.Value;
            subtotal.Text = amount.ToString("C2");
            totalAmountField.Text = amount.ToString("C2");
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
