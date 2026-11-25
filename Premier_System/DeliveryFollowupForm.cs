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
            Load += (sender, e) => { if (LicenseManager.UsageMode != LicenseUsageMode.Designtime && followupId.HasValue) LoadDetails(); };
            btnClose.Click += (sender, e) => Close();
            btnReceive.Click += ReceiveFollowup;
            btnCancelRemaining.Click += CancelRemaining;
        }
        public DeliveryFollowupForm(int id) : this() { followupId = id; }
        private void LoadDetails()
        {
            try
            {
                record = repository.Followup(followupId.Value);
                lblTitle.Text = Convert.ToString(record["Type"]) + " follow-up";
                txtSummary.Text = String.Join(Environment.NewLine, record.Table.Columns.Cast<DataColumn>()
                    .Where(c => !c.ColumnName.StartsWith("_")).Select(c => c.ColumnName + ": " +
                    (record.IsNull(c) ? "-" : record[c] is DateTime ? ((DateTime)record[c]).ToString("dd MMM yyyy, HH:mm") : Convert.ToString(record[c]))));
                dgvReceipts.DataSource = repository.FollowupReceipts(followupId.Value);
                foreach (DataGridViewColumn column in dgvReceipts.Columns)
                { column.Width = 145; if (column.ValueType == typeof(DateTime)) column.DefaultCellStyle.Format = "dd MMM yyyy, HH:mm"; }
                string role = UserSession.Current?.Role;
                bool active = Convert.ToString(record["Status"]) == "Requested" || Convert.ToString(record["Status"]) == "Partially Received";
                btnReceive.Text = "Receive " + record["Type"];
                btnReceive.Enabled = active && Convert.ToInt32(record["_max_receivable"]) > 0 && (role == "Warehouse" || role == "Admin");
                btnCancelRemaining.Enabled = txtCancelReason.Enabled = active && (role == "Warehouse" || role == "Admin" || role == "Purchasing");
                lblHint.Text = "Only accepted goods increase stock. Older completed requests may not have receipt links.";
            }
            catch (Exception ex) { btnReceive.Enabled = btnCancelRemaining.Enabled = false; MessageBox.Show(this, ex.Message, "Follow-up unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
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
