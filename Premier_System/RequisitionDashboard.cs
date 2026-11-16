using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class RequisitionDashboard : UserControl
    {
        private readonly DataTable requisitions = new DataTable();

        public RequisitionDashboard()
        {
            InitializeComponent();
            ConfigureCards();
            Resize += (sender, e) => LayoutCards();
            requisitions.Columns.Add("RequisitionNo");
            requisitions.Columns.Add("Requestor");
            requisitions.Columns.Add("Department");
            requisitions.Columns.Add("Date");
            requisitions.Columns.Add("Status");
            dgvRequisitions.DataSource = requisitions;
            RefreshRequisitionView();
        }

        private void ConfigureCards()
        {
            ConfigureCard(pnlCardPending, lblCardPendingCount, "Pending");
            ConfigureCard(pnlCardRevision, lblCardRevisionCount, "For Revision");
            ConfigureCard(pnlCardProcurement, lblCardProcurementCount, "For Procurement");
            ConfigureCard(pnlCardFulfilled, lblCardFulfilledCount, "Fulfilled");

            pnlCardPending.Click += FilterCard_Click;
            pnlCardRevision.Click += FilterCard_Click;
            pnlCardProcurement.Click += FilterCard_Click;
            pnlCardFulfilled.Click += FilterCard_Click;
            LayoutCards();
        }

        private void LayoutCards()
        {
            const int left = 20;
            const int gap = 10;
            const int right = 20;
            var cards = new[] { pnlCardPending, pnlCardRevision, pnlCardProcurement, pnlCardFulfilled };
            var cardWidth = Math.Max(128, (ClientSize.Width - left - right - gap * (cards.Length - 1)) / cards.Length);

            for (var i = 0; i < cards.Length; i++)
            {
                cards[i].Location = new Point(left + i * (cardWidth + gap), 65);
                cards[i].Size = new Size(cardWidth, 74);
            }
        }

        private void ConfigureCard(Panel card, Label count, string title)
        {
            card.BackColor = Color.White;
            card.Name = "card" + title.Replace(" ", "");
            card.Tag = title;
            card.Cursor = Cursors.Hand;

            var titleLabel = new Label();
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(83, 93, 100);
            titleLabel.Location = new Point(10, 10);
            titleLabel.Text = title;
            titleLabel.Cursor = Cursors.Hand;
            titleLabel.Click += (sender, e) => FilterCard_Click(card, e);

            count.AutoSize = true;
            count.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            count.ForeColor = Color.FromArgb(43, 53, 61);
            count.Location = new Point(10, 32);
            count.Text = "0";
            count.Cursor = Cursors.Hand;
            count.Click += (sender, e) => FilterCard_Click(card, e);

            card.Controls.Add(titleLabel);
            card.Controls.Add(count);
        }

        private void btnNewRequisition_Click(object sender, EventArgs e)
        {
            using (var form = new RequisitionForm())
                form.ShowDialog(FindForm());
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cboStatusFilter.SelectedIndex = 0;
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            RefreshRequisitionView();
        }

        private void FilterCard_Click(object sender, EventArgs e)
        {
            var card = sender as Panel;
            if (card == null) return;
            cboStatusFilter.SelectedItem = card.Tag.ToString();
        }

        private void RefreshRequisitionView()
        {
            var search = txtSearch.Text.Trim().Replace("'", "''");
            var status = cboStatusFilter.SelectedItem as string;
            var filters = new System.Collections.Generic.List<string>();
            if (!String.IsNullOrEmpty(status) && status != "All statuses")
                filters.Add("Status = '" + status.Replace("'", "''") + "'");
            if (!String.IsNullOrEmpty(search))
                filters.Add("(RequisitionNo LIKE '%" + search + "%' OR Requestor LIKE '%" + search + "%' OR Department LIKE '%" + search + "%')");

            requisitions.DefaultView.RowFilter = String.Join(" AND ", filters);
            lblCardPendingCount.Text = requisitions.Select("Status = 'Pending'").Length.ToString();
            lblCardRevisionCount.Text = requisitions.Select("Status = 'For Revision'").Length.ToString();
            lblCardProcurementCount.Text = requisitions.Select("Status = 'For Procurement'").Length.ToString();
            lblCardFulfilledCount.Text = requisitions.Select("Status = 'Fulfilled'").Length.ToString();
        }

        private void dgvRequisitions_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            using (var form = new RequisitionForm())
                form.ShowDialog(FindForm());
        }
    }
}
