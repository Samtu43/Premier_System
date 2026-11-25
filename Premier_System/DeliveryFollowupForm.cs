using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
namespace Premier_System
{
    public partial class DeliveryFollowupForm : Form
    {
        private readonly DeliveryRepository repository = new DeliveryRepository();
        private int? followupId;
        private DataRow record;
        public DeliveryFollowupForm()
        {
            InitializeComponent();
            PremierTheme.Apply(this);
            btnReceive.BackColor = PremierTheme.Accent;
            btnReceive.ForeColor = Color.White;
            btnReceive.FlatAppearance.BorderColor = PremierTheme.Accent;
            btnReceive.FlatAppearance.MouseOverBackColor = PremierTheme.DarkAccent;
            btnReceive.FlatAppearance.MouseDownBackColor = Color.FromArgb(12, 61, 127);
            btnCancelRemaining.ForeColor = PremierTheme.Danger;
            lblAcceptedValue.ForeColor = PremierTheme.Success;
            pnlProgressTrack.BackColor = PremierTheme.SkyTint;
            pnlProgressFill.BackColor = PremierTheme.Accent;
            pnlProgressTrack.SizeChanged += (sender, e) => UpdateProgress();
            lblStatus.SizeChanged += (sender, e) => PremierTheme.Round(lblStatus, 6);
            foreach (var panel in new[] { pnlSummary, pnlRequested, pnlAccepted, pnlRemaining, pnlHistory, pnlCancellation })
            {
                panel.SizeChanged += (sender, e) => PremierTheme.Round((Control)sender, 10);
                PremierTheme.Round(panel, 10);
            }
            pnlCancellation.SizeChanged += (sender, e) =>
            {
                txtCancelReason.Width = Math.Max(100, pnlCancellation.ClientSize.Width - 28);
                lblHint.Width = Math.Max(100, pnlCancellation.ClientSize.Width - 28);
            };


            Load += (sender, e) => { if (LicenseManager.UsageMode != LicenseUsageMode.Designtime && followupId.HasValue) LoadDetails(); };
            btnClose.Click += (sender, e) => Close();
            btnReceive.Click += ReceiveFollowup;
            btnCancelRemaining.Click += CancelRemaining;
            btnPrint.Click += (sender, e) =>
            {
                if (followupId.HasValue && record != null)
                    BusinessDocumentPrinting.Preview(this, BusinessDocumentKind.Followup, followupId.Value);
            };
        }
        public DeliveryFollowupForm(int id) : this() { followupId = id; }
        private void LoadDetails()
        {
            try
            {
                record = repository.Followup(followupId.Value);
                lblTitle.Text = Convert.ToString(record["Type"]) + " follow-up";
                RenderSummary();
                dgvReceipts.DataSource = repository.FollowupReceipts(followupId.Value);
                foreach (DataGridViewColumn column in dgvReceipts.Columns)
                { column.Width = 145; if (column.ValueType == typeof(DateTime)) column.DefaultCellStyle.Format = "dd MMM yyyy, HH:mm"; }
                string role = UserSession.Current?.Role;
                bool active = Convert.ToString(record["Status"]) == "Requested" || Convert.ToString(record["Status"]) == "Partially Received";
                btnReceive.Text = "Receive " + record["Type"];
                btnReceive.Enabled = active && Convert.ToInt32(record["_max_receivable"]) > 0 && (role == "Warehouse" || role == "Admin");
                btnCancelRemaining.Enabled = txtCancelReason.Enabled = active && UserSession.CanManageStock;
                btnPrint.Enabled = followupId.HasValue && record != null && UserSession.CanViewDeliveries;
                lblHint.Text = "A cancellation reason is required. Accepted goods and receipt history are kept.";
                pnlCancellation.Visible = btnCancelRemaining.Enabled;
                layoutRoot.RowStyles[5].Height = btnCancelRemaining.Enabled ? 96 * DeviceDpi / 96F : 0;
                bool hasReceipts = dgvReceipts.Rows.Count > 0;
                dgvReceipts.Visible = hasReceipts;
                lblEmptyReceipts.Visible = !hasReceipts;
                lblEmptyReceipts.Text = Convert.ToString(record["Status"]) == "Completed"
                    ? "This request is completed. Older requests may not have linked receipt history."
                    : "No receipts yet. Receive the goods when the supplier delivers them.";
                lblHistoryTitle.Text = "Receipt history" + (hasReceipts ? " (" + dgvReceipts.Rows.Count + ")" : "");
            }
            catch (Exception ex) { btnReceive.Enabled = btnCancelRemaining.Enabled = btnPrint.Enabled = false; MessageBox.Show(this, ex.Message, "Follow-up unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private string RecordText(string column)
        {
            if (record == null || record.IsNull(column)) return "-";
            return record[column] is DateTime ? ((DateTime)record[column]).ToString("dd MMM yyyy, HH:mm") : Convert.ToString(record[column]);
        }
        private void RenderSummary()
        {
            lblItem.Text = RecordText("Item");
            lblReferences.Text = RecordText("Receiving Memo") + "  |  " + RecordText("PO Number");
            lblMeta.Text = RecordText("Supplier") + "  |  Requested " + RecordText("Request Date");
            lblRemarks.Text = RecordText("Remarks");
            if (RecordText("Status") == "Cancelled")
                lblRemarks.Text += " | Cancelled: " + RecordText("Cancellation Reason") + " | " + RecordText("Cancelled By") + " | " + RecordText("Cancelled On");
            detailsTip.SetToolTip(lblRemarks, lblRemarks.Text);
            lblRequestedValue.Text = RecordText("Requested") + " " + RecordText("Unit");
            lblAcceptedValue.Text = RecordText("Accepted") + " " + RecordText("Unit");
            lblRemainingValue.Text = RecordText("Remaining") + " " + RecordText("Unit");
            lblRemainingValue.ForeColor = RecordText("Status") == "Cancelled" ? PremierTheme.Muted : PremierTheme.Accent;
            lblStatus.Text = RecordText("Status");
            Color background, foreground;
            PremierTheme.StatusColors(lblStatus.Text, out background, out foreground);
            lblStatus.BackColor = background;
            lblStatus.ForeColor = foreground;
            PremierTheme.Round(lblStatus, 6);
            UpdateProgress();
        }
        private void UpdateProgress()
        {
            if (record == null) return;
            decimal requested = Convert.ToDecimal(record["Requested"]);
            decimal accepted = Convert.ToDecimal(record["Accepted"]);
            decimal ratio = requested <= 0 ? 0 : Math.Min(1, Math.Max(0, accepted / requested));
            pnlProgressFill.Width = (int)(pnlProgressTrack.ClientSize.Width * ratio);
            lblProgress.Text = accepted.ToString("N0") + " of " + requested.ToString("N0") + " accepted";
        }
        private void ReceiveFollowup(object sender, EventArgs e)
        {
            if (!followupId.HasValue || !btnReceive.Enabled) return;
            try
            {
                using (var form = new ReceivingForm(followupId.Value)) form.ShowDialog(this);
                LoadDetails();
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Unable to open receiving", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private void CancelRemaining(object sender, EventArgs e)
        {
            if (!followupId.HasValue || !btnCancelRemaining.Enabled) return;
            if (String.IsNullOrWhiteSpace(txtCancelReason.Text)) { MessageBox.Show(this, "Enter a cancellation reason."); txtCancelReason.Focus(); return; }
            if (MessageBox.Show(this, "Cancel the unreceived balance? Accepted goods and receipt history will be kept.", "Cancel remaining quantity", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try { repository.CancelFollowup(followupId.Value, txtCancelReason.Text.Trim()); LoadDetails(); }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Cancellation not saved", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}
