using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Premier_System
{
    public sealed partial class DeliveryControl : UserControl
    {
        private readonly DeliveryRepository repo = new DeliveryRepository();
        private string mode = "Receiving";

        public DeliveryControl()
        {
            InitializeComponent();
            PremierTheme.EnableRowHover(grid);
            PremierTheme.ApplyPalette(this);
            receiving.Click += (sender, e) => LoadDeliveries();
            replacements.Click += (sender, e) => LoadReplacements();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime) LoadDeliveries();
        }

        private void UpdateTabStyle()
        {
            receiving.BackColor = mode == "Receiving" ? PremierTheme.SkyTint : Color.White;
            replacements.BackColor = mode == "Replacement" ? PremierTheme.SkyTint : Color.White;
            receiving.ForeColor = mode == "Receiving" ? PremierTheme.Accent : PremierTheme.Ink;
            replacements.ForeColor = mode == "Replacement" ? PremierTheme.Accent : PremierTheme.Ink;
        }

        private void LoadDeliveries()
        {
            mode = "Receiving";
            section.Text = "Receive Delivery";
            add.Text = "+ Receive Delivery";
            add.Visible = UserSession.CanManageStock;
            grid.Name = "deliveryRecords";
            UpdateTabStyle();
            try { grid.DataSource = repo.Deliveries(); RenameColumns(); }
            catch (Exception ex) { Error(ex); }
        }

        private void LoadReplacements()
        {
            mode = "Replacement";
            section.Text = "Delivery Follow-ups";
            add.Text = "+ Request Replacement";
            add.Visible = UserSession.CanManageStock;
            grid.Name = "deliveryReplacementRecords";
            UpdateTabStyle();
            try { grid.DataSource = repo.Followups(); RenameColumns(); }
            catch (Exception ex) { Error(ex); }
        }

        private void RenameColumns()
        {
            foreach (DataGridViewColumn column in grid.Columns)
            {
                column.HeaderText = column.Name.Replace("_", " ").ToUpperInvariant();
                column.Visible = !column.Name.StartsWith("_");
                if (column.ValueType == typeof(DateTime)) column.DefaultCellStyle.Format = "dd MMM yyyy, HH:mm";
            }
        }

        private void Add(object sender, EventArgs e)
        {
            if (!UserSession.CanManageStock) return;
            try
            {
                using (var form = mode == "Replacement" ? (Form)new ReplacementForm() : new ReceivingForm())
                {
                    if (form.ShowDialog(FindForm()) != DialogResult.OK) return;
                    if (mode == "Replacement") LoadReplacements();
                    else LoadDeliveries();
                }
            }
            catch (Exception ex) { Error(ex); }
        }

        private void Details(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (mode == "Replacement")
            {
                try
                {
                    using (var form = new DeliveryFollowupForm(Convert.ToInt32(grid.Rows[e.RowIndex].Cells["_id"].Value))) form.ShowDialog(FindForm());
                    LoadReplacements();
                }
                catch (Exception ex) { Error(ex); }
                return;
            }
            var value = grid.Rows[e.RowIndex].Cells["delivery_id"].Value;
            if (value == null || value == DBNull.Value) return;
            try
            {
                var lines = repo.DeliveryLines(Convert.ToInt32(value));
                using (var detailsGrid = new DataGridView
                {
                    DataSource = lines,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    RowHeadersVisible = false,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
                    Dock = DockStyle.Fill
                })
                using (var dialog = new Form
                {
                    Text = "Received delivery details",
                    Size = new Size(1000, 460),
                    MinimumSize = new Size(700, 350),
                    StartPosition = FormStartPosition.CenterParent
                })
                {
                    dialog.Controls.Add(detailsGrid);
                    PremierTheme.ApplyPalette(dialog);
                    dialog.ShowDialog(FindForm());
                }
            }
            catch (Exception ex) { Error(ex); }
        }

        private void Error(Exception exception)
        {
            MessageBox.Show(this, "Could not load or save delivery records.\n\n" + exception.Message,
                "Delivery", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    internal class DeliveryEntryForm : Form
    {
        readonly DeliveryRepository repo; readonly bool replacement; readonly ComboBox choice=new ComboBox(); readonly TextBox dr=new TextBox(),remarks=new TextBox(); readonly NumericUpDown qty=new NumericUpDown(); readonly DataGridView lines=new DataGridView(); readonly Button save=new PremierButton(); readonly DateTimePicker date=new DateTimePicker();
        public DeliveryEntryForm(DeliveryRepository repository,bool isReplacement)
        {
            repo=repository;replacement=isReplacement;Text=isReplacement?"Request Replacement":"Receive Delivery";Size=new Size(850,570);StartPosition=FormStartPosition.CenterParent;BackColor=PremierTheme.Canvas;
            AddLabel("Purchase order / delivery line",20,20);choice.SetBounds(220,18,580,28);choice.DropDownStyle=ComboBoxStyle.DropDownList;Controls.Add(choice);
            AddLabel(isReplacement?"Replacement quantity":"Supplier DR number",20,58);dr.SetBounds(220,56,240,28);Controls.Add(dr);qty.SetBounds(220,56,160,28);qty.Minimum=1;qty.Maximum=100000;qty.Visible=isReplacement;Add(qty);
            AddLabel("Delivery date",20,96);date.SetBounds(220,94,240,28);date.Enabled=false;Add(date);
            AddLabel("Remarks",20,134);remarks.SetBounds(220,132,580,28);Controls.Add(remarks);
            lines.SetBounds(20,180,790,290);lines.Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right;lines.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;lines.AllowUserToAddRows=false;lines.BackgroundColor=Color.White;Add(lines);
            save.Text=isReplacement?"Submit request":"Receive delivery";save.SetBounds(650,485,160,36);save.Anchor=AnchorStyles.Bottom|AnchorStyles.Right;save.Click+=Save;Add(save);
            if(isReplacement){var t=repo.DeliveryDetailsForReplacement();choice.DataSource=t;choice.DisplayMember="label";choice.ValueMember="delivery_detail_id";lines.Visible=false;}
            else{choice.DataSource=repo.Orders();choice.DisplayMember="po_number";choice.ValueMember="purchase_order_id";choice.SelectedIndexChanged+=(s,e)=>LoadLines();}
            PremierTheme.ApplyPalette(this);
        }
        void AddLabel(string text,int x,int y){var l=new Label{Text=text,Left=x,Top=y+4,Width=195};Controls.Add(l);} void Add(Control c){Controls.Add(c);}
        void LoadLines(){if(choice.SelectedValue==null||!(choice.SelectedValue is int))return;var t=repo.OrderLines((int)choice.SelectedValue);lines.DataSource=t;if(t.Columns.Contains("po_detail_id")){} }
        void Save(object s,EventArgs e){try{if(choice.SelectedValue==null)throw new InvalidOperationException("Select a record first.");if(replacement)repo.Request(Convert.ToInt32(choice.SelectedValue),Convert.ToInt32(qty.Value),remarks.Text);else{var data=lines.DataSource as DataTable;if(data==null||data.Rows.Count==0)throw new InvalidOperationException("Selected purchase order has no lines.");var payload=new DataTable();payload.Columns.Add("po_detail_id",typeof(int));payload.Columns.Add("quantity_received",typeof(int));payload.Columns.Add("quantity_damaged",typeof(int));payload.Columns.Add("condition_status",typeof(string));payload.Columns.Add("remarks",typeof(string));foreach(DataRow row in data.Rows){payload.Rows.Add(Convert.ToInt32(row["po_detail_id"]),0,0,"Good","");}var form=new ReceiveLinesForm(data);if(form.ShowDialog(this)!=DialogResult.OK)return;payload=form.Result;var result=repo.Receive(Convert.ToInt32(choice.SelectedValue),dr.Text,UserSession.Current.UserId,remarks.Text,payload);MessageBox.Show("Delivery received. Delivery ID: "+result.Rows[0]["delivery_id"]+"; RM: "+result.Rows[0]["rm_number"]);}
            DialogResult=DialogResult.OK;Close();}catch(Exception ex){MessageBox.Show(this,ex.Message,"Delivery",MessageBoxButtons.OK,MessageBoxIcon.Error);}}
    }
    internal sealed class ReceiveLinesForm:Form{public DataTable Result{get;private set;}public ReceiveLinesForm(DataTable po){Text="Received quantities";Size=new Size(800,420);var g=new DataGridView{Dock=DockStyle.Top,Height=320,DataSource=po,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill};Controls.Add(g);var b=new PremierButton{Text="Continue",Dock=DockStyle.Bottom,Height=36};b.Click+=(s,e)=>{Result=new DataTable();Result.Columns.Add("po_detail_id",typeof(int));Result.Columns.Add("quantity_received",typeof(int));Result.Columns.Add("quantity_damaged",typeof(int));Result.Columns.Add("condition_status",typeof(string));Result.Columns.Add("remarks",typeof(string));foreach(DataGridViewRow r in g.Rows)if(!r.IsNewRow){var v=r.Cells["po_detail_id"].Value;Result.Rows.Add(Convert.ToInt32(v),1,0,"Good","");}DialogResult=DialogResult.OK;Close();};Controls.Add(b);PremierTheme.ApplyPalette(this);}}
}
