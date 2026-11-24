using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class RecentActivityForm : Form
    {

        private List<Usp_inventory_movement_getResult> activities =
            new List<Usp_inventory_movement_getResult>();

        private Dictionary<int, string> itemUnits =
            new Dictionary<int, string>();

        private bool ready;

        public RecentActivityForm()
        {
            InitializeComponent();

            cboActivityType.SelectedIndex = 0;
            cboDateRange.SelectedIndex = 0;

            Load += RecentActivityForm_Load;
        }

        private void RecentActivityForm_Load(object sender, EventArgs e)
        {
            if (DesignMode ||
                LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            LoadActivities();
        }


        //________________________
        // LOADS
        //________________________

        private void LoadActivities()
        {
            try
            {
                using (var db = new premier_dbDataContext(
                    Properties.Settings.Default.PremierDBConnectionString))
                {
                    db.CommandTimeout = 15;

                    activities = db.Usp_inventory_movement_get(
                        null, null, null, null).ToList();

                    // Movement results do not include unit of measure.
                    itemUnits = db.Usp_items_get(null, null, false, false)
                        .ToList()
                        .Where(item => item.Item_id.HasValue)
                        .GroupBy(item => item.Item_id.Value)
                        .ToDictionary(
                            group => group.Key,
                            group => group.First().Unit_of_measure);
                }

                ready = true;
                ApplyFilters();
            }
            catch (SqlException ex)
            {
                dgvActivity.Rows.Clear();
                lblActivityEmpty.Text = "Unable to load inventory activity.";
                lblActivityEmpty.Visible = true;
                lblActivityCount.Text = "Activity unavailable";

                MessageBox.Show(
                    this,
                    ex.Message,
                    "Recent activity",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void ApplyFilters()
        {
            if (!ready)
                return;

            dgvActivity.Rows.Clear();

            DateTime? dateFrom = null;
            DateTime? dateTo = null;

            switch (cboDateRange.SelectedIndex)
            {
                case 1: // Today
                    dateFrom = DateTime.Today;
                    dateTo = DateTime.Today.AddDays(1);
                    break;

                case 2: // Last 7 calendar days, including today
                    dateFrom = DateTime.Today.AddDays(-6);
                    dateTo = DateTime.Today.AddDays(1);
                    break;

                case 3: // Last 30 calendar days, including today
                    dateFrom = DateTime.Today.AddDays(-29);
                    dateTo = DateTime.Today.AddDays(1);
                    break;

                case 4: // Custom range
                    if (dtpFrom.Value.Date > dtpTo.Value.Date)
                    {
                        lblActivityEmpty.Text =
                            "The From date must be on or before the To date.";
                        lblActivityEmpty.Visible = true;
                        lblActivityCount.Text = "0 activities";
                        return;
                    }

                    dateFrom = dtpFrom.Value.Date;
                    dateTo = dtpTo.Value.Date.AddDays(1);
                    break;
            }

            string movementType = null;

            switch (cboActivityType.SelectedIndex)
            {
                case 1:
                    movementType = "RECEIPT";
                    break;
                case 2:
                    movementType = "ISSUANCE";
                    break;
                case 3:
                    movementType = "ADJUSTMENT";
                    break;
            }

            string search = txtSearchActivity.Text.Trim();

            var filtered = activities.Where(activity =>
                (movementType == null ||
                    activity.Movement_type == movementType) &&
                (!dateFrom.HasValue ||
                    (activity.Movement_date.HasValue &&
                     activity.Movement_date.Value >= dateFrom.Value)) &&
                (!dateTo.HasValue ||
                    (activity.Movement_date.HasValue &&
                     activity.Movement_date.Value < dateTo.Value)) &&
                (search.Length == 0 ||
                    ContainsText(activity.Item_name, search) ||
                    ContainsText(activity.Item_code, search) ||
                    ContainsText(activity.Performed_by_name, search) ||
                    ContainsText(GetReference(activity), search)))
                .OrderByDescending(activity => activity.Movement_date)
                .ThenByDescending(activity => activity.Movement_id)
                .ToList();

            foreach (var activity in filtered)
            {
                string unit;
                if (!activity.Item_id.HasValue ||
                    !itemUnits.TryGetValue(activity.Item_id.Value, out unit))
                {
                    unit = "—";
                }

                int index = dgvActivity.Rows.Add();
                var row = dgvActivity.Rows[index];

                row.Cells["colActivityDate"].Value = activity.Movement_date;
                row.Cells["colActivityType"].Value =
                    GetActivityName(activity.Movement_type);
                row.Cells["colActivityItem"].Value = activity.Item_name;
                row.Cells["colActivityQuantity"].Value =
                    activity.Quantity_change;
                row.Cells["colActivityUnit"].Value = unit;
                row.Cells["colActivityReference"].Value =
                    GetReference(activity);
                row.Cells["colActivityUser"].Value =
                    activity.Performed_by_name;

                // This procedure does not return remarks.
                row.Cells["colActivityRemarks"].Value = "—";

                Color color = activity.Movement_type == "RECEIPT"
                    ? Color.FromArgb(36, 118, 70)
                    : activity.Movement_type == "ISSUANCE"
                        ? Color.FromArgb(40, 94, 163)
                        : Color.FromArgb(145, 94, 0);

                row.Cells["colActivityType"].Style.ForeColor = color;
                row.Cells["colActivityType"].Style.SelectionForeColor = color;
                row.Cells["colActivityQuantity"].Style.ForeColor = color;
                row.Cells["colActivityQuantity"].Style.SelectionForeColor = color;
            }

            colActivityDate.DefaultCellStyle.Format = "dd MMM yyyy HH:mm";
            colActivityQuantity.DefaultCellStyle.Format = "+#,##0;-#,##0;0";

            lblActivityCount.Text = filtered.Count + " activities";
            lblActivityEmpty.Visible = filtered.Count == 0;
            lblActivityEmpty.Text = activities.Count == 0
                ? "No inventory activity to display."
                : "No activity matches these filters.";
        }


        //________________________
        // HELPERS
        //________________________

        private static bool ContainsText(string value, string search)
        {
            return !string.IsNullOrEmpty(value) &&
                value.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string GetActivityName(string movementType)
        {
            switch (movementType)
            {
                case "RECEIPT": return "Received";
                case "ISSUANCE": return "Released";
                case "ADJUSTMENT": return "Adjusted";
                default: return movementType ?? "Unknown";
            }
        }


        private static string GetReference(
            Usp_inventory_movement_getResult activity)
        {
            if (activity.Delivery_detail_id.HasValue)
                return "Receipt line #" + activity.Delivery_detail_id.Value;

            if (activity.Issuance_detail_id.HasValue)
                return "Issuance line #" + activity.Issuance_detail_id.Value;

            return "Movement #" + activity.Movement_id;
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

        //________________________
        // FILTERS
        //________________________



        //________________________
        // BUTTONS
        //________________________

        private void btnClearFilters_Click(object sender, EventArgs e)
        {
            bool wasReady = ready;
            ready = false;

            txtSearchActivity.Clear();
            cboActivityType.SelectedIndex = 0;
            cboDateRange.SelectedIndex = 0;
            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Today;

            ready = wasReady;
            ApplyFilters();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
