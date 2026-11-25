using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class ReceivingForm : Form
    {
        private bool syncingDeliveryEditor;
        private readonly DeliveryRepository repository = new DeliveryRepository();
        public ReceivingForm() { InitializeComponent();
            PremierTheme.Apply(this); if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime) LoadOrders(); }
        private void LoadOrders()
        {
            try { cmbOrder.DataSource=repository.Orders(); cmbOrder.DisplayMember="po_number"; cmbOrder.ValueMember="purchase_order_id"; cmbOrder.SelectedIndexChanged+=OrderChanged; LoadLines(); }
            catch(Exception ex){ MessageBox.Show(this,"Could not load purchase orders.\n\n"+ex.Message,"Receiving",MessageBoxButtons.OK,MessageBoxIcon.Error); }
        }
        private void OrderChanged(object s,EventArgs e){LoadLines();}
        private void LoadLines(){if(cmbOrder.SelectedValue==null||!(cmbOrder.SelectedValue is int))return;try{var t=repository.ReceivingLines((int)cmbOrder.SelectedValue);t.Columns.Add("quantity_received",typeof(int));t.Columns.Add("quantity_damaged",typeof(int));t.Columns.Add("condition_status",typeof(string));t.Columns.Add("remarks",typeof(string));foreach(DataRow r in t.Rows){r["quantity_received"]=0;r["quantity_damaged"]=0;r["condition_status"]="Not Received";r["remarks"]="";}gridLines.DataSource=t;SetLineColumnLabels();}catch(Exception ex){MessageBox.Show(this,ex.Message,"Receiving",MessageBoxButtons.OK,MessageBoxIcon.Error);}}
        private void SetLineColumnLabels()
        {
            string[,] labels = {
                { "item_name", "ITEM" }, { "item_code", "CODE" },
                { "quantity_ordered", "ORDERED" }, { "remaining_to_receive", "REMAINING" }, { "quantity_received", "RECEIVED NOW" },
                { "quantity_damaged", "DAMAGED" }, { "condition_status", "CONDITION" },
                { "remarks", "REMARKS" }
            };
            foreach (DataGridViewColumn column in gridLines.Columns)
            {
                column.Visible = false;
                column.ReadOnly = true;
            }
            int position = 0;
            for (int i = 0; i < labels.GetLength(0); i++)
            {
                string name = labels[i, 0];
                if (!gridLines.Columns.Contains(name)) continue;
                var column = gridLines.Columns[name];
                column.Visible = true;
                column.HeaderText = labels[i, 1];
                column.DisplayIndex = position++;
                column.MinimumWidth = name == "item_name" ? 170 : name == "remarks" ? 140 : 95;
                column.FillWeight = name == "item_name" ? 180 : name == "remarks" ? 160 : 100;
                column.ReadOnly = name != "quantity_received" && name != "quantity_damaged" &&
                    name != "condition_status" && name != "remarks";
                column.ReadOnly = true;
            }
            gridLines.ReadOnly = true;
            QuantitySelectionChanged(this, EventArgs.Empty);

        }
        private void btnSave_Click(object sender,EventArgs e){
            if (!ValidateChildren()) return;
            if (!UpdateDeliveryRow())
            { MessageBox.Show(this, "Select an item and enter non-negative whole numbers. Damaged quantity cannot exceed received quantity."); return; }
try{gridLines.EndEdit();var source=gridLines.DataSource as DataTable;if(source==null||source.Rows.Count==0)throw new InvalidOperationException("Select a purchase order with lines.");var data=new DataTable();data.Columns.Add("po_detail_id",typeof(int));data.Columns.Add("quantity_received",typeof(int));data.Columns.Add("quantity_damaged",typeof(int));data.Columns.Add("condition_status",typeof(string));data.Columns.Add("remarks",typeof(string));foreach(DataRow r in source.Rows){int received=Convert.ToInt32(r["quantity_received"]),damaged=Convert.ToInt32(r["quantity_damaged"]);if(received<0||received>Convert.ToInt32(r["remaining_to_receive"])||damaged<0||damaged>received)throw new InvalidOperationException("Damaged quantity must be between zero and the received quantity for every item.");if(received>0)data.Rows.Add(r["po_detail_id"],received,damaged,r["condition_status"],r["remarks"]);}if(data.Rows.Count==0)throw new InvalidOperationException("Enter a received quantity for at least one line.");var result=repository.Receive(Convert.ToInt32(cmbOrder.SelectedValue),txtDrNumber.Text.Trim(),UserSession.Current.UserId,txtRemarks.Text.Trim(),data);MessageBox.Show(this,"Delivery received. ID: "+result.Rows[0]["delivery_id"]+"; receiving memo: "+result.Rows[0]["rm_number"],"Receiving",MessageBoxButtons.OK,MessageBoxIcon.Information);DialogResult=DialogResult.OK;Close();}catch(Exception ex){MessageBox.Show(this,ex.Message,"Could not receive delivery",MessageBoxButtons.OK,MessageBoxIcon.Error);}}

        private void QuantitySelectionChanged(object sender, EventArgs e)
        {
            if (numItemQuantity == null || syncingDeliveryEditor) return;
            syncingDeliveryEditor = true;
            try
            {
                var row = gridLines.CurrentRow;
                bool usable = row != null && !row.IsNewRow;
                numItemQuantity.Enabled = numDamagedQuantity.Enabled = txtLineRemarks.Enabled = usable;
                if (!usable) { lblQuantityItem.Text = "Select an item to enter its quantities."; return; }
                lblQuantityItem.Text = "Selected item: " + Convert.ToString(row.Cells["item_name"].Value);
                decimal remaining = Convert.ToDecimal(row.Cells["remaining_to_receive"].Value);
                numItemQuantity.Maximum = remaining;
                numItemQuantity.Value = Math.Min(remaining, Convert.ToDecimal(row.Cells["quantity_received"].Value ?? 0));
                numDamagedQuantity.Maximum = numItemQuantity.Value;
                numDamagedQuantity.Value = Math.Min(numDamagedQuantity.Maximum, Convert.ToDecimal(row.Cells["quantity_damaged"].Value ?? 0));
                lblQuantityItem.Text += " | Remaining: " + remaining.ToString("N0");
                lblAcceptedQuantity.Text = "Accepted: " + (numItemQuantity.Value - numDamagedQuantity.Value).ToString("N0");
                numItemQuantity.Enabled = numDamagedQuantity.Enabled = remaining > 0;
                txtLineRemarks.Text = Convert.ToString(row.Cells["remarks"].Value);
            }
            finally { syncingDeliveryEditor = false; }
        }

        private void DeliveryNumericValueChanged(object sender, EventArgs e)
        {
            if (syncingDeliveryEditor) return;
            var input = (NumericUpDown)sender;
            syncingDeliveryEditor = true;
            try { input.Text = input.Value.ToString(CultureInfo.CurrentCulture); }
            finally { syncingDeliveryEditor = false; }
            UpdateDeliveryRow();
        }

        private void DeliveryEditorChanged(object sender, EventArgs e)
        {
            if (!syncingDeliveryEditor) UpdateDeliveryRow();
        }

        private bool UpdateDeliveryRow()
        {
            var row = gridLines.CurrentRow;
            if (syncingDeliveryEditor || row == null || row.IsNewRow) return false;
            decimal receivedInput, damagedInput;
            if (!decimal.TryParse(numItemQuantity.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out receivedInput) ||
                !decimal.TryParse(numDamagedQuantity.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out damagedInput))
            {
                row.ErrorText = "Enter whole-number quantities.";
                return false;
            }
            int remaining = Convert.ToInt32(row.Cells["remaining_to_receive"].Value);
            int received = (int)Math.Max(0, Math.Min(remaining, decimal.Truncate(receivedInput)));
            int damaged = (int)Math.Max(0, Math.Min(received, decimal.Truncate(damagedInput)));
            syncingDeliveryEditor = true;
            try
            {
                numItemQuantity.Value = received;
                numItemQuantity.Text = received.ToString(CultureInfo.CurrentCulture);
                numDamagedQuantity.Maximum = received;
                numDamagedQuantity.Value = damaged;
                numDamagedQuantity.Text = damaged.ToString(CultureInfo.CurrentCulture);
                lblAcceptedQuantity.Text = "Accepted: " + (received - damaged).ToString("N0");
                row.Cells["quantity_received"].Value = received;
                row.Cells["quantity_damaged"].Value = damaged;
                row.Cells["condition_status"].Value = received == 0 ? "Not Received" : damaged == 0 ? "Good" : damaged == received ? "All Damaged" : "With Damage";
                row.Cells["remarks"].Value = txtLineRemarks.Text.Trim();
                row.ErrorText = damaged > received ? "Damaged quantity cannot exceed received quantity." : "";
                row.Cells["quantity_damaged"].ErrorText = row.ErrorText;
                gridLines.EndEdit();
                if (gridLines.DataSource != null) BindingContext[gridLines.DataSource].EndCurrentEdit();
                return damaged <= received;
            }
            finally { syncingDeliveryEditor = false; }
        }
    }
}
