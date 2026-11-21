using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class AddItemForm : Form
    {
        public AddItemForm()
        {
            InitializeComponent();
            SetCategoryEditorVisible(false);
            btnSaveItem.Click += btnSaveItem_Click;
        }

        //__________________________________________________
        // BUTTONS
        //__________________________________________________

        //__________________________________________________
        // CATEGORY EDITOR - FRONTEND ONLY
        //__________________________________________________

        private bool saveItemBeforeCategoryEdit;

        private void lnkNewCategory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            saveItemBeforeCategoryEdit = btnSaveItem.Enabled;
            btnSaveItem.Enabled = false;
            SetCategoryEditorVisible(true);
            txtNewCategoryName.Focus();
        }

        private void btnCancelNewCategory_Click(object sender, EventArgs e)
        {
            txtNewCategoryName.Clear();
            SetCategoryEditorVisible(false);
            btnSaveItem.Enabled = saveItemBeforeCategoryEdit;
            cboCategory.Focus();
        }

        private void SetCategoryEditorVisible(bool visible)
        {
            // Bounds in Designer represent the expanded view.
            int offset = visible ? 154 : 0;
            lblReorderPoint.Top = 301 + offset;
            numReorderPoint.Top = 331 + offset;
            lblReorderHint.Top = 369 + offset;
            lblStockNotice.Top = 422 + offset;
            lblRequiredFields.Top = 495 + offset;
            btnCancel.Top = 541 + offset;
            btnSaveItem.Top = 541 + offset;
            pnlNewCategory.Visible = visible;
            lnkNewCategory.Visible = !visible;
            ClientSize = new System.Drawing.Size(540, 610 + offset);
        }

        private void btnSaveItem_Click(object sender, EventArgs e)
        {
            string name = txtItemName.Text.Trim();
            string unit = cboUnitOfMeasure.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Enter an item name.");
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

            // The SQL procedure requires an item code; generate it without a UI field.
            string prefix = new string(name.Where(char.IsLetterOrDigit)
                .Take(3).ToArray()).ToUpperInvariant();
            if (prefix.Length == 0) prefix = "ITM";
            string code = prefix + "-" + Guid.NewGuid().ToString("N").Substring(0, 24).ToUpperInvariant();

            btnSaveItem.Enabled = false;

            try
            {
                using (var db = new premier_dbDataContext(
                    Properties.Settings.Default.PremierDBConnectionString))
                {
                    db.Usp_items_insert(
                        code,
                        name,
                        Convert.ToInt32(cboCategory.SelectedValue),
                        unit,
                        Decimal.ToInt32(numReorderPoint.Value)
                    ).ToList();
                }

                MessageBox.Show(
                    "Item added successfully. Stock starts at zero.",
                    "Item Added",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                string message =
                    ex.Number == 2601 || ex.Number == 2627
                    ? "The generated item code already exists. Please try saving again."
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

            LoadCategories();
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
                        db.Usp_categories_get(null, true).ToList();

                    cboCategory.DisplayMember = "Category_name";
                    cboCategory.ValueMember = "Category_id";
                    cboCategory.DataSource = categories;
                    cboCategory.SelectedIndex = -1;

                    btnSaveItem.Enabled = categories.Count > 0;

                    if (categories.Count == 0)
                    {
                        MessageBox.Show(
                            "Create an active category before adding an item.",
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