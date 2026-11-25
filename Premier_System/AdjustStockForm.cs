using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class AdjustStockForm : Form
    {
        private int? itemId;
        private bool CanAdjust { get { return UserSession.Current != null && (UserSession.Current.Role == "Warehouse" || UserSession.Current.Role == "Admin"); } }
        public AdjustStockForm()
        {
            InitializeComponent();
            PremierTheme.Apply(this);
            numChange.ValueChanged += (sender, e) => btnSave.Enabled = itemId.HasValue && CanAdjust && numChange.Value != 0;
            btnSave.Click += SaveAdjustment;
            Load += LoadItem;
        }
        public AdjustStockForm(int id) : this() { itemId = id; }
        private void LoadItem(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || !itemId.HasValue) return;
            try
            {
                using (var db = new premier_dbDataContext(Properties.Settings.Default.PremierDBConnectionString))
                {
                    db.CommandTimeout = 15;
                    var item = db.Usp_items_get(itemId, null, false, false).SingleOrDefault();
                    if (item == null || item.Is_active != true) { MessageBox.Show(this, "Select an active item."); Close(); return; }
                    lblItem.Text = item.Item_name + " (" + item.Unit_of_measure + ")";
                    lblStock.Text = "On hand: " + item.Quantity_on_hand + "    Reserved: " + item.Reserved_qty + "    Available: " + item.Available_qty;
                    numChange.Minimum = -Math.Max(0, item.Available_qty ?? 0);
                    numChange.Maximum = int.MaxValue - (long)(item.Quantity_on_hand ?? 0);
                    numChange.Enabled = CanAdjust;
                }
            }
            catch (SqlException ex) { MessageBox.Show(this, ex.Message, "Unable to load stock"); Close(); }
        }
        private void SaveAdjustment(object sender, EventArgs e)
        {
            if (!CanAdjust || !itemId.HasValue || numChange.Value == 0) return;
            if (MessageBox.Show(this, "Apply a stock correction of " + numChange.Value.ToString("+0;-0") + "?", "Confirm stock adjustment", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            btnSave.Enabled = false;
            try
            {
                using (var db = new premier_dbDataContext(Properties.Settings.Default.PremierDBConnectionString))
                { db.CommandTimeout = 15; db.Usp_inventory_adjust(itemId, Decimal.ToInt32(numChange.Value), UserSession.Current.UserId); }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, ex.Message + "\nCheck stock history before retrying.", "Adjustment could not be confirmed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadItem(this, EventArgs.Empty);
                numChange.Value = 0;
            }
        }
    }
}
