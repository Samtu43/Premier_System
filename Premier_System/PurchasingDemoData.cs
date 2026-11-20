using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Premier_System
{
    public sealed class DemoPurchaseRequest
    {
        public string Number;
        public string RequisitionNumber;
        public string RequestedBy;
        public DateTime RequestDate;
        public decimal TotalAmount;
        public string BudgetStatus;
        public string ApprovalStatus;
        public List<DemoQuotationLine> Lines = new List<DemoQuotationLine>();
        public override string ToString() { return Number; }
    }

    public sealed class DemoQuotationLine
    {
        public int PrDetailId;
        public string ItemName;
        public int RequestedQuantity;
        public int QuotedQuantity;
        public decimal UnitPrice;
        public decimal Subtotal { get { return QuotedQuantity * UnitPrice; } }
    }

    public sealed class DemoSupplierQuotation
    {
        public string Number;
        public DemoPurchaseRequest PurchaseRequest;
        public string Supplier;
        public DateTime QuoteDate;
        public DateTime ValidUntil;
        public string Status;
        public List<DemoQuotationLine> Lines = new List<DemoQuotationLine>();
        public decimal TotalAmount { get { return Lines.Sum(line => line.Subtotal); } }
        public string DisplayText { get { return Number + " - " + Supplier; } }
    }

    internal static class PurchasingDemoData
    {
        public static readonly List<string> Suppliers = new List<string>();

        public static readonly List<DemoPurchaseRequest> PurchaseRequests = new List<DemoPurchaseRequest>();

        public static readonly List<DemoSupplierQuotation> Quotations = new List<DemoSupplierQuotation>();

        public static DemoPurchaseRequest FindRequest(string number)
        {
            return PurchaseRequests.FirstOrDefault(request => request.Number == number);
        }

        public static DemoSupplierQuotation FindQuotation(string number)
        {
            return Quotations.FirstOrDefault(quotation => quotation.Number == number);
        }

        public static DemoSupplierQuotation AddQuotation(DemoPurchaseRequest request, string supplier,
            DateTime quoteDate, DateTime validUntil, List<DemoQuotationLine> lines)
        {
            var number = "QT-2026-" + (Quotations.Count + 1).ToString("000");
            var quotation = new DemoSupplierQuotation
            {
                Number = number, PurchaseRequest = request, Supplier = supplier,
                QuoteDate = quoteDate, ValidUntil = validUntil, Status = "Pending", Lines = lines
            };
            Quotations.Add(quotation);
            return quotation;
        }
    }

}

