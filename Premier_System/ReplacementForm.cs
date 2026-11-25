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
            cmbDelivery.SelectedIndexChanged += DeliveryChanged;
            cmbDetail.SelectedIndexChanged += DetailChanged;
            numQuantity.ValueChanged += QuantityChanged;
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
            numQuantity.Enabled = CanRequest && available > 0;
            btnSave.Enabled = CanRequest && available > 0 && numQuantity.Value > 0;
            if (item == null)
            {
                lblSummary.Text = "Select a delivery item to review the damaged quantity and the amount still eligible for replacement.";
                lblEligibilityStatus.Text = "Select an item";
                lblEligibilityStatus.BackColor = PremierTheme.HoverAccent;
                lblEligibilityStatus.ForeColor = PremierTheme.Muted;
            }
            else
            {
                string unit = Convert.ToString(item["unit_of_measure"]);
                lblSummary.Text = "Purchase order: " + item["po_number"] + "   |   Supplier: " + item["supplier_name"] + Environment.NewLine +
                    "Damaged: " + item["quantity_damaged"] + " " + unit + "   |   Already requested: " + item["already_requested"] + " " + unit + Environment.NewLine +
                    "Still eligible: " + available + " " + unit +
                    (available == 0 ? Environment.NewLine + "Existing requests cover the damaged quantity, or the purchase order has no outstanding quantity." : "");
                lblEligibilityStatus.Text = available > 0 ? "Request available" : "No quantity available";
                Color back, fore;
                if (available > 0)
                {
                    lblEligibilityStatus.BackColor = Color.FromArgb(237, 248, 239);
                    lblEligibilityStatus.ForeColor = PremierTheme.Success;
                }
                else if (PremierTheme.StatusColors("Out of stock", out back, out fore))
                {
                    lblEligibilityStatus.BackColor = back;
                    lblEligibilityStatus.ForeColor = fore;
                }
            }
            lblQuantityHint.Text = available > 0
                ? "Maximum requestable: " + available.ToString("N0") + " " + (item == null ? "" : Convert.ToString(item["unit_of_measure"]))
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
            var item = cmbDetail.SelectedItem as DataRowView;
            if (item == null || numQuantity.Maximum <= 0) return;
            lblQuantityHint.Text = "Requesting " + numQuantity.Value.ToString("N0") + " of " + numQuantity.Maximum.ToString("N0") + " eligible " + Convert.ToString(item["unit_of_measure"]) + ".";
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
