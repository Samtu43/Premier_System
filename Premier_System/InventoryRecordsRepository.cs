using System;
using System.Data;
using System.Data.SqlClient;

namespace Premier_System
{
    internal enum InventoryRecordType { AllMovements, ReceivedItems, ReleasedItems, StockAdjustments, ReplenishmentRequests }
    internal sealed class InventoryRecordDetails
    {
        internal string Title;
        internal DataTable Header;
        internal DataTable Lines;
        internal DataTable References;
    }
    internal sealed class InventoryRecordsRepository
    {
        private DataTable Query(string sql, int? id = null)
        {
            using (var connection = new SqlConnection(Properties.Settings.Default.PremierDBConnectionString))
            using (var command = new SqlCommand(sql, connection))
            using (var adapter = new SqlDataAdapter(command))
            {
                command.CommandTimeout = 20;
                command.Parameters.Add("@id", SqlDbType.Int).Value = id.HasValue ? (object)id.Value : DBNull.Value;
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }
        internal DataTable Load(InventoryRecordType type) { return Query(ListSql(type)); }
        private static string ListSql(InventoryRecordType type)
        {
            switch (type)
            {
                case InventoryRecordType.AllMovements:
                case InventoryRecordType.StockAdjustments:
                    return @"SELECT m.movement_id AS [_id], m.movement_date AS [Date],
                        CASE m.movement_type WHEN 'RECEIPT' THEN 'Received' WHEN 'ISSUANCE' THEN 'Released' ELSE 'Adjusted' END AS [Activity],
                        i.item_name AS [Item], i.item_code AS [Code], m.quantity_before AS [Previous Balance],
                        m.quantity_change AS [Change], m.quantity_after AS [Balance], i.unit_of_measure AS [Unit],
                        COALESCE(h.issuance_number, d.rm_number, 'Movement #' + CONVERT(VARCHAR(20),m.movement_id)) AS [Reference],
                        COALESCE(r.requisition_no, pr.replenishment_no, rf.requisition_no) AS [Source Reference],
                        pr.pr_number AS [PR Number], po.po_number AS [PO Number], u.full_name AS [Performed By]
                        FROM dbo.inventory_movement m
                        JOIN dbo.items i ON i.item_id=m.item_id
                        JOIN dbo.users u ON u.user_id=m.performed_by
                        LEFT JOIN dbo.delivery_details dd ON dd.delivery_detail_id=m.delivery_detail_id
                        LEFT JOIN dbo.deliveries d ON d.delivery_id=dd.delivery_id
                        LEFT JOIN dbo.purchase_orders po ON po.purchase_order_id=d.purchase_order_id
                        LEFT JOIN dbo.purchase_requests pr ON pr.purchase_request_id=po.purchase_request_id
                        LEFT JOIN dbo.requisitions rf ON rf.requisition_id=pr.requisition_id
                        LEFT JOIN dbo.inventory_issuance_details hd ON hd.issuance_detail_id=m.issuance_detail_id
                        LEFT JOIN dbo.inventory_issuances h ON h.issuance_id=hd.issuance_id
                        LEFT JOIN dbo.requisitions r ON r.requisition_id=h.requisition_id
                        WHERE (@id IS NULL OR m.movement_id=@id) " +
                        (type == InventoryRecordType.StockAdjustments ? " AND m.movement_type='ADJUSTMENT' " : "") +
                        " ORDER BY m.movement_date DESC,m.movement_id DESC";
                case InventoryRecordType.ReceivedItems:
                    return @"SELECT d.delivery_id AS [_id], d.delivery_date AS [Date], d.rm_number AS [Receiving Memo],
                        d.dr_number AS [Supplier DR], po.po_number AS [PO Number], s.supplier_name AS [Supplier],
                        COALESCE(pr.replenishment_no,r.requisition_no) AS [Source Reference], pr.pr_number AS [PR Number],
                        totals.line_count AS [Item Lines], totals.damaged_lines AS [Damaged Lines],
                        d.delivery_status AS [Status], u.full_name AS [Received By], d.remarks AS [Remarks]
                        FROM dbo.deliveries d
                        JOIN dbo.purchase_orders po ON po.purchase_order_id=d.purchase_order_id
                        JOIN dbo.suppliers s ON s.supplier_id=po.supplier_id
                        JOIN dbo.purchase_requests pr ON pr.purchase_request_id=po.purchase_request_id
                        LEFT JOIN dbo.requisitions r ON r.requisition_id=pr.requisition_id
                        JOIN dbo.users u ON u.user_id=d.received_by
                        OUTER APPLY (SELECT COUNT(*) AS line_count,SUM(CASE WHEN dd.quantity_damaged>0 THEN 1 ELSE 0 END) AS damaged_lines FROM dbo.delivery_details dd WHERE dd.delivery_id=d.delivery_id) totals
                        WHERE (@id IS NULL OR d.delivery_id=@id) ORDER BY d.delivery_date DESC,d.delivery_id DESC";
                case InventoryRecordType.ReleasedItems:
                    return @"SELECT h.issuance_id AS [_id], h.issuance_date AS [Date], h.issuance_number AS [Issuance Number],
                        r.requisition_no AS [RF Number], requestor.full_name AS [Requestor], dep.department_name AS [Department],
                        u.full_name AS [Issued By], totals.line_count AS [Item Lines], h.status AS [Status], h.remarks AS [Remarks]
                        FROM dbo.inventory_issuances h JOIN dbo.requisitions r ON r.requisition_id=h.requisition_id
                        JOIN dbo.users requestor ON requestor.user_id=r.requestor_id
                        JOIN dbo.departments dep ON dep.department_id=r.department_id
                        JOIN dbo.users u ON u.user_id=h.issued_by
                        OUTER APPLY (SELECT COUNT(*) AS line_count FROM dbo.inventory_issuance_details hd WHERE hd.issuance_id=h.issuance_id) totals
                        WHERE (@id IS NULL OR h.issuance_id=@id) ORDER BY h.issuance_date DESC,h.issuance_id DESC";
                case InventoryRecordType.ReplenishmentRequests:
                    return @"SELECT pr.purchase_request_id AS [_id], pr.request_date AS [Date], pr.replenishment_no AS [RQ Number],
                        pr.pr_number AS [PR Number], u.full_name AS [Requested By], pr.approval_status AS [Status],
                        pr.requested_by AS [_requested_by], pr.approval_date AS [_reviewed_on],
                        CAST(CASE WHEN pr.approval_status='Pending' AND pr.approval_date IS NULL
                            AND NOT EXISTS(SELECT 1 FROM dbo.purchase_orders p WHERE p.purchase_request_id=pr.purchase_request_id AND p.status<>'Cancelled')
                            AND NOT EXISTS(SELECT 1 FROM dbo.supplier_quotations q WHERE q.purchase_request_id=pr.purchase_request_id)
                            AND NOT EXISTS(SELECT 1 FROM dbo.purchase_request_details d WHERE d.purchase_request_id=pr.purchase_request_id AND d.estimated_unit_price<>0)
                            THEN 1 ELSE 0 END AS BIT) AS [_can_edit_pending],
                        pr.budget_status AS [Budget Status], pr.total_amount AS [Total Amount],
                        latest.po_number AS [Latest PO], latest.status AS [Latest PO Status],
                        pr.source_remarks AS [Request Remarks], pr.review_remarks AS [Review Remarks]
                        FROM dbo.purchase_requests pr JOIN dbo.users u ON u.user_id=pr.requested_by
                        OUTER APPLY (SELECT TOP(1) po.po_number,po.status FROM dbo.purchase_orders po
                          WHERE po.purchase_request_id=pr.purchase_request_id
                          ORDER BY CASE WHEN po.status='Cancelled' THEN 1 ELSE 0 END,po.purchase_order_id DESC) latest
                        WHERE pr.source_type='Replenishment' AND (@id IS NULL OR pr.purchase_request_id=@id)
                        ORDER BY pr.request_date DESC,pr.purchase_request_id DESC";
                default: throw new ArgumentOutOfRangeException("type");
            }
        }
        internal DataTable ItemReplenishmentRequests(int? itemId = null)
        {
            return Query(@"SELECT pr.purchase_request_id AS [_id],pd.item_id AS [_item_id],
                pr.replenishment_no AS [RQ Number],pr.pr_number AS [PR Number],pr.request_date AS [Submitted],
                pd.quantity AS [Requested Quantity],COALESCE(pd.unit_at_submission,i.unit_of_measure) AS [Unit],
                CASE WHEN pr.approval_status<>'Approved' THEN pr.approval_status
                     WHEN COALESCE(orders.ordered,0)=0 THEN 'Approved'
                     WHEN orders.accepted>=orders.ordered THEN 'Received'
                     WHEN orders.accepted>0 THEN 'Partially received' ELSE 'On order' END AS [Status],
                pd.available_at_submission AS [Available at Submission],
                pd.reorder_point_at_submission AS [Reorder Point at Submission],
                CASE WHEN pd.available_at_submission IS NULL OR pd.reorder_point_at_submission IS NULL
                     THEN 'Stock level at submission unavailable'
                     WHEN pd.available_at_submission<=0 THEN 'Out of stock'
                     ELSE 'Low stock' END AS [Stock at Submission],
                u.full_name AS [Requested By]
                FROM dbo.purchase_requests pr JOIN dbo.purchase_request_details pd
                    ON pd.purchase_request_id=pr.purchase_request_id
                JOIN dbo.items i ON i.item_id=pd.item_id JOIN dbo.users u ON u.user_id=pr.requested_by
                OUTER APPLY (SELECT SUM(CONVERT(BIGINT,pod.quantity_ordered)) AS ordered,
                    SUM(COALESCE(receipts.accepted,0)) AS accepted
                    FROM dbo.purchase_orders po JOIN dbo.purchase_order_details pod ON pod.purchase_order_id=po.purchase_order_id
                    OUTER APPLY (SELECT SUM(CONVERT(BIGINT,dd.quantity_accepted)) AS accepted
                        FROM dbo.delivery_details dd WHERE dd.po_detail_id=pod.po_detail_id) receipts
                    WHERE po.purchase_request_id=pr.purchase_request_id AND pod.pr_detail_id=pd.pr_detail_id
                        AND po.status<>'Cancelled') orders
                WHERE pr.source_type='Replenishment' AND (@id IS NULL OR pd.item_id=@id)
                ORDER BY pr.request_date DESC,pr.purchase_request_id DESC",itemId);
        }
        internal DataTable ActiveReplenishmentRequests()
        {
            return Query(@"SELECT purchase_request_id AS [_id],item_id AS [_item_id],item_name AS [Item],
                replenishment_no AS [RQ Number],request_status AS [Status],outstanding_quantity AS [Outstanding],
                unit_of_measure AS [Unit] FROM dbo.fn_active_replenishment_requests()
                ORDER BY item_name,purchase_request_id DESC");
        }

        internal DataTable RevisionItems(int id)
        {
            return Query(@"SELECT pd.item_id AS [_item_id],i.item_name AS [Item],i.unit_of_measure AS [Unit],
                pd.quantity AS [Quantity],COALESCE(s.available_qty,0) AS [Available]
                FROM dbo.purchase_request_details pd JOIN dbo.items i ON i.item_id=pd.item_id
                LEFT JOIN dbo.v_item_stock s ON s.item_id=i.item_id
                WHERE pd.purchase_request_id=@id ORDER BY pd.pr_detail_id", id);
        }
        internal DataTable RevisionHistory(int id)
        {
            return Query(@"IF OBJECT_ID('dbo.replenishment_revision_history','U') IS NOT NULL
                SELECT h.revised_at AS [Resubmitted On (UTC)],u.full_name AS [Resubmitted By],
                    h.return_remarks AS [Purchasing Remarks],h.previous_request_remarks AS [Previous Reason / Remarks],
                    h.revised_request_remarks AS [Revised Reason / Remarks],
                    h.previous_lines AS [Previous Quantities],h.revised_lines AS [Revised Quantities]
                FROM dbo.replenishment_revision_history h JOIN dbo.users u ON u.user_id=h.revised_by
                WHERE h.purchase_request_id=@id ORDER BY h.revision_id DESC",id);
        }
        internal InventoryRecordDetails Details(InventoryRecordType type, int id)
        {
            var result = new InventoryRecordDetails { Header = Query(ListSql(type), id), References = new DataTable() };
            if (result.Header.Rows.Count == 0) throw new InvalidOperationException("This record no longer exists. Refresh the list.");
            switch (type)
            {
                case InventoryRecordType.ReceivedItems:
                    result.Title = "Received Items";
                    result.Lines = Query(@"SELECT i.item_name AS [Item],i.item_code AS [Code],i.unit_of_measure AS [Unit],
                        pd.quantity_ordered AS [Ordered],dd.quantity_received AS [Received],dd.quantity_damaged AS [Damaged],
                        dd.quantity_accepted AS [Accepted],dd.quantity_short AS [Short],dd.condition_status AS [Condition],dd.remarks AS [Remarks]
                        FROM dbo.delivery_details dd JOIN dbo.purchase_order_details pd ON pd.po_detail_id=dd.po_detail_id
                        JOIN dbo.items i ON i.item_id=pd.item_id WHERE dd.delivery_id=@id ORDER BY dd.delivery_detail_id",id);
                    break;
                case InventoryRecordType.ReleasedItems:
                    result.Title = "Issuance Slip";
                    result.Lines = Query(@"SELECT i.item_name AS [Item],i.item_code AS [Code],hd.quantity_issued AS [Quantity Issued],i.unit_of_measure AS [Unit]
                        FROM dbo.inventory_issuance_details hd JOIN dbo.items i ON i.item_id=hd.item_id
                        WHERE hd.issuance_id=@id ORDER BY hd.issuance_detail_id",id);
                    result.References = Query(@"SELECT pr.pr_number AS [PR Number],po.po_number AS [PO Number],po.status AS [PO Status],
                        d.rm_number AS [Receiving Memo],d.dr_number AS [Supplier DR],d.delivery_date AS [Received On]
                        FROM dbo.inventory_issuances h JOIN dbo.purchase_requests pr ON pr.requisition_id=h.requisition_id
                        LEFT JOIN dbo.purchase_orders po ON po.purchase_request_id=pr.purchase_request_id
                        LEFT JOIN dbo.deliveries d ON d.purchase_order_id=po.purchase_order_id WHERE h.issuance_id=@id
                        ORDER BY pr.purchase_request_id,po.purchase_order_id,d.delivery_id",id);
                    break;
                case InventoryRecordType.ReplenishmentRequests:
                    result.Title = "Replenishment Request";
                    result.Lines = Query(@"SELECT i.item_id AS [_item_id],i.item_name AS [Item],i.item_code AS [Code],pd.quantity AS [Requested Quantity],
                        COALESCE(pd.unit_at_submission,i.unit_of_measure) AS [Unit],
                        pd.available_at_submission AS [Available at Submission],
                        pd.reorder_point_at_submission AS [Reorder Point at Submission],
                        CASE WHEN pd.available_at_submission IS NULL OR pd.reorder_point_at_submission IS NULL
                             THEN 'Unavailable' WHEN pd.available_at_submission<=0 THEN 'Out of stock'
                             WHEN pd.available_at_submission<=pd.reorder_point_at_submission THEN 'Low stock'
                             ELSE 'In stock' END AS [Stock at Submission]
                        FROM dbo.purchase_request_details pd JOIN dbo.items i ON i.item_id=pd.item_id
                        WHERE pd.purchase_request_id=@id ORDER BY pd.pr_detail_id",id);
                    result.References = Query(@"SELECT po.po_number AS [PO Number],po.status AS [PO Status],s.supplier_name AS [Supplier],po.po_date AS [Order Date],
                        d.rm_number AS [Receiving Memo],d.dr_number AS [Supplier DR],d.delivery_date AS [Received On],d.delivery_status AS [Delivery Status]
                        FROM dbo.purchase_orders po JOIN dbo.suppliers s ON s.supplier_id=po.supplier_id
                        LEFT JOIN dbo.deliveries d ON d.purchase_order_id=po.purchase_order_id
                        WHERE po.purchase_request_id=@id ORDER BY po.purchase_order_id,d.delivery_id",id);
                    break;
                default:
                    result.Title = type == InventoryRecordType.StockAdjustments ? "Stock Adjustment" : "Stock Movement";
                    result.Lines = new DataTable();
                    foreach (var column in new[] { "Item", "Activity", "Previous Balance", "Change", "Balance", "Unit" })
                        result.Lines.Columns.Add(column, result.Header.Columns[column].DataType);
                    var movement = result.Header.Rows[0];
                    result.Lines.Rows.Add(movement["Item"], movement["Activity"], movement["Previous Balance"], movement["Change"], movement["Balance"], movement["Unit"]);
                    if (type == InventoryRecordType.AllMovements && Convert.ToString(movement["Activity"]) != "Adjusted")
                        result.References = result.Header.DefaultView.ToTable(false, "Reference", "Source Reference", "PR Number", "PO Number");
                    break;
            }
            return result;
        }
    }
}
