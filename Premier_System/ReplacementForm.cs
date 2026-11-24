using System;
using System.Data;
using System.Windows.Forms;
namespace Premier_System
{
 public partial class ReplacementForm:Form
 {
  private readonly DeliveryRepository repository=new DeliveryRepository();
  public ReplacementForm(){InitializeComponent();
            PremierTheme.Apply(this);if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime) LoadDetails();}
  private void LoadDetails(){try{cmbDetail.DataSource=repository.DeliveryDetailsForReplacement();cmbDetail.DisplayMember="label";cmbDetail.ValueMember="delivery_detail_id";}catch(Exception ex){MessageBox.Show(this,ex.Message,"Replacement",MessageBoxButtons.OK,MessageBoxIcon.Error);}}
  private void btnSave_Click(object sender,EventArgs e){try{if(cmbDetail.SelectedValue==null)throw new InvalidOperationException("Select a delivery detail.");repository.Request(Convert.ToInt32(cmbDetail.SelectedValue),Convert.ToInt32(numQuantity.Value),txtRemarks.Text.Trim());MessageBox.Show(this,"Replacement request saved.","Replacement",MessageBoxButtons.OK,MessageBoxIcon.Information);DialogResult=DialogResult.OK;Close();}catch(Exception ex){MessageBox.Show(this,ex.Message,"Could not save replacement",MessageBoxButtons.OK,MessageBoxIcon.Error);}}
 }
}
