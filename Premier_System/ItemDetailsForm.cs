using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class ItemDetailsForm : Form
    {
        private readonly int? selectedItemId;
        private ReplenishmentItem selectedItem;

        public ItemDetailsForm()
        {
            InitializeComponent();
            PremierTheme.Apply(this);
            Load += ItemDetailsForm_Load;
        }

        public ItemDetailsForm(int itemId) : this()
        {
            selectedItemId = itemId;
        }

        private void ItemDetailsForm_Load(object sender, EventArgs e)
        {
            if (DesignMode ||
                LicenseManager.UsageMode == LicenseUsageMode.Designtime ||
                !selectedItemId.HasValue)
            {
                return;
            }

            try
            {
                using (var db = new premier_dbDataContext(
                    Properties.Settings.Default.PremierDBConnectionString))
                {
                    db.CommandTimeout = 10;

                    var item = db.Usp_items_get(
                        selectedItemId.Value, null, false, false)
                        .SingleOrDefault();

                    if (item == null)
                    {
                        lblFrontendNotice.Text =
                            "Item not found. Close this window and refresh Inventory.";
                        return;
                    }

                    lblItemIdValue.Text = item.Item_id.ToString();
                    lblItemName.Text = item.Item_name;
                    lblItemCodeValue.Text = item.Item_code;
                    lblCategoryValue.Text = item.Category_name;
                    lblUnitValue.Text = item.Unit_of_measure;
                    lblOnHandValue.Text = item.Quantity_on_hand?.ToString("N0") ?? "Ã¢â‚¬â€";
                    lblReservedValue.Text = item.Reserved_qty?.ToString("N0") ?? "Ã¢â‚¬â€";
                    lblAvailableValue.Text = item.Available_qty?.ToString("N0") ?? "Ã¢â‚¬â€";
                    lblReorderPointValue.Text = item.Reorder_point?.ToString("N0") ?? "Ã¢â‚¬â€";
                    lblStatusValue.Text = item.Is_active == true ? "Active" : "Inactive";

                    if (item.Available_qty.HasValue && item.Reorder_point.HasValue)
                    {
                        int available = item.Available_qty.Value;

                        lblStockStatusValue.Text =
                            available <= 0 ? "Out of stock" :
                            available <= item.Reorder_point.Value ? "Low stock" :
                            "In stock";

                        Color color =
                            available <= 0 ? PremierTheme.Danger :
                            available <= item.Reorder_point.Value ? PremierTheme.Warning :
                            PremierTheme.Ink;

                        lblStockStatusValue.ForeColor = color;
                        Color fill, ink;
                        PremierTheme.StatusColors(lblStockStatusValue.Text, out fill, out ink);
                        lblStockStatusValue.BackColor = fill;
                        lblStockStatusValue.ForeColor = ink;
                        lblStockStatusValue.TextAlign = ContentAlignment.MiddleCenter;
                        PremierTheme.Round(lblStockStatusValue, 6);
                        lblAvailableValue.ForeColor = color;
                    }

                    // Keep the loaded item data for the replenishment form.
                    selectedItem = new ReplenishmentItem
                    {
                        ItemId = item.Item_id.Value,
                        ItemName = item.Item_name,
                        Available = item.Available_qty ?? 0,
                        Unit = item.Unit_of_measure
                    };

                    lblFrontendNotice.Text =
                        "Item details loaded. Replenishment opens for this item.";
                }
            }
            catch (SqlException)
            {
                lblFrontendNotice.Text =
                    "Unable to load item details. Check SQL Server and reopen this item.";
            }
            catch (InvalidOperationException)
            {
                lblFrontendNotice.Text =
                    "Unable to load item details. Check the database connection settings.";
            }
        }

        private void btnRequestReplenishment_Click(object sender, EventArgs e)
        {
            if (selectedItem == null)
            {
                MessageBox.Show(this, "Item details have not loaded.");
                return;
            }

            using (var form = new ReplenishmentRequestForm(selectedItem))
            {
                form.ShowDialog(this);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
