using System;
using System.Data;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class ExistingReplenishmentRequestsForm : Form
    {
        public ExistingReplenishmentRequestsForm()
        {
            InitializeComponent();
            PremierTheme.Apply(this);
            PremierTheme.StyleGrid(dgvRequests);
            var view = GridActionIcon.CreateViewColumn();
            view.HeaderText = "VIEW";
            view.Width = 60;
            dgvRequests.Columns.Add(view);
            GridActionIcon.EnableViewAction(dgvRequests, "ViewAction", false);
            dgvRequests.CellContentClick += (sender,e) =>
            { if(e.ColumnIndex>=0 && dgvRequests.Columns[e.ColumnIndex].Name=="ViewAction") OpenRequest(e.RowIndex); };
            dgvRequests.CellDoubleClick += (sender,e) => OpenRequest(e.RowIndex);
            dgvRequests.KeyDown += (sender,e) =>
            { if(e.KeyCode==Keys.Enter && dgvRequests.CurrentRow!=null) { e.Handled=e.SuppressKeyPress=true; OpenRequest(dgvRequests.CurrentRow.Index); } };
            btnClose.Click += (sender,e) => Close();
        }
        internal ExistingReplenishmentRequestsForm(DataTable requests) : this()
        {
            dgvRequests.DataSource = requests;
            foreach(DataGridViewColumn column in dgvRequests.Columns)
            {
                if(column.Name=="ViewAction") continue;
                column.Visible=!column.Name.StartsWith("_");
                column.HeaderText=column.HeaderText.ToUpperInvariant();
                column.MinimumWidth=column.Name=="Item" ? 160 : 90;
                column.AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill;
                column.FillWeight=column.Name=="Item" ? 180 : 100;
            }
        }
        private void OpenRequest(int rowIndex)
        {
            if(rowIndex<0 || rowIndex>=dgvRequests.Rows.Count) return;
            var row=dgvRequests.Rows[rowIndex].DataBoundItem as DataRowView;
            if(row==null) return;
            try
            {
                var details=new InventoryRecordsRepository().Details(InventoryRecordType.ReplenishmentRequests,Convert.ToInt32(row["_id"]));
                using(var form=new InventoryRecordDetailsForm(details))
                    if(form.ShowDialog(this)==DialogResult.OK) Close();
            }
            catch(Exception ex) { MessageBox.Show(this,ex.Message,"Request unavailable",MessageBoxButtons.OK,MessageBoxIcon.Warning); }
        }
    }
}
