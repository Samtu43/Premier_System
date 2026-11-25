using System;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
namespace Premier_System
{
    public partial class ReplacementForm : Form
    {
        private readonly DeliveryRepository repository = new DeliveryRepository();
        private DataTable candidates;
        private bool CanRequest { get { return UserSession.Current != null && (UserSession.Current.Role == "Warehouse" || UserSession.Current.Role == "Admin" || UserSession.Current.Role == "Purchasing"); } }
        public ReplacementForm()
        {
            InitializeComponent();
            PremierTheme.Apply(this);
            cmbDelivery.SelectedIndexChanged += DeliveryChanged;
            cmbDetail.SelectedIndexChanged += DetailChanged;
            numQuantity.ValueChanged += (sender, e) => btnSave.Enabled = CanRequest && numQuantity.Maximum > 0 && numQuantity.Value > 0;
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime) LoadDetails();
        }
        private void LoadDetails()
        {
            try
            {
                candidates = repository.ReplacementCandidates();
                var deliveries = candidates.DefaultView.ToTable(true, "delivery_id", "rm_number", "supplier_name");
                deliveries.Columns.Add("display", typeof(string));
                foreach (DataRow row in deliveries.Rows) row["display"] = row["rm_number"] + " - " + row["supplier_name"];
                cmbDelivery.DisplayMember = "display";
                cmbDelivery.ValueMember = "delivery_id";
                cmbDelivery.DataSource = deliveries;
                DeliveryChanged(this, EventArgs.Empty);
            }
            catch (Exception ex) { btnSave.Enabled = false; MessageBox.Show(this, ex.Message, "Replacement", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private void DeliveryChanged(object sender, EventArgs e)
        {
            if (candidates == null || !(cmbDelivery.SelectedValue is int)) { btnSave.Enabled = false; return; }
            var view = new DataView(candidates) { RowFilter = "delivery_id=" + Convert.ToInt32(cmbDelivery.SelectedValue) };
            cmbDetail.DisplayMember = "item_name";
            cmbDetail.ValueMember = "delivery_detail_id";
            cmbDetail.DataSource = view;
            DetailChanged(this, EventArgs.Empty);
        }
        private void DetailChanged(object sender, EventArgs e)
        {
            var item = cmbDetail.SelectedItem as DataRowView;
            int available = item == null ? 0 : Convert.ToInt32(item["requestable"]);
            numQuantity.Maximum = Math.Max(0, available);
            numQuantity.Value = available > 0 ? Math.Min(available, Math.Max(1, numQuantity.Value)) : 0;
            numQuantity.Enabled = btnSave.Enabled = CanRequest && available > 0;
            lblSummary.Text = item == null ? "No damaged deliveries are available for a replacement request." :
                "PO: " + item["po_number"] + "\r\nDamaged: " + item["quantity_damaged"] + " " + item["unit_of_measure"] +
                " | Already requested: " + item["already_requested"] + "\r\nAvailable to request: " + available + " " + item["unit_of_measure"] +
                (available == 0 ? "\r\nExisting requests already cover this item or the PO has no outstanding quantity." : "");
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!CanRequest || !btnSave.Enabled || !(cmbDetail.SelectedValue is int) || numQuantity.Value < 1) return;
            try
            {
                repository.Request(Convert.ToInt32(cmbDetail.SelectedValue), Decimal.ToInt32(numQuantity.Value), txtRemarks.Text.Trim());
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Request not saved", MessageBoxButtons.OK, MessageBoxIcon.Warning); LoadDetails(); }
        }
    }
}
