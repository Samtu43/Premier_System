using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class AddItemForm : Form
    {
        private string generatedCodeSuffix = Guid.NewGuid().ToString("N").Substring(0, 24).ToUpperInvariant();
        private const int LargeReorderPoint = 1000000;
        private int? editingItemId;
        private Usp_items_getResult editingItem;

        public AddItemForm()
        {
            InitializeComponent();
            PremierTheme.Apply(this);
            AutoScroll = true;
            UpdateReorderHint();
           
        }

        public AddItemForm(int itemId) : this()
        {
            editingItemId = itemId;
            Text = "Edit Item";
            lblTitle.Text = "Edit item";
            lblSubtitle.Text = "Update item details. Stock quantities are managed separately.";
            btnSaveItem.Text = "Save Changes";
            lblStockNotice.Text = "Stock quantities are managed separately. Use Adjust Stock for corrections.";
        }

        //__________________________________________________
        // BUTTONS
        //__________________________________________________
       

        private void btnSaveItem_Click(object sender, EventArgs e)
        {
            if (UserSession.Current == null || (UserSession.Current.Role != "Warehouse" && UserSession.Current.Role != "Admin"))
            { MessageBox.Show(this, "Only Warehouse or Admin users can save items."); return; }

            UpdateGeneratedItemCode();
            string name = txtItemName.Text.Trim();
            string code = txtItemCode.Text.Trim();
            string unit = cboUnitOfMeasure.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Enter an item name.");
                txtItemName.Focus();
                return;
            }

            if (!name.Any(Char.IsLetter))
            {
                MessageBox.Show(this, "Item name must contain at least one letter.",
                    "Invalid item name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtItemName.Focus();
                txtItemName.SelectAll();
                return;
            }

            if (string.IsNullOrWhiteSpace(code) || code.Length > 30)
            {
                MessageBox.Show(this, "An inventory code could not be generated. Reopen this item and try again.");
                txtItemName.Focus();
                return;
            }

            if (cboCategory.SelectedValue == null)
            {
                MessageBox.Show("Select a category.");
                cboCategory.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(unit) || unit.Length > 20)
            {
                MessageBox.Show(
                    "Enter a unit of measure, up to 20 characters.");

                cboUnitOfMeasure.Focus();
                return;
            }

            int reorderPoint;
            if (!int.TryParse(numReorderPoint.Text, out reorderPoint) || reorderPoint < 0)
            {
                MessageBox.Show(this, "Reorder point must be a whole number from 0 to 2,147,483,647.",
                    "Invalid reorder point", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numReorderPoint.Focus();
                return;
            }
            if (reorderPoint >= LargeReorderPoint && MessageBox.Show(this,
                "The reorder point is " + reorderPoint.ToString("N0") + ".\n" +
                "Stock alerts will appear when available stock reaches this quantity or less.\n\n" +
                "Is this quantity correct?", "Check reorder point", MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                numReorderPoint.Focus();
                return;
            }

            btnSaveItem.Enabled = false;

            try
            {
                using (var db = new premier_dbDataContext(
                    Properties.Settings.Default.PremierDBConnectionString))
                {
                    string normalizedName = name.ToUpperInvariant();
                    int excludedId = editingItemId ?? 0;
                    var duplicate = db.Items.FirstOrDefault(item =>
                        item.Item_id != excludedId && item.Item_name.Trim().ToUpper() == normalizedName);
                    if (duplicate != null)
                    {
                        string state = duplicate.Is_active ? "" : " (inactive)";
                        var choice = MessageBox.Show(this,
                            "An item named \"" + duplicate.Item_name + "\" already exists" + state +
                            ".\nItem code: " + duplicate.Item_code +
                            "\n\nDo you want to save this item with the same name?",
                            "Item name already exists", MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                        if (choice != DialogResult.Yes)
                        {
                            txtItemName.Focus();
                            txtItemName.SelectAll();
                            return;
                        }
                    }
                    if (editingItemId.HasValue)
                    {
                        var current = db.Items.SingleOrDefault(item => item.Item_id == editingItemId.Value);
                        if (current == null) { MessageBox.Show(this, "Item no longer exists."); return; }
                        current.Item_name = name;
                        current.Category_id = Convert.ToInt32(cboCategory.SelectedValue);
                        current.Unit_of_measure = unit;
                        current.Reorder_point = reorderPoint;
                        db.SubmitChanges();
                    }
                    else
                    {
                    db.Usp_items_insert(
                        code,
                        name,
                        Convert.ToInt32(cboCategory.SelectedValue),
                        unit,
                        reorderPoint
                    ).ToList();
                    }

                }

                MessageBox.Show(
                    editingItemId.HasValue ? "Item changes saved." : "Item added successfully. Stock starts at zero.",
                    editingItemId.HasValue ? "Item Updated" : "Item Added",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                bool duplicateCode = ex.Number == 2601 || ex.Number == 2627;
                if (duplicateCode && !editingItemId.HasValue)
                {
                    generatedCodeSuffix = Guid.NewGuid().ToString("N").Substring(0, 24).ToUpperInvariant();
                    UpdateGeneratedItemCode();
                }
                string message = duplicateCode && !editingItemId.HasValue
                    ? "A new inventory code was generated after a code conflict. Click Save Item again."
                    : "Unable to save the item.\n\n" + ex.Message;

                MessageBox.Show(
                    message,
                    "Save Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            finally
            {
                if (!IsDisposed)
                    btnSaveItem.Enabled = true;
            }
        }

        //__________________________________________________
        // LOADS
        //__________________________________________________

        private void AddItemForm_Load(object sender, EventArgs e)
        {
            if (DesignMode ||
                LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            cboUnitOfMeasure.Items.Clear();

            cboUnitOfMeasure.Items.AddRange(new object[]
            {
                "pc", "roll", "box", "meter", "set", "unit"
            });

            UpdateGeneratedItemCode();

            if (editingItemId.HasValue)
            {
                try
                {
                    using (var db = new premier_dbDataContext(Properties.Settings.Default.PremierDBConnectionString))
                        editingItem = db.Usp_items_get(editingItemId, null, false, false).SingleOrDefault();
                    if (editingItem == null) { MessageBox.Show(this, "Item not found."); Close(); return; }
                }
                catch (SqlException ex) { MessageBox.Show(this, ex.Message, "Unable to load item"); Close(); return; }
            }
            LoadCategories();
            if (editingItem != null)
            {
                txtItemName.Text = editingItem.Item_name;
                txtItemCode.Text = editingItem.Item_code;
                cboCategory.SelectedValue = editingItem.Category_id;
                if (!cboUnitOfMeasure.Items.Contains(editingItem.Unit_of_measure)) cboUnitOfMeasure.Items.Add(editingItem.Unit_of_measure);
                cboUnitOfMeasure.SelectedItem = editingItem.Unit_of_measure;
                numReorderPoint.Value = Math.Max(numReorderPoint.Minimum, Math.Min(numReorderPoint.Maximum, editingItem.Reorder_point ?? 0));
            }
        }

        private void txtItemName_TextChanged(object sender, EventArgs e)
        {
            UpdateGeneratedItemCode();
        }

        private void UpdateGeneratedItemCode()
        {
            // Existing codes identify saved records and remain unchanged on rename.
            if (editingItemId.HasValue) return;
            string name = txtItemName.Text.Trim();
            if (String.IsNullOrWhiteSpace(name) || !name.Any(Char.IsLetter))
            {
                txtItemCode.Clear();
                return;
            }
            string prefix = new string(name.ToUpperInvariant()
                .Where(character => character >= 'A' && character <= 'Z')
                .Take(3).ToArray());
            prefix = prefix.Length == 0 ? "ITM" : prefix.PadRight(3, 'X');
            txtItemCode.Text = prefix + "-" + generatedCodeSuffix;
        }

        private void numReorderPoint_Changed(object sender, EventArgs e)
        {
            UpdateReorderHint();
        }

        private void UpdateReorderHint()
        {
            int quantity;
            bool valid = int.TryParse(numReorderPoint.Text, out quantity) && quantity >= 0;
            lblReorderHint.Text = !valid ? "Enter a whole number of 0 or more."
                : quantity >= LargeReorderPoint ? "Unusually high reorder point. Please check the quantity."
                : "Alert when available stock reaches " + quantity.ToString("N0") + " or fewer.";
            lblReorderHint.ForeColor = !valid || quantity >= LargeReorderPoint
                ? PremierTheme.Warning : PremierTheme.Muted;
        }

        private void LoadCategories()
        {
            btnSaveItem.Enabled = false;

            try
            {
                using (var db = new premier_dbDataContext(
                    Properties.Settings.Default.PremierDBConnectionString))
                {
                    var categories =
                        db.Usp_categories_get(null, false).Where(c => c.Is_active == true || (editingItem != null && c.Category_id == editingItem.Category_id)).ToList();

                    cboCategory.DisplayMember = "Category_name";
                    cboCategory.ValueMember = "Category_id";
                    cboCategory.DataSource = categories;
                    cboCategory.SelectedIndex = -1;

                    btnSaveItem.Enabled = categories.Count > 0;

                    if (categories.Count == 0)
                    {
                        MessageBox.Show(
                            "Create an active category in Manage Categories before adding an item.",
                            "No Categories",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Unable to load categories.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}
