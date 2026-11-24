using System;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class RecentActivityForm : Form
    {
        public RecentActivityForm()
        {
            InitializeComponent();
            cboActivityType.SelectedIndex = 0;
            cboDateRange.SelectedIndex = 0;
        }

        private void ActivityFilters_Changed(object sender, EventArgs e)
        {
            bool custom = cboDateRange.SelectedIndex == 4;
            dtpFrom.Enabled = custom;
            dtpTo.Enabled = custom;
            lblActivityEmpty.Text = string.IsNullOrWhiteSpace(txtSearchActivity.Text)
                && cboActivityType.SelectedIndex <= 0 && cboDateRange.SelectedIndex <= 0
                ? "No inventory activity to display."
                : "No activity matches these filters.";
        }

        private void btnClearFilters_Click(object sender, EventArgs e)
        {
            txtSearchActivity.Clear();
            cboActivityType.SelectedIndex = 0;
            cboDateRange.SelectedIndex = 0;
            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Today;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
