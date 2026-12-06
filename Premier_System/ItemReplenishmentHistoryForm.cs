using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class ItemReplenishmentHistoryForm : Form
    {
        private readonly InventoryRecordsRepository repository = new InventoryRecordsRepository();
        private int? itemId;
        private DataTable requests;
        private bool ready;
        public ItemReplenishmentHistoryForm()
        {
            InitializeComponent();
            PremierTheme.Apply(this);
            PremierTheme.EnableRowHover(dgvRequests);
            GridActionIcon.EnableViewAction(dgvRequests,"colView",false);
            cboStatus.SelectedIndex=0;
            cboStatus.SelectedIndexChanged += (sender,e) => ApplyFilter();
            btnRefresh.Click += (sender,e) => ReloadRequests();
            btnClose.Click += (sender,e) => Close();
            dgvRequests.CellContentClick += (sender,e) =>
            { if(e.RowIndex>=0 && e.ColumnIndex==colView.Index) OpenRequest(e.RowIndex); };
            dgvRequests.CellDoubleClick += (sender,e) =>
            { if(e.RowIndex>=0 && e.ColumnIndex!=colView.Index) OpenRequest(e.RowIndex); };
            Load += (sender,e) =>
            {
                if(LicenseManager.UsageMode==LicenseUsageMode.Designtime) return;
                var area=Screen.FromControl(this).WorkingArea;
                Size=new Size(Math.Min(Width,area.Width-32),Math.Min(Height,area.Height-32));
                ready=true;
                ReloadRequests();
            };
        }
        internal ItemReplenishmentHistoryForm(int id,string name) : this()
        {
            itemId=id;
            lblTitle.Text="Replenishment requests — " + name;
            Text="Replenishment requests — " + name;
        }
        private void ReloadRequests()
        {
            if(!ready || !itemId.HasValue) return;
            try
            {
                requests=repository.ItemReplenishmentRequests(itemId);
                ApplyFilter();
            }
            catch(Exception ex)
            {
                requests=null;
                dgvRequests.DataSource=null;
                lblEmpty.Text="Requests could not be loaded. Click Refresh to retry.";
                lblEmpty.Visible=true;
                lblCount.Text="Requests unavailable";
                MessageBox.Show(this,ex.Message,"Replenishment history",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
        }
        private void ApplyFilter()
        {
            if(requests==null) return;
            string status=Convert.ToString(cboStatus.SelectedItem);
            var filtered=requests.Clone();
            foreach(DataRow row in requests.Rows)
                if(cboStatus.SelectedIndex==1 || (cboStatus.SelectedIndex==0
                    ? Convert.ToString(row["Status"])!="Received" && Convert.ToString(row["Status"])!="Cancelled"
                    : Convert.ToString(row["Status"])==status)) filtered.ImportRow(row);
            dgvRequests.DataSource=filtered;
            foreach(DataGridViewRow row in dgvRequests.Rows) row.Cells["colView"].ToolTipText="View replenishment request";
            lblCount.Text=filtered.Rows.Count+" of "+requests.Rows.Count+" requests";
            lblEmpty.Text=requests.Rows.Count==0 ? "No low-stock replenishment requests recorded for this item." : "No requests match this status.";
            lblEmpty.Visible=filtered.Rows.Count==0;
            lblEmpty.BringToFront();

        }
        private void OpenRequest(int rowIndex)
        {
            var row=dgvRequests.Rows[rowIndex].DataBoundItem as DataRowView;
            if(row==null) return;
            try
            {
                var details=repository.Details(InventoryRecordType.ReplenishmentRequests,Convert.ToInt32(row["_id"]));
                using(var form=new InventoryRecordDetailsForm(details))
                    if(form.ShowDialog(this)==DialogResult.OK) ReloadRequests();
            }
            catch(Exception ex) { MessageBox.Show(this,ex.Message,"Unable to open request",MessageBoxButtons.OK,MessageBoxIcon.Warning); }
        }
    }
}
