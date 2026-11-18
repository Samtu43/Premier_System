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
        public static readonly List<string> Suppliers = new List<string>
        {
            "Northstar Supplies", "Metro Office Traders", "Premier Tech Depot"
        };

        public static readonly List<DemoPurchaseRequest> PurchaseRequests = new List<DemoPurchaseRequest>
        {
            new DemoPurchaseRequest
            {
                Number = "PR-2026-001", RequisitionNumber = "RF-2026-015", RequestedBy = "Jordan Lee",
                RequestDate = new DateTime(2026, 11, 18), TotalAmount = 14900m,
                BudgetStatus = "Within Budget", ApprovalStatus = "Approved",
                Lines = new List<DemoQuotationLine>
                {
                    new DemoQuotationLine { PrDetailId = 201, ItemName = "Office printer", RequestedQuantity = 1, QuotedQuantity = 1, UnitPrice = 9800m },
                    new DemoQuotationLine { PrDetailId = 202, ItemName = "Printer paper (ream)", RequestedQuantity = 10, QuotedQuantity = 10, UnitPrice = 220m },
                    new DemoQuotationLine { PrDetailId = 203, ItemName = "Toner cartridge", RequestedQuantity = 2, QuotedQuantity = 2, UnitPrice = 1450m }
                }
            }
        };

        public static readonly List<DemoSupplierQuotation> Quotations = new List<DemoSupplierQuotation>
        {
            new DemoSupplierQuotation
            {
                Number = "QT-2026-001", PurchaseRequest = PurchaseRequests[0], Supplier = "Northstar Supplies",
                QuoteDate = new DateTime(2026, 11, 18), ValidUntil = new DateTime(2026, 12, 18), Status = "Received",
                Lines = new List<DemoQuotationLine>
                {
                    new DemoQuotationLine { PrDetailId = 201, ItemName = "Office printer", RequestedQuantity = 1, QuotedQuantity = 1, UnitPrice = 9600m },
                    new DemoQuotationLine { PrDetailId = 202, ItemName = "Printer paper (ream)", RequestedQuantity = 10, QuotedQuantity = 10, UnitPrice = 215m },
                    new DemoQuotationLine { PrDetailId = 203, ItemName = "Toner cartridge", RequestedQuantity = 2, QuotedQuantity = 2, UnitPrice = 1400m }
                }
            }
        };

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

