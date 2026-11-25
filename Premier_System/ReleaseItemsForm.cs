using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Xml.Linq;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class ReleaseItemsForm : Form
    {
        // Selected request details retain the existing database and issuance workflow.
        public int? SelectedRequisitionId { get; private set; }
        private DataTable releaseLines;
        private bool releaseSaved;
        private int? savedIssuanceId;
        private List<Usp_requisitions_getResult> requestRows = new List<Usp_requisitions_getResult>();


        public ReleaseItemsForm()
        {
            InitializeComponent();
            PremierTheme.EnableRowHover(dgvRequests);
            PremierTheme.Apply(this);
            btnPrintIssuanceSlip.Visible = false;
            pnlReleaseDetails.Visible = false;
            pnlRequestList.Visible = true;
            pnlRequestList.BringToFront();
            dgvRequests.AutoGenerateColumns = false;
            colRequestNumber.DataPropertyName = "Requisition_no";
            colRequestor.DataPropertyName = "Requestor_name";
            colDepartment.DataPropertyName = "Department_name";
            colRequestStatus.DataPropertyName = "Status_name";
            cboRequestStatus.SelectedIndex = 0;
            txtSearchRequests.TextChanged += (sender, e) => FilterRequests();
            cboRequestStatus.SelectedIndexChanged += (sender, e) => FilterRequests();
            Load += (sender, e) =>
            {
                if (LicenseManager.UsageMode != LicenseUsageMode.Designtime && !SelectedRequisitionId.HasValue) LoadRequestList();
            };

        }


        //__________________________________________________
        // LOADS
        //__________________________________________________

        private void LoadReleaseDetails()
        {
            btnConfirmRelease.Enabled = false;

            try
            {
                using (var db = new premier_dbDataContext(
                    Properties.Settings.Default.PremierDBConnectionString))
                {
                    var request = db.Usp_requisitions_get(
                        SelectedRequisitionId, null, null, null)
                        .SingleOrDefault();

                    if (request == null)
                    {
                        lblReleaseStatus.Text = "Request not found.";
                        return;
                    }

                    bool ready =
                        request.Status_name == "Reserved" ||
                        request.Status_name == "Partially Fulfilled";

                    lblSelectedRequest.Text =
                        request.Requisition_no + " · " + request.Requestor_name;

                    lblDepartment.Text = "Department: " + request.Department_name;
                    lblRequestStatus.Text = request.Status_name;
                    Color statusFill, statusInk;
                    PremierTheme.StatusColors(request.Status_name, out statusFill, out statusInk);
                    lblRequestStatus.BackColor = statusFill;
                    lblRequestStatus.ForeColor = statusInk;
                    lblRequestStatus.TextAlign = ContentAlignment.MiddleCenter;
                    PremierTheme.Round(lblRequestStatus, 6);
                    lblPurpose.Text = "Purpose: " + request.Purpose;
                    lblDetailsTitle.Text = ready ? "Release items" : "Request details";

                    var approval = db.Usp_requisition_approvals_get(
                            SelectedRequisitionId, null)
                        .Where(a => a.Decision == "Approved")
                        .OrderByDescending(a => a.Approval_date)
                        .ThenByDescending(a => a.Approval_id)
                        .FirstOrDefault();

                    lblApprovedBy.Text =
                        "Approved by: " + (approval?.Approver_name ?? "Not recorded");

                    var items = db.Usp_requisition_details_get(
                        SelectedRequisitionId, null).ToList();

                    releaseLines = new DataTable();
                    releaseLines.Columns.Add("DetailId", typeof(int));
                    releaseLines.Columns.Add("Item", typeof(string));
                    releaseLines.Columns.Add("Unit", typeof(string));
                    releaseLines.Columns.Add("Approved", typeof(int));
                    releaseLines.Columns.Add("Reserved", typeof(int));
                    releaseLines.Columns.Add("Shortage", typeof(int));
                    releaseLines.Columns.Add("ReleaseNow", typeof(int));

                    foreach (var item in items)
                    {
                        if (!item.Requisition_detail_id.HasValue)
                            continue;

                        int approved = item.Approved_qty ?? 0;
                        int reserved = item.Reserved_qty ?? 0;
                        int issued = item.Issued_qty ?? 0;

                        releaseLines.Rows.Add(
                            item.Requisition_detail_id.Value,
                            item.Item_name,
                            item.Unit_of_measure,
                            approved,
                            reserved,
                            Math.Max(0, approved - issued - reserved),
                            ready ? reserved : 0);
                    }

                    dgvReleaseItems.AutoGenerateColumns = false;

                    colReleaseItem.DataPropertyName = "Item";
                    colReleaseUnit.DataPropertyName = "Unit";
                    colReleaseApproved.DataPropertyName = "Approved";
                    colReleaseReserved.DataPropertyName = "Reserved";
                    colReleaseShortage.DataPropertyName = "Shortage";
                    colReleaseIssueNow.DataPropertyName = "ReleaseNow";

                    dgvReleaseItems.DataSource = releaseLines;

                    dgvReleaseItems.ReadOnly = true;

                    foreach (DataGridViewColumn column in dgvReleaseItems.Columns)
                        column.ReadOnly = true;

                    var user = UserSession.Current;

                    bool canIssue = ready && user != null &&
                        (user.Role == "Warehouse" || user.Role == "Admin");

                    colReleaseIssueNow.ReadOnly = true;
                    colReleaseIssueNow.Visible = ready;
                    colReleaseApproved.Visible = !ready;
                    colReleaseShortage.Visible = !ready;

                    lblRemarks.Visible = ready;
                    txtReleaseRemarks.Visible = ready;
                    lblIssuedBy.Visible = ready;
                    btnConfirmRelease.Visible = ready;

                    lblIssuedBy.Text =
                        "Issued by: " + (user?.FullName ?? "Not logged in");

                    lblReleaseItemsEmpty.Visible = releaseLines.Rows.Count == 0;

                    bool hasReservation = releaseLines.AsEnumerable()
                        .Any(row => row.Field<int>("Reserved") > 0);

                    btnConfirmRelease.Enabled = canIssue && hasReservation;
                    QuantitySelectionChanged(this, EventArgs.Empty);

                    lblReleaseStatus.Text = !ready
                        ? request.Status_name == "For Procurement"
                            ? "Waiting for missing stock from Purchasing."
                            : "Awaiting stock reservation."
                        : !canIssue
                            ? "Only a logged-in Warehouse or Admin user can release items."
                            : "Enter quantities to release. Use 0 to skip an item.";
                }
            }
            catch (SqlException ex)
            {
                lblReleaseStatus.Text = "Unable to load request details.";

                MessageBox.Show(
                    ex.Message,
                    "Load Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }


        //__________________________________________________
        // BUTTONS
        //__________________________________________________

        private void btnConfirmRelease_Click(object sender, EventArgs e)
        {
            if (QuantityEditorHasPendingChanges())
            {
                MessageBox.Show(this, "Click Set Quantity or Set Quantities to apply the entered values before continuing.");
                return;
            }

            if (releaseSaved || !SelectedRequisitionId.HasValue ||
                releaseLines == null)
                return;

            var user = UserSession.Current;

            if (user == null ||
                (user.Role != "Warehouse" && user.Role != "Admin"))
            {
                MessageBox.Show("Log in as Warehouse or Admin to release items.");
                return;
            }

            if (!dgvReleaseItems.EndEdit())
                return;

            BindingContext[releaseLines].EndCurrentEdit();

            var xml = new XElement("lines");

            foreach (DataRow row in releaseLines.Rows)
            {
                int quantity;

                if (!int.TryParse(
                        Convert.ToString(row["ReleaseNow"]), out quantity) ||
                    quantity < 0 ||
                    quantity > row.Field<int>("Reserved"))
                {
                    MessageBox.Show(
                        "Release quantities must be whole numbers from 0 " +
                        "up to the reserved quantity.");
                    return;
                }

                if (quantity == 0)
                    continue;

                xml.Add(new XElement("line",
                    new XElement(
                        "requisition_detail_id", row.Field<int>("DetailId")),
                    new XElement("quantity_issued", quantity)));
            }

            if (!xml.HasElements)
            {
                MessageBox.Show("Enter a positive quantity for at least one item.");
                return;
            }

            if (MessageBox.Show(
                    "Confirm that these items are being released?",
                    "Confirm Release",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            btnConfirmRelease.Enabled = false;

            try
            {
                using (var db = new premier_dbDataContext(
                    Properties.Settings.Default.PremierDBConnectionString))
                {
                    // This is the operation that changes stock.
                    var result = db.Usp_inventory_issue_linq(
                        SelectedRequisitionId,
                        user.UserId,
                        xml.ToString(),
                        txtReleaseRemarks.Text.Trim()
                    ).Single();

                    savedIssuanceId = result.Issuance_id;
                    releaseSaved = true;
                    pnlQuantityEditor.Visible = false;

                    lblReleaseResult.Text =
                        "Release saved · " + result.Issuance_number;
                }

                dgvReleaseItems.ReadOnly = true;
                txtReleaseRemarks.ReadOnly = true;
                btnConfirmRelease.Visible = false;
                btnBackToRequests.Visible = false;
                btnCancel.Text = "Close";

                btnPrintIssuanceSlip.Visible = savedIssuanceId.HasValue;
                btnPrintIssuanceSlip.Enabled = savedIssuanceId.HasValue;

                MessageBox.Show("Items released successfully.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Release Failed — Check Records Before Retrying",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                // Reload current reservations before another attempt.
                LoadReleaseDetails();
            }
        }

        //__________________________________________________
        // FRONTEND REQUEST DISPLAY
        //__________________________________________________

        public void ShowRequestSummary(Usp_requisitions_getResult request, bool returnToList)
        {
            if (request == null) return;
            SelectedRequisitionId = request.Requisition_id;
            bool ready = request.Status_name == "Reserved" || request.Status_name == "Partially Fulfilled";
            lblDetailsTitle.Text = ready ? "Release items" : "Request details";
            Text = ready ? "Release Items" : "Request Details";
            lblSelectedRequest.Text = request.Requisition_no + " · " + request.Requestor_name;
            lblDepartment.Text = "Department: " + request.Department_name;
            lblRequestStatus.Text = request.Status_name;
                    Color statusFill, statusInk;
                    PremierTheme.StatusColors(request.Status_name, out statusFill, out statusInk);
                    lblRequestStatus.BackColor = statusFill;
                    lblRequestStatus.ForeColor = statusInk;
                    lblRequestStatus.TextAlign = ContentAlignment.MiddleCenter;
                    PremierTheme.Round(lblRequestStatus, 6);
            lblPurpose.Text = "Purpose: " + request.Purpose;
            lblApprovedBy.Text = "Approved by: Not loaded";
            lblReleaseStatus.Text = ready ? "Reserved items can be released after their details are loaded."
                : request.Status_name == "For Procurement" ? "Waiting for missing stock from Purchasing."
                : "Approved request awaiting stock reservation.";
            lblReleaseItemsEmpty.Text = ready ? "Reserved item quantities have not been loaded."
                : "Item quantities and shortage details have not been loaded.";
            colReleaseIssueNow.Visible = ready;
            colReleaseApproved.Visible = !ready;
            colReleaseShortage.Visible = !ready;
            lblRemarks.Visible = ready;
            txtReleaseRemarks.Visible = ready;
            lblIssuedBy.Visible = ready;
            btnConfirmRelease.Visible = ready;
            btnConfirmRelease.Enabled = false;
            btnPrintIssuanceSlip.Visible = false;
            btnBackToRequests.Visible = returnToList;
            btnCancel.Text = "Close";
            pnlRequestList.Visible = false;
            pnlReleaseDetails.Visible = true;
            pnlReleaseDetails.BringToFront();
            LoadReleaseDetails();
        }

        //__________________________________________________
        // BUTTONS AND NAVIGATION
        //__________________________________________________

        private void LoadRequestList()
        {
            try
            {
                using (var db = new premier_dbDataContext(Properties.Settings.Default.PremierDBConnectionString))
                {
                    db.CommandTimeout = 15;
                    requestRows = db.Usp_requisitions_get(null, null, null, null)
                        .Where(r => r.Status_name == "Approved" || r.Status_name == "Reserved" ||
                            r.Status_name == "Partially Fulfilled" || r.Status_name == "For Procurement").ToList();
                }
                FilterRequests();
            }
            catch (SqlException ex)
            {
                dgvRequests.DataSource = null;
                lblRequestsEmpty.Visible = true;
                lblRequestsEmpty.Text = "Unable to load requests. Close and reopen to retry.";
                MessageBox.Show(this, ex.Message, "Inventory Requests", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void FilterRequests()
        {
            string search = txtSearchRequests.Text.Trim();
            string status = cboRequestStatus.SelectedIndex > 0 ? Convert.ToString(cboRequestStatus.SelectedItem) : null;
            dgvRequests.DataSource = requestRows.Where(r =>
                (status == null || r.Status_name == status) &&
                (search.Length == 0 || (r.Requisition_no ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (r.Requestor_name ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (r.Department_name ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
            lblRequestsEmpty.Text = "No active requests match your filters.";
            lblRequestsEmpty.Visible = dgvRequests.Rows.Count == 0;
        }

        private void PrintIssuanceSlip_Click(object sender, EventArgs e)
        {
            if (!releaseSaved || !savedIssuanceId.HasValue) return;
            try
            {
                var savedRecord = new InventoryRecordsRepository()
                    .Details(InventoryRecordType.ReleasedItems, savedIssuanceId.Value);
                BusinessDocumentPrinting.PreviewInventory(this, savedRecord);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "The release is already saved. Unable to preview its slip: " + ex.Message,
                    "Print Issuance Slip", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvRequests_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvRequests.Rows[e.RowIndex].IsNewRow) return;
            var request = dgvRequests.Rows[e.RowIndex].DataBoundItem as Usp_requisitions_getResult;
            if (request != null) ShowRequestSummary(request, true);
        }

        private void btnBackToRequests_Click(object sender, EventArgs e)
        {
            SelectedRequisitionId = null;
            Text = "Inventory Requests";
            pnlReleaseDetails.Visible = false;
            pnlRequestList.Visible = true;
            pnlRequestList.BringToFront();
        }

        //__________________________________________________
        // TABLE VALIDATION
        //__________________________________________________

        private void dgvReleaseItems_DataError(
            object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            e.Cancel = true;
            MessageBox.Show("Enter a whole number in Release Now.");
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void QuantitySelectionChanged(object sender, EventArgs e)
        {
            if (numItemQuantity == null) return;
            var row = dgvReleaseItems.CurrentRow;
            bool usable = row != null && !row.IsNewRow;
            btnSetQuantity.Enabled = usable;
            numItemQuantity.Enabled = usable;
            if (!usable) { lblQuantityItem.Text = "Select an item to set its quantity."; return; }
            lblQuantityItem.Text = "Selected item: " + Convert.ToString(row.Cells["colReleaseItem"].Value);
            numItemQuantity.Maximum = int.MaxValue;
            bool canSet = !releaseSaved && btnConfirmRelease.Enabled && colReleaseIssueNow.Visible;
            btnSetQuantity.Enabled = canSet;
            numItemQuantity.Enabled = canSet;
            pnlQuantityEditor.Visible = colReleaseIssueNow.Visible && !releaseSaved;
            numItemQuantity.Maximum = Math.Max(0, Convert.ToDecimal(row.Cells["colReleaseReserved"].Value ?? 0));
            numItemQuantity.Value = Math.Max(0, Math.Min(numItemQuantity.Maximum, Convert.ToDecimal(row.Cells["colReleaseIssueNow"].Value ?? 0)));
        }

        private void SetItemQuantity_Click(object sender, EventArgs e)
        {
            var row = dgvReleaseItems.CurrentRow;
            if (row == null || row.IsNewRow || !btnSetQuantity.Enabled) return;
            if (!ValidateChildren()) return;
            row.Cells["colReleaseIssueNow"].Value = (int)numItemQuantity.Value;
            dgvReleaseItems.EndEdit();
            if (dgvReleaseItems.DataSource != null) BindingContext[dgvReleaseItems.DataSource].EndCurrentEdit();
        }

        private bool QuantityEditorHasPendingChanges()
        {
            var row = dgvReleaseItems.CurrentRow;
            if (row == null || row.IsNewRow || !btnSetQuantity.Enabled) return false;
            return numItemQuantity.Value != Convert.ToDecimal(row.Cells["colReleaseIssueNow"].Value ?? 0);
        }
    }
}
