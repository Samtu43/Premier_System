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
                if(cboStatus.SelectedIndex==0 || Convert.ToString(row["Status"])==status) filtered.ImportRow(row);
            dgvRequests.DataSource=filtered;
            int awaiting=requests.Rows.Cast<DataRow>().Count(row=>Convert.ToString(row["Status"])=="Pending");
            int onOrder=requests.Rows.Cast<DataRow>().Count(row=>new[]{"On order","Partially received"}.Contains(Convert.ToString(row["Status"])));
            int returned=requests.Rows.Cast<DataRow>().Count(row=>Convert.ToString(row["Status"])=="Returned");
            lblCount.Text=filtered.Rows.Count+" shown / "+requests.Rows.Count+" total · "+awaiting+" awaiting review · "+onOrder+" on order · "+returned+" returned";
            lblEmpty.Text=requests.Rows.Count==0 ? "No low-stock replenishment requests recorded for this item." : "No requests match this status.";
            lblEmpty.Visible=filtered.Rows.Count==0;
            lblEmpty.BringToFront();
            bool legacy=requests.Rows.Cast<DataRow>().Any(row=>row.IsNull("Available at Submission") || row.IsNull("Reorder Point at Submission"));
            lblHint.Text=legacy ? "Older requests: stock level at submission unavailable. View a request for its items, Purchasing remarks and progress."
                : "View a request for its stock at submission, Purchasing remarks and progress.";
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
