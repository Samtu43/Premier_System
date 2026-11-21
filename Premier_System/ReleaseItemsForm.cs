using System;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class ReleaseItemsForm : Form
    {
        // Database loading, issuance and printing are not implemented here yet.
        public int? SelectedRequisitionId { get; private set; }

        public ReleaseItemsForm()
        {
            InitializeComponent();
            btnPrintIssuanceSlip.Visible = false;
            pnlReleaseDetails.Visible = false;
            pnlRequestList.Visible = true;
            pnlRequestList.BringToFront();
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
            lblRequestStatus.Text = "Status: " + request.Status_name;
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
        }

        //__________________________________________________
        // BUTTONS AND NAVIGATION
        //__________________________________________________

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

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
