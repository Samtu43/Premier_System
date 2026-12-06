using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class SupplierForm : Form
    {
        private readonly SupplierRepository repository = new SupplierRepository();
        private readonly int supplierId;

        public SupplierForm()
            : this(0)
        {
        }

        public SupplierForm(int supplierId)
        {
            this.supplierId = supplierId;
            InitializeComponent();
            PremierTheme.Apply(this);
            AutoScroll = true;
            if (this.supplierId > 0)
            {
                LoadSupplier();
            }
        }

        private void LoadSupplier()
        {
            lblTitle.Text = "Edit Supplier";
            lblSubtitle.Text = "Update the supplier company and contact details";
            this.Text = "Edit Supplier";
            btnSave.Text = "Save Changes";

            try
            {
                var row = repository.GetSupplier(supplierId);
                if (row == null)
                {
                    MessageBox.Show(this, "Supplier was not found in the database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                    return;
                }

                txtSupplierCode.Text = row["supplier_code"]?.ToString() ?? "";
                txtSupplierCode.ReadOnly = true;
                txtSupplierCode.BackColor = PremierTheme.Canvas;

                txtSupplierName.Text = row["supplier_name"]?.ToString() ?? "";
                txtContactPerson.Text = row["contact_person"] == DBNull.Value ? "" : row["contact_person"].ToString();
                txtPhone.Text = row["phone"] == DBNull.Value ? "" : row["phone"].ToString();
                txtEmail.Text = row["email"] == DBNull.Value ? "" : row["email"].ToString();
                txtAddress.Text = row["address"] == DBNull.Value ? "" : row["address"].ToString();
                chkIsActive.Checked = row["is_active"] != DBNull.Value && Convert.ToBoolean(row["is_active"]);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not load supplier details.\n\n" + ex.Message,
                    "Supplier", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (supplierId == 0 && string.IsNullOrWhiteSpace(txtSupplierCode.Text))
            {
                MessageBox.Show("Supplier Code is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSupplierCode.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtSupplierName.Text))
            {
                MessageBox.Show("Supplier Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSupplierName.Focus();
                return;
            }

            try
            {
                if (supplierId == 0)
                {
                    var newId = repository.Create(txtSupplierCode.Text.Trim(), txtSupplierName.Text.Trim(),
                        OptionalValue(txtContactPerson.Text), OptionalValue(txtPhone.Text),
                        OptionalValue(txtEmail.Text), OptionalValue(txtAddress.Text));
                    MessageBox.Show(this, "Supplier saved successfully. Supplier ID: " + newId,
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    repository.Update(supplierId, txtSupplierName.Text.Trim(),
                        OptionalValue(txtContactPerson.Text), OptionalValue(txtPhone.Text),
                        OptionalValue(txtEmail.Text), OptionalValue(txtAddress.Text),
                        chkIsActive.Checked);
                    MessageBox.Show(this, "Supplier updated successfully.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex) when (ex.Number == 50009)
            {
                MessageBox.Show(this,
                    "This supplier can’t be deactivated while it has open purchase orders.",
                    "Supplier", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                var msg = supplierId == 0
                    ? "Could not save the supplier. Check that the supplier code is unique and try again.\n\n" + ex.Message
                    : "Could not update the supplier.\n\n" + ex.Message;
                MessageBox.Show(this, msg, "Supplier", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string OptionalValue(string value)
        {
            return String.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
