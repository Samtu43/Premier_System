using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class ManageCategoriesForm : Form
    {
        private List<Usp_categories_getResult> categories = new List<Usp_categories_getResult>();
        private Usp_categories_getResult SelectedCategory { get { return dgvCategories.CurrentRow?.DataBoundItem as Usp_categories_getResult; } }
        private bool CanManage { get { return UserSession.Current != null && (UserSession.Current.Role == "Warehouse" || UserSession.Current.Role == "Admin"); } }
        public ManageCategoriesForm()
        {
            InitializeComponent();
            PremierTheme.Apply(this);
            AutoScroll = true;
            colCategoryId.DataPropertyName = "Category_id";
            colCategoryName.DataPropertyName = "Category_name";
            colCategoryStatus.DataPropertyName = "Is_active";
            Load += (sender, e) => { if (LicenseManager.UsageMode != LicenseUsageMode.Designtime) LoadCategories(); };
            txtSearchCategories.TextChanged += (sender, e) => FilterCategories();
            cboCategoryStatus.SelectedIndexChanged += (sender, e) => FilterCategories();
            dgvCategories.SelectionChanged += (sender, e) => SelectCategory();
            dgvCategories.CellFormatting += (sender, e) =>
            {
                if (e.ColumnIndex == colCategoryStatus.Index && e.Value is bool)
                { e.Value = (bool)e.Value ? "Active" : "Inactive"; e.FormattingApplied = true; }
            };
            btnAddCategory.Click += (sender, e) => SaveCategory(true);
            btnSaveChanges.Click += (sender, e) => SaveCategory(false);
            btnDeactivateCategory.Click += DeactivateCategory;
            btnClose.Click += (sender, e) => Close();
            lblFrontendNotice.Text = "Select a category to edit it, or enter a name and choose Add Category.";
            SelectCategory();
        }
        private void LoadCategories()
        {
            try
            {
                using (var db = new premier_dbDataContext(Properties.Settings.Default.PremierDBConnectionString))
                { db.CommandTimeout = 15; categories = db.Usp_categories_get(null, false).ToList(); }
                FilterCategories();
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Unable to load categories", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private void FilterCategories()
        {
            string search = txtSearchCategories.Text.Trim();
            dgvCategories.DataSource = categories.Where(c =>
                (cboCategoryStatus.SelectedIndex == 2 || (c.Is_active == true) == (cboCategoryStatus.SelectedIndex == 0)) &&
                (search.Length == 0 || (c.Category_name ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
            lblCategoriesEmpty.Visible = dgvCategories.Rows.Count == 0;
            lblCategoriesEmpty.Text = "No categories match your filters.";
            SelectCategory();
        }
        private void SelectCategory()
        {
            var selected = SelectedCategory;
            txtCategoryName.Text = selected?.Category_name ?? "";
            btnAddCategory.Enabled = CanManage;
            btnSaveChanges.Enabled = CanManage && selected != null;
            btnDeactivateCategory.Enabled = CanManage && selected?.Is_active == true;
            lblCategoryEditorHint.Text = selected == null ? "New categories are active by default." : "Saving changes keeps this category's current active status.";
        }
        private void SaveCategory(bool add)
        {
            if (!CanManage) return;
            string name = txtCategoryName.Text.Trim();
            var selected = SelectedCategory;
            if (name.Length == 0 || name.Length > 100) { MessageBox.Show(this, "Enter a category name of 1 to 100 characters."); return; }
            if (!name.Any(Char.IsLetter))
            {
                MessageBox.Show(this, "Category name must contain at least one letter.",
                    "Invalid category name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCategoryName.Focus();
                txtCategoryName.SelectAll();
                return;
            }
            if (!add && selected == null) return;
            if (categories.Any(c => (add || c.Category_id != selected.Category_id) && string.Equals(c.Category_name?.Trim(), name, StringComparison.OrdinalIgnoreCase)))
            { MessageBox.Show(this, "A category with that name already exists, including inactive categories."); return; }
            try
            {
                using (var db = new premier_dbDataContext(Properties.Settings.Default.PremierDBConnectionString))
                {
                    db.CommandTimeout = 15;
                    if (add) db.Usp_categories_insert(name).ToList();
                    else db.Usp_categories_update(selected.Category_id, name, selected.Is_active);
                }
                LoadCategories();
                lblFrontendNotice.Text = add ? "Category added." : "Category changes saved.";
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Category not saved", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private void DeactivateCategory(object sender, EventArgs e)
        {
            var selected = SelectedCategory;
            if (!CanManage || selected == null || selected.Is_active != true) return;
            if (MessageBox.Show(this, "Deactivate " + selected.Category_name + "? Existing records are kept.", "Deactivate category", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using (var db = new premier_dbDataContext(Properties.Settings.Default.PremierDBConnectionString))
                { db.CommandTimeout = 15; db.Usp_categories_deactivate(selected.Category_id); }
                LoadCategories();
                lblFrontendNotice.Text = "Category deactivated. Historical records are preserved.";
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Category not deactivated", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}
