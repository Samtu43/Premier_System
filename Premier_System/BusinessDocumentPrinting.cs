using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Premier_System
{
    internal enum BusinessDocumentKind { PurchaseOrder, PurchaseRequest, Quotation, ReceivingMemo, Followup }

    internal sealed class BusinessDocument
    {
        internal string Title, Number, Status, Mark, Note, Signature;
        internal decimal? Total;
        internal DataTable Header, Lines;
    }

    internal static class BusinessDocumentPrinting
    {
        private static DataTable Query(SqlConnection connection, SqlTransaction transaction, string sql, int id)
        {
            using (var command = new SqlCommand(sql, connection, transaction))
            using (var adapter = new SqlDataAdapter(command))
            {
                command.CommandTimeout = 20;
                command.Parameters.Add("@id", SqlDbType.Int).Value = id;
                var table = new DataTable(); adapter.Fill(table); return table;
            }
        }

        internal static BusinessDocument Load(BusinessDocumentKind kind, int id)
        {
            UserSession.Require(kind == BusinessDocumentKind.ReceivingMemo || kind == BusinessDocumentKind.Followup
                ? UserSession.CanViewDeliveries : UserSession.CanPurchase);
            if (id <= 0) throw new InvalidOperationException("Save the document before printing.");
            string header, lines;
            var result = new BusinessDocument();
            switch (kind)
            {
                case BusinessDocumentKind.PurchaseOrder:
                    result.Title = "PURCHASE ORDER";
                    header = @"SELECT po.po_number AS [Document Number],po.status AS [Status],po.po_date AS [Order Date],
                        po.expected_delivery_date AS [Expected Delivery],s.supplier_name AS [Supplier],s.address AS [Supplier Address],
                        s.contact_person AS [Contact],s.phone AS [Phone],s.email AS [Email],pr.pr_number AS [Purchase Request],
                        COALESCE(r.requisition_no,pr.replenishment_no) AS [Source Reference],u.full_name AS [Approved By],po.total_amount AS [Total]
                        FROM dbo.purchase_orders po JOIN dbo.suppliers s ON s.supplier_id=po.supplier_id
                        JOIN dbo.purchase_requests pr ON pr.purchase_request_id=po.purchase_request_id
                        LEFT JOIN dbo.requisitions r ON r.requisition_id=pr.requisition_id
                        LEFT JOIN dbo.users u ON u.user_id=po.approved_by WHERE po.purchase_order_id=@id";
                    lines = @"SELECT i.item_name AS [Item],i.unit_of_measure AS [Unit],d.quantity_ordered AS [Quantity],
                        d.unit_price AS [Unit Price],d.subtotal AS [Amount] FROM dbo.purchase_order_details d
                        JOIN dbo.items i ON i.item_id=d.item_id WHERE d.purchase_order_id=@id ORDER BY d.po_detail_id";
                    result.Note = "Supplier order. Receiving progress is recorded separately. Delivery address / instructions: confirm with the purchasing contact before dispatch.";
                    result.Signature = "Prepared by: ____________________      Approved by: ____________________";
                    break;
                case BusinessDocumentKind.PurchaseRequest:
                    result.Title = "PURCHASE REQUEST";
                    header = @"SELECT pr.pr_number AS [Document Number],pr.approval_status AS [Status],pr.request_date AS [Request Date],
                        COALESCE(r.requisition_no,pr.replenishment_no) AS [Source Reference],pr.source_type AS [Source Type],
                        u.full_name AS [Requested By],pr.budget_status AS [Budget Status],a.full_name AS [Approved By],
                        pr.approval_date AS [Approval Date],pr.source_remarks AS [Request Remarks],pr.review_remarks AS [Review Remarks],
                        pr.total_amount AS [Total] FROM dbo.purchase_requests pr
                        LEFT JOIN dbo.requisitions r ON r.requisition_id=pr.requisition_id
                        JOIN dbo.users u ON u.user_id=pr.requested_by LEFT JOIN dbo.users a ON a.user_id=pr.approved_by
                        WHERE pr.purchase_request_id=@id";
                    lines = @"SELECT i.item_name AS [Item],i.unit_of_measure AS [Unit],d.quantity AS [Quantity],
                        d.estimated_unit_price AS [Est. Unit Price],d.subtotal AS [Amount] FROM dbo.purchase_request_details d
                        JOIN dbo.items i ON i.item_id=d.item_id WHERE d.purchase_request_id=@id ORDER BY d.pr_detail_id";
                    result.Note = "Internal purchasing request. Amounts are estimates; this document is not an order to a supplier.";
                    result.Signature = "Requested by: ____________________      Reviewed / approved by: ____________________";
                    break;
                case BusinessDocumentKind.Quotation:
                    result.Title = "SUPPLIER QUOTATION RECORD";
                    header = @"SELECT q.quotation_number AS [Document Number],q.status AS [Status],q.quotation_date AS [Quotation Date],
                        q.valid_until AS [Valid Until],pr.pr_number AS [Purchase Request],s.supplier_name AS [Supplier],
                        s.address AS [Supplier Address],s.contact_person AS [Contact],s.phone AS [Phone],s.email AS [Email],q.total_amount AS [Total]
                        FROM dbo.supplier_quotations q JOIN dbo.purchase_requests pr ON pr.purchase_request_id=q.purchase_request_id
                        JOIN dbo.suppliers s ON s.supplier_id=q.supplier_id WHERE q.quotation_id=@id";
                    lines = @"SELECT i.item_name AS [Item],i.unit_of_measure AS [Unit],d.quoted_quantity AS [Quoted Qty],
                        d.quoted_unit_price AS [Unit Price],d.subtotal AS [Amount] FROM dbo.supplier_quotation_details d
                        JOIN dbo.items i ON i.item_id=d.item_id WHERE d.quotation_id=@id ORDER BY d.quotation_detail_id";
                    result.Note = "INTERNAL RECORD ONLY. System transcription of supplier quotation data; not the supplier's original quotation or a purchase order.";
                    result.Signature = "Recorded by: ____________________      Reviewed by: ____________________";
                    break;
                case BusinessDocumentKind.ReceivingMemo:
                    result.Title = "RECEIVING MEMO";
                    header = @"SELECT d.rm_number AS [Document Number],d.delivery_status AS [Status],d.delivery_date AS [Received On],
                        d.dr_number AS [Supplier DR],po.po_number AS [Purchase Order],s.supplier_name AS [Supplier],
                        u.full_name AS [Received By],d.remarks AS [Remarks] FROM dbo.deliveries d
                        JOIN dbo.purchase_orders po ON po.purchase_order_id=d.purchase_order_id
                        JOIN dbo.suppliers s ON s.supplier_id=po.supplier_id JOIN dbo.users u ON u.user_id=d.received_by WHERE d.delivery_id=@id";
                    lines = @"SELECT i.item_name AS [Item],i.unit_of_measure AS [Unit],dd.quantity_received AS [Received],
                        dd.quantity_damaged AS [Damaged],dd.quantity_accepted AS [Accepted],dd.condition_status AS [Condition],dd.remarks AS [Remarks]
                        FROM dbo.delivery_details dd JOIN dbo.purchase_order_details pd ON pd.po_detail_id=dd.po_detail_id
                        JOIN dbo.items i ON i.item_id=pd.item_id WHERE dd.delivery_id=@id ORDER BY dd.delivery_detail_id";
                    result.Note = "Only accepted goods increase inventory. Supplier DR is an external reference; this receiving memo is generated by Premier System.";
                    result.Signature = "Received / inspected by: ____________________      Supplier representative: ____________________";
                    break;
                default:
                    result.Title = "REPLACEMENT / SHORTAGE REQUEST";
                    header = @"SELECT 'FOLLOWUP-' + CONVERT(VARCHAR(20),f.replacement_id) AS [Document Number],
                        CASE f.status WHEN 'Fulfilled' THEN 'Completed' ELSE f.status END AS [Status],f.request_date AS [Request Date],
                        f.request_type AS [Request Type],d.rm_number AS [Receiving Memo],d.dr_number AS [Original Supplier DR],
                        po.po_number AS [Purchase Order],s.supplier_name AS [Supplier],s.contact_person AS [Contact],s.email AS [Email],
                        f.remarks AS [Remarks],f.cancellation_remarks AS [Cancellation Reason],u.full_name AS [Cancelled By],f.cancelled_at AS [Cancelled On]
                        FROM dbo.delivery_replacements f JOIN dbo.delivery_details dd ON dd.delivery_detail_id=f.delivery_detail_id
                        JOIN dbo.deliveries d ON d.delivery_id=dd.delivery_id
                        JOIN dbo.purchase_orders po ON po.purchase_order_id=d.purchase_order_id
                        JOIN dbo.suppliers s ON s.supplier_id=f.supplier_id LEFT JOIN dbo.users u ON u.user_id=f.cancelled_by
                        WHERE f.replacement_id=@id";
                    lines = @"SELECT i.item_name AS [Item],i.unit_of_measure AS [Unit],f.request_type AS [Type],
                        f.replacement_quantity AS [Requested],f.received_quantity AS [Accepted],
                        f.replacement_quantity-f.received_quantity AS [Unreceived]
                        FROM dbo.delivery_replacements f JOIN dbo.delivery_details dd ON dd.delivery_detail_id=f.delivery_detail_id
                        JOIN dbo.purchase_order_details pd ON pd.po_detail_id=dd.po_detail_id JOIN dbo.items i ON i.item_id=pd.item_id
                        WHERE f.replacement_id=@id";
                    result.Note = "Follow-up for the referenced delivery. Unreceived quantities on a CANCELLED request are cancelled balances, not an instruction to deliver.";
                    result.Signature = "Prepared by: ____________________      Supplier acknowledgment: ____________________";
                    break;
            }
            using (var connection = new SqlConnection(Properties.Settings.Default.PremierDBConnectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    result.Header = Query(connection, transaction, header, id);
                    if (result.Header.Rows.Count != 1) throw new InvalidOperationException("The saved document no longer exists.");
                    result.Lines = Query(connection, transaction, lines, id);
                    transaction.Commit();
                }
            }
            var row = result.Header.Rows[0];
            result.Number = Convert.ToString(row["Document Number"]);
            result.Status = Convert.ToString(row["Status"]);
            result.Mark = result.Status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase) ? "CANCELLED" :
                kind == BusinessDocumentKind.PurchaseRequest && result.Status != "Approved" ? "DRAFT" :
                kind == BusinessDocumentKind.PurchaseOrder && row.IsNull("Approved By") ? "DRAFT" :
                kind == BusinessDocumentKind.Quotation && (result.Status == "Pending" || result.Status == "Draft") ? "DRAFT" : "";
            if (row.Table.Columns.Contains("Total") && !row.IsNull("Total")) result.Total = Convert.ToDecimal(row["Total"]);
            return result;
        }

        internal static string Display(object value)
        {
            if (value == null || value == DBNull.Value) return "-";
            if (value is DateTime) return ((DateTime)value).ToString("dd MMM yyyy, HH:mm");
            if (value is decimal) return ((decimal)value).ToString("N2", CultureInfo.GetCultureInfo("en-PH"));
            return Convert.ToString(value);
        }

        internal static void Preview(IWin32Window owner, BusinessDocumentKind kind, int id)
        {
            try
            {
                var data = Load(kind, id); // Always reload; unsaved editor values are never printed.
                using (var renderer = new BusinessDocumentRenderer(data))
                using (var document = new PrintDocument())
                using (var dialog = new Form { Text = data.Title + " - " + data.Number + " | Saved record", Width = 1080, Height = 820, StartPosition = FormStartPosition.CenterParent })
                using (var preview = new PrintPreviewControl { Dock = DockStyle.Fill, AutoZoom = true, UseAntiAlias = true })
                using (var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 52, Padding = new Padding(8), WrapContents = false })
                {
                    document.DocumentName = data.Number + " - " + data.Title;
                    document.DefaultPageSettings.Margins = new Margins(48, 48, 44, 44);
                    var a4 = document.PrinterSettings.PaperSizes.Cast<PaperSize>().FirstOrDefault(p => p.Kind == PaperKind.A4);
                    if (a4 != null) document.DefaultPageSettings.PaperSize = a4;
                    document.BeginPrint += (s, e) => renderer.Reset();
                    document.PrintPage += (s, e) => e.HasMorePages = renderer.DrawPage(e.Graphics, e.MarginBounds);
                    var print = new PremierButton { Text = "Print / Save PDF", Width = 150, Height = 34 };
                    var previous = new PremierButton { Text = "Previous", Width = 90, Height = 34 };
                    var next = new PremierButton { Text = "Next", Width = 75, Height = 34 };
                    var zoom = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 90 };
                    zoom.Items.AddRange(new object[] { "Fit page", "100%", "150%" }); zoom.SelectedIndex = 0;
                    var close = new PremierButton { Text = "Close", Width = 80, Height = 34 };
                    print.Click += (s, e) =>
                    {
                        try
                        {
                            using (var picker = new PrintDialog { Document = document, UseEXDialog = true, AllowSomePages = false })
                                if (picker.ShowDialog(dialog) == DialogResult.OK) document.Print();
                        }
                        catch (Exception ex) { MessageBox.Show(dialog, ex.Message, "Could not print", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
                    };
                    previous.Click += (s, e) => preview.StartPage = Math.Max(0, preview.StartPage - 1);
                    next.Click += (s, e) => preview.StartPage++;
                    zoom.SelectedIndexChanged += (s, e) => { preview.AutoZoom = zoom.SelectedIndex == 0; if (!preview.AutoZoom) preview.Zoom = zoom.SelectedIndex == 1 ? 1 : 1.5; };
                    close.Click += (s, e) => dialog.Close();
                    toolbar.Controls.AddRange(new Control[] { print, previous, next, zoom, close });
                    preview.Document = document;
                    dialog.Controls.Add(preview); dialog.Controls.Add(toolbar);
                    dialog.Size = new Size(Math.Min(dialog.Width, Screen.FromControl(dialog).WorkingArea.Width - 24), Math.Min(dialog.Height, Screen.FromControl(dialog).WorkingArea.Height - 24));
                    dialog.ShowDialog(owner);
                }
            }
            catch (Exception ex) { MessageBox.Show(owner, ex.Message, "Unable to preview saved document", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }

    // Uses physical print units, repeated headers and wrapped, splittable table rows.
    // DrawPage also renders to bitmap graphics for printer-independent layout checks.
    internal sealed class BusinessDocumentRenderer : IDisposable
    {
        private sealed class Band { internal string[] Cells; internal bool Bold, Item, Shade, Rule; internal float[] Widths; }
        private readonly BusinessDocument data;
        private readonly Font body = new Font("Segoe UI", 9F), bold = new Font("Segoe UI", 9F, FontStyle.Bold), title = new Font("Segoe UI", 18F, FontStyle.Bold);
        private readonly List<Band> bands = new List<Band>();
        private int index, page;
        private float rowHeight;
        private List<Band> tableHeaders;
        internal BusinessDocumentRenderer(BusinessDocument value) { data = value; }
        internal void Reset() { index = page = 0; bands.Clear(); }
        private List<Band> Wrap(Graphics g, string[] cells, float[] widths, float width, bool isBold, bool item, bool shade)
        {
            var wrapped = cells.Select((c, i) => InventoryRecordDetailsForm.WrapLine(g, isBold ? bold : body, c, (int)(width * widths[i] - 14)).ToList()).ToList();
            var output = new List<Band>();
            for (int line = 0; line < wrapped.Max(c => c.Count); line++)
                output.Add(new Band { Cells = wrapped.Select(c => line < c.Count ? c[line] : "").ToArray(), Widths = widths, Bold = isBold, Item = item, Shade = shade });
            output[output.Count - 1].Rule = item;
            return output;
        }
        private void Build(Graphics g, float width)
        {
            rowHeight = body.GetHeight(g) + 9;
            foreach (DataColumn column in data.Header.Columns)
                if (column.ColumnName != "Document Number" && column.ColumnName != "Status" && column.ColumnName != "Total")
                    bands.AddRange(Wrap(g, new[] { column.ColumnName.ToUpperInvariant(), BusinessDocumentPrinting.Display(data.Header.Rows[0][column]) }, new[] { .27F, .73F }, width, false, false, false));
            bands.Add(new Band { Cells = new[] { "" }, Widths = new[] { 1F } });
            var columns = data.Lines.Columns.Cast<DataColumn>().ToArray();
            var widths = columns.Select((c, i) => i == 0 ? .34F : .66F / Math.Max(1, columns.Length - 1)).ToArray();
            tableHeaders = Wrap(g, columns.Select(c => c.ColumnName.ToUpperInvariant()).ToArray(), widths, width, true, false, false);
            bands.AddRange(tableHeaders);
            int row = 0;
            foreach (DataRow values in data.Lines.Rows)
                bands.AddRange(Wrap(g, columns.Select(c => BusinessDocumentPrinting.Display(values[c])).ToArray(), widths, width, false, true, row++ % 2 == 0));
            if (data.Lines.Rows.Count == 0) bands.AddRange(Wrap(g, new[] { "No saved item lines." }, new[] { 1F }, width, false, false, false));
            bands.Add(new Band { Cells = new[] { "" }, Widths = new[] { 1F } });
            if (data.Total.HasValue) bands.AddRange(Wrap(g, new[] { "TOTAL AMOUNT  PHP " + data.Total.Value.ToString("N2", CultureInfo.GetCultureInfo("en-PH")) }, new[] { 1F }, width, true, false, false));
            bands.AddRange(Wrap(g, new[] { data.Note }, new[] { 1F }, width, false, false, false));
            bands.Add(new Band { Cells = new[] { "" }, Widths = new[] { 1F } });
            bands.AddRange(Wrap(g, new[] { data.Signature }, new[] { 1F }, width, false, false, false));
        }
        private void DrawBand(Graphics g, Band band, float x, float y, float width)
        {
            if (band.Shade) using (var brush = new SolidBrush(Color.FromArgb(246, 248, 251))) g.FillRectangle(brush, x, y, width, rowHeight);
            for (int i = 0; i < band.Cells.Length; i++)
            {
                g.DrawString(band.Cells[i], band.Bold ? bold : body, Brushes.Black, x + 7, y + 3);
                x += width * band.Widths[i];
            }
            if (band.Rule) using (var pen = new Pen(Color.FromArgb(223, 228, 234))) g.DrawLine(pen, x - width, y + rowHeight, x, y + rowHeight);
        }
        internal bool DrawPage(Graphics g, Rectangle bounds)
        {
            if (bounds.Width < 400 || bounds.Height < 380) throw new InvalidOperationException("Select A4/Letter paper with normal margins.");
            if (bands.Count == 0) Build(g, bounds.Width);
            ++page;
            var logo = PremierTheme.Asset("PremierLogo");
            if (logo != null)
            {
                float scale = Math.Min(130F / logo.Width, 64F / logo.Height);
                g.DrawImage(logo, bounds.Left, bounds.Top, logo.Width * scale, logo.Height * scale);
            }
            g.DrawString("PREMIER AIRCONDITIONING", bold, Brushes.Black, bounds.Left + 150, bounds.Top + 8);
            g.DrawString(data.Number, bold, Brushes.Black, bounds.Left + 150, bounds.Top + 32);
            float y = bounds.Top + 82;
            var titleLines = InventoryRecordDetailsForm.WrapLine(g, title, data.Title, bounds.Width).ToList();
            foreach (var line in titleLines) { g.DrawString(line, title, Brushes.Black, bounds.Left, y); y += title.GetHeight(g) + 2; }
            g.DrawString((String.IsNullOrEmpty(data.Mark) ? "" : data.Mark + "  |  ") + "Status: " + data.Status, bold, Brushes.Black, bounds.Left, y);
            y += 30;
            using (var pen = new Pen(Color.FromArgb(30, 86, 143), 2)) g.DrawLine(pen, bounds.Left, y, bounds.Right, y);
            y += 14;
            if (index < bands.Count && bands[index].Item)
                foreach (var header in tableHeaders) { DrawBand(g, header, bounds.Left, y, bounds.Width); y += rowHeight; }
            int start = index;
            while (index < bands.Count && y + rowHeight <= bounds.Bottom - 36)
            {
                DrawBand(g, bands[index++], bounds.Left, y, bounds.Width); y += rowHeight;
            }
            if (start == index && index < bands.Count) throw new InvalidOperationException("Printable area is too small.");
            using (var pen = new Pen(Color.LightGray)) g.DrawLine(pen, bounds.Left, bounds.Bottom - 24, bounds.Right, bounds.Bottom - 24);
            g.DrawString(data.Number + "  |  Saved record", body, Brushes.Gray, bounds.Left, bounds.Bottom - 18);
            string footer = "Page " + page;
            g.DrawString(footer, body, Brushes.Gray, bounds.Right - g.MeasureString(footer, body).Width, bounds.Bottom - 18);
            return index < bands.Count;
        }
        public void Dispose() { body.Dispose(); bold.Dispose(); title.Dispose(); }
    }
}
