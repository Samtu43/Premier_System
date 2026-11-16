using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Premier_System
{
    public partial class PurchasingControl : UserControl
    {
        public PurchasingControl()
        {
            InitializeComponent();
            ShowPurchaseRequests();
        }

        private void btnPurchaseRequest_Click(object sender, EventArgs e)
        {
            ShowSection(
                "Purchase Requests",
                "Review and track purchase requests.",
                "+ Purchase Request",
                "Request No.", "Requested By", "Request Date", "Total Amount", "Status");
            SetActiveButton(btnPurchaseRequest);
        }

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            switch (btnAddRecord.Tag as string)
            {
                case "Purchase Requests":
                    using (var requestForm = new PurchaseRequestForm())
                    {
                        requestForm.ShowDialog(this.FindForm());
                    }
                    break;
                case "Purchase Orders":
                    using (var purchaseForm = new PurchaseOrderForm())
                    {
                        purchaseForm.ShowDialog(this.FindForm());
                    }
                    break;
                case "Supplier Quotations":
                    using (var QuotationForm = new SupplierQuotationForm()) 
                    {
                        QuotationForm.ShowDialog(this.FindForm());
                    }

                    break;
                case "Suppliers":
                    using (var SuppliersForm = new SupplierForm())
                    {
                        SuppliersForm.ShowDialog(this.FindForm());
                    }

                    break;
            }
        }

        private void btnPurchaseOrders_Click(object sender, EventArgs e)
        {
            ShowSection(
                "Purchase Orders",
                "Review and track purchase orders.",
                "+ Purchase Order",
                "PO Number", "Supplier", "Order Date", "Status");
            SetActiveButton(btnPurchaseOrders);
        }

        private void btnSupplierQuotations_Click(object sender, EventArgs e)
        {
            ShowSection(
                "Supplier Quotations",
                "Compare quotations received from suppliers.",
                "+ Supplier Quotation",
                "Quotation No.", "Supplier", "Received Date", "Valid Until", "Status");
            SetActiveButton(btnSupplierQuotations);
        }

        private void btnSupplier_Click(object sender, EventArgs e)
        {
            ShowSection(
                "Suppliers",
                "View and manage supplier information.",
                "+ Supplier",
                "Supplier ID", "Supplier Name", "Contact", "Status");
            SetActiveButton(btnSupplier);
        }

        private void ShowPurchaseRequests()
        {
            ShowSection(
                "Purchase Requests",
                "Review and track purchase requests.",
                "+ Purchase Request",
                "Request No.", "Requested By", "Request Date", "Total Amount", "Status");
            SetActiveButton(btnPurchaseRequest);
        }

        private void ShowSection(string title, string description, string addButtonText, params string[] columns)
        {
            lblSectionTitle.Text = title;
            lblSectionDescription.Text = description;
            btnAddRecord.Text = addButtonText;
            btnAddRecord.Tag = title;
            dgvRecords.Columns.Clear();

            foreach (string column in columns)
            {
                dgvRecords.Columns.Add(column, column);
            }
        }

        private void ShowEmptyDialog(string title)
        {
            using (var dialog = new Form())
            {
                dialog.Text = title;
                dialog.ClientSize = new System.Drawing.Size(600, 400);
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;
                dialog.ShowDialog(this.FindForm());
            }
        }

        private void SetActiveButton(Button activeButton)
        {
            Button[] buttons =
            {
                btnPurchaseRequest,
                btnPurchaseOrders,
                btnSupplierQuotations,
                btnSupplier
            };

            foreach (Button button in buttons)
            {
                button.BackColor = System.Drawing.Color.FromArgb(58, 72, 82);
                button.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F, System.Drawing.FontStyle.Regular);
            }

            activeButton.BackColor = System.Drawing.Color.FromArgb(43, 53, 61);
            activeButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F, System.Drawing.FontStyle.Bold);
        }
    }
}
