using System;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Windows.Forms;
namespace Premier_System
{
    public partial class ReplacementForm : Form
    {
        private readonly DeliveryRepository repository = new DeliveryRepository();
        private DataTable candidates;
        private bool CanRequest { get { return UserSession.CanManageStock; } }
        public ReplacementForm()
        {
            InitializeComponent();
            PremierTheme.Apply(this);
            pnlSelection.BackColor = pnlQuantity.BackColor = Color.White;
            pnlEligibility.BackColor = PremierTheme.SkyTint;
            foreach (var panel in new[] { pnlSelection, pnlEligibility, pnlQuantity })
            {
                panel.SizeChanged += (sender, e) => PremierTheme.Round(panel, 10);
                PremierTheme.Round(panel, 10);
            }
            lblEligibilityStatus.SizeChanged += (sender, e) => PremierTheme.Round(lblEligibilityStatus, 7);
            PremierTheme.StyleButton(btnSave);
            PremierTheme.StyleButton(btnCancel);
            cmbDelivery.SelectedIndexChanged += CandidateChanged;
            numQuantity.ValueChanged += QuantityChanged;
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime) LoadDetails();
        }
        private void LoadDetails()
        {
            try
            {
                candidates = repository.ReplacementCandidates();
                candidates.Columns.Add("display", typeof(string));
                foreach (DataRow row in candidates.Rows)
                    row["display"] = "Delivery #" + row["delivery_id"] + " (" + row["rm_number"] + ")  |  " +
                        row["item_name"] + "  |  " + Convert.ToString(row["request_type"]);
                cmbDelivery.DisplayMember = "display";
                cmbDelivery.ValueMember = "delivery_detail_id";
                cmbDelivery.DataSource = candidates;
                CandidateChanged(this, EventArgs.Empty);
            }
            catch (Exception ex) { btnSave.Enabled = false; MessageBox.Show(this, ex.Message, "Replacement", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private void CandidateChanged(object sender, EventArgs e)
        {
            var item = cmbDelivery.SelectedItem as DataRowView;
            int available = item == null ? 0 : Convert.ToInt32(item["requestable"]);
            string poStatus = item == null ? "" : Convert.ToString(item["purchase_order_status"]);
            bool orderOpen = String.Equals(poStatus, "Open", StringComparison.OrdinalIgnoreCase) ||
                String.Equals(poStatus, "Partially Delivered", StringComparison.OrdinalIgnoreCase);
            numQuantity.Maximum = Math.Max(0, available);
            numQuantity.Value = available > 0 ? Math.Min(available, Math.Max(1, numQuantity.Value)) : 0;
            numQuantity.Enabled = CanRequest && available > 0;
            btnSave.Enabled = CanRequest && available > 0 && numQuantity.Value > 0;
            if (item == null)
            {
                lblSummary.Text = candidates != null && candidates.Rows.Count == 0
                    ? "No unrequested damage or shortage quantities are currently available."
                    : "Select a delivery number to review its damage or shortage quantity.";
                lblEligibilityStatus.Text = "Select a delivery";
                lblEligibilityStatus.BackColor = PremierTheme.HoverAccent;
                lblEligibilityStatus.ForeColor = PremierTheme.Muted;
            }
            else
            {
                string unit = Convert.ToString(item["unit_of_measure"]);
                string requestType = Convert.ToString(item["request_type"]);
                lblSummary.Text = "Purchase order: " + item["po_number"] + "   |   Supplier: " + item["supplier_name"] +
                    "   |   PO status: " + poStatus + Environment.NewLine +
                    "Item: " + item["item_name"] + "   |   Request type: " + requestType + Environment.NewLine +
                    "Damaged: " + item["quantity_damaged"] + " " + unit + "   |   Short: " + item["quantity_short"] + " " + unit + Environment.NewLine +
                    "Requested: " + item["already_requested"] + " " + unit + "   |   Delivered: " + item["already_delivered"] +
                    " " + unit + "   |   Available: " + available + " " + unit;
                lblEligibilityStatus.Text = available > 0 ? requestType + " available" : orderOpen ? "No quantity available" : "PO is not open";
                Color back, fore;
                if (available > 0)
                {
                    lblEligibilityStatus.BackColor = Color.FromArgb(237, 248, 239);
                    lblEligibilityStatus.ForeColor = PremierTheme.Success;
                }
                else if (!orderOpen)
                {
                    lblEligibilityStatus.BackColor = PremierTheme.HoverAccent;
                    lblEligibilityStatus.ForeColor = PremierTheme.Muted;
                }
                else if (PremierTheme.StatusColors("Out of stock", out back, out fore))
                {
                    lblEligibilityStatus.BackColor = back;
                    lblEligibilityStatus.ForeColor = fore;
                }
            }
            lblQuantityHint.Text = available > 0
                ? "Maximum requestable: " + available.ToString("N0") + " " + (item == null ? "" : Convert.ToString(item["unit_of_measure"]))
                : item != null && !orderOpen
                    ? "This purchase order is " + Convert.ToString(item["purchase_order_status"]) + "; new follow-up requests are unavailable."
                    : "No quantity is currently eligible to request.";
            UpdateQuantityHint();
        }

        private void QuantityChanged(object sender, EventArgs e)
        {
            btnSave.Enabled = CanRequest && numQuantity.Maximum > 0 && numQuantity.Value > 0;
            UpdateQuantityHint();
        }

        private void UpdateQuantityHint()
        {
            var item = cmbDelivery.SelectedItem as DataRowView;
            if (item == null || numQuantity.Maximum <= 0) return;
            lblQuantityHint.Text = "Requesting " + numQuantity.Value.ToString("N0") + " of " + numQuantity.Maximum.ToString("N0") + " eligible " + Convert.ToString(item["unit_of_measure"]) + ".";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var candidate = cmbDelivery.SelectedItem as DataRowView;
            if (!CanRequest || !btnSave.Enabled || candidate == null || numQuantity.Value < 1) return;
            try
            {
                repository.Request(Convert.ToInt32(candidate["delivery_detail_id"]),
                    Convert.ToString(candidate["request_type"]), Decimal.ToInt32(numQuantity.Value), txtRemarks.Text.Trim());
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Request not saved", MessageBoxButtons.OK, MessageBoxIcon.Warning); LoadDetails(); }
        }
    }
}
