using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class ReleaseItemsForm : Form
    {
        public ReleaseItemsForm()
        {
            InitializeComponent();
            Load += ReleaseItemsForm_Load;
        }

        //__________________________________________________
        // LOADS - FRONTEND VIEW SELECTION ONLY
        //__________________________________________________

        private void ReleaseItemsForm_Load(object sender, EventArgs e)
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            btnPrintIssuanceSlip.Visible = false;
            bool selectedRequest = Tag is int;
            pnlRequestList.Visible = !selectedRequest;
            pnlReleaseDetails.Visible = selectedRequest;
            if (selectedRequest)
            {
                lblSelectedRequest.Text = "Selected request · ID " + Tag;
                pnlReleaseDetails.BringToFront();
            }
        }

        //__________________________________________________
        // BUTTONS
        //__________________________________________________

        private void btnBackToRequests_Click(object sender, EventArgs e)
        {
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
