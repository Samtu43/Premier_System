using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Premier_System
{
    public sealed class DeliveryControl : UserControl
    {
        readonly DeliveryRepository repo = new DeliveryRepository();
        readonly Label title=new Label(), sub=new Label(), section=new Label();
        readonly Button receiving=new Button(), replacements=new Button(), add=new Button();
        readonly DataGridView grid=new DataGridView(); string mode="Receiving";
        public DeliveryControl()
        {
            BackColor=PremierTheme.Canvas; title.SetBounds(28,24,500,34);title.Text="Delivery";title.Font=new Font("Microsoft Sans Serif",18,FontStyle.Bold);title.ForeColor=PremierTheme.DarkAccent;
            sub.SetBounds(28,66,500,22);sub.Text="PREMIER WORKSPACE";sub.Font=new Font("Microsoft Sans Serif",10,FontStyle.Bold);sub.ForeColor=PremierTheme.Ink;
            Style(receiving,"Receive Delivery",28);Style(replacements,"Replacement",164);receiving.Click+=(s,e)=>LoadDeliveries();replacements.Click+=(s,e)=>LoadReplacements();
            section.SetBounds(28,158,600,28);section.Font=new Font("Microsoft Sans Serif",14,FontStyle.Bold);
            add.SetBounds(Width-180,150,150,38);add.Anchor=AnchorStyles.Top|AnchorStyles.Right;add.Click+=Add;
            grid.SetBounds(28,205,Width-56,Height-230);grid.Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right;grid.ReadOnly=true;grid.AllowUserToAddRows=false;grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;grid.SelectionMode=DataGridViewSelectionMode.FullRowSelect;grid.BackgroundColor=Color.White;grid.CellDoubleClick+=Details;
            Controls.AddRange(new Control[]{title,sub,receiving,replacements,section,add,grid});PremierTheme.ApplyPalette(this);LoadDeliveries();
        }
        void Style(Button b,string text,int x){b.Text=text;b.SetBounds(x,96,128,42);b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=0;b.BackColor=PremierTheme.DarkAccent;b.ForeColor=Color.White;b.Font=new Font("Microsoft Sans Serif",8.5f,FontStyle.Bold);}
        void LoadDeliveries(){mode="Receiving";section.Text="Receive Delivery";add.Text="+ Receive Delivery";try{grid.DataSource=repo.Deliveries();RenameColumns();}catch(Exception ex){Error(ex);}}
        void LoadReplacements(){mode="Replacement";section.Text="Replacement Requests";add.Text="+ Replacement Request";try{grid.DataSource=repo.Replacements();RenameColumns();}catch(Exception ex){Error(ex);}}
        void RenameColumns(){foreach(DataGridViewColumn c in grid.Columns){switch(c.Name){case "delivery_id":c.HeaderText="Delivery ID (read only)";break;case "purchase_order_id":c.HeaderText="Purchase Order ID";break;case "dr_number":c.HeaderText="DR Number";break;case "delivery_date":c.HeaderText="Delivery Date";break;case "received_by":c.HeaderText="Received By";break;case "delivery_status":c.HeaderText="Delivery Status";break;case "delivery_detail_id":c.HeaderText="Delivery Detail ID (read only)";break;case "replacement_id":c.HeaderText="Replacement ID (read only)";break;case "quantity_accepted":c.HeaderText="Quantity Accepted";break;case "quantity_damaged":c.HeaderText="Quantity Damaged";break;case "quantity_short":c.HeaderText="Quantity Short";break;case "replacement_quantity":c.HeaderText="Replacement Quantity";break;case "po_detail_id":c.HeaderText="Purchase Order Detail ID";break;}}}
        void Add(object s,EventArgs e){try{using(var f=(mode=="Replacement" ? (Form)new ReplacementForm() : new ReceivingForm()))if(f.ShowDialog(FindForm())==DialogResult.OK){if(mode=="Replacement")LoadReplacements();else LoadDeliveries();}}catch(Exception ex){Error(ex);}}
        void Details(object s,DataGridViewCellEventArgs e){if(e.RowIndex<0)return;try{if(mode=="Receiving"&&grid.Rows[e.RowIndex].Cells["delivery_id"].Value!=null){var t=repo.DeliveryLines(Convert.ToInt32(grid.Rows[e.RowIndex].Cells["delivery_id"].Value));using(var f=new DataGridView{DataSource=t,ReadOnly=true,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,Width=900,Height=300})using(var d=new Form{Text="Received delivery details",Width=950,Height=380,StartPosition=FormStartPosition.CenterParent}){f.Dock=DockStyle.Fill;d.Controls.Add(f);PremierTheme.ApplyPalette(d);d.ShowDialog(FindForm());}}}catch(Exception ex){Error(ex);}}
        void Error(Exception ex){MessageBox.Show(this,"Could not load or save delivery records.\n\n"+ex.Message,"Delivery",MessageBoxButtons.OK,MessageBoxIcon.Error);}
    }

    internal class DeliveryEntryForm : Form
    {
        readonly DeliveryRepository repo; readonly bool replacement; readonly ComboBox choice=new ComboBox(); readonly TextBox dr=new TextBox(),remarks=new TextBox(); readonly NumericUpDown qty=new NumericUpDown(); readonly DataGridView lines=new DataGridView(); readonly Button save=new Button(); readonly DateTimePicker date=new DateTimePicker();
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
    internal sealed class ReceiveLinesForm:Form{public DataTable Result{get;private set;}public ReceiveLinesForm(DataTable po){Text="Received quantities";Size=new Size(800,420);var g=new DataGridView{Dock=DockStyle.Top,Height=320,DataSource=po,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill};Controls.Add(g);var b=new Button{Text="Continue",Dock=DockStyle.Bottom,Height=36};b.Click+=(s,e)=>{Result=new DataTable();Result.Columns.Add("po_detail_id",typeof(int));Result.Columns.Add("quantity_received",typeof(int));Result.Columns.Add("quantity_damaged",typeof(int));Result.Columns.Add("condition_status",typeof(string));Result.Columns.Add("remarks",typeof(string));foreach(DataGridViewRow r in g.Rows)if(!r.IsNewRow){var v=r.Cells["po_detail_id"].Value;Result.Rows.Add(Convert.ToInt32(v),1,0,"Good","");}DialogResult=DialogResult.OK;Close();};Controls.Add(b);PremierTheme.ApplyPalette(this);}}
}
