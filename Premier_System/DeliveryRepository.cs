using System;
using System.Data;
using System.Data.SqlClient;

namespace Premier_System
{
    internal sealed class DeliveryRepository
    {
        private readonly string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["PremierDB"].ConnectionString;
        private static SqlParameter P(string n, SqlDbType t, object v, int size = 0)
        { var p = size > 0 ? new SqlParameter(n, t, size) : new SqlParameter(n, t); p.Value = v ?? DBNull.Value; return p; }
        private DataTable Query(string name, params SqlParameter[] parameters)
        {
            using (var c = new SqlConnection(connectionString)) using (var cmd = new SqlCommand(name, c) { CommandType = CommandType.StoredProcedure })
            using (var a = new SqlDataAdapter(cmd)) { cmd.Parameters.AddRange(parameters); var t = new DataTable(); a.Fill(t); return t; }
        }
        private DataTable TextQuery(string sql, params SqlParameter[] parameters)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(sql, connection))
            using (var adapter = new SqlDataAdapter(command))
            {
                command.CommandTimeout = 15;
                command.Parameters.AddRange(parameters);
                var table = new DataTable(); adapter.Fill(table); return table;
            }
        }
        public DataTable ReplacementCandidates()
        {
            return TextQuery(@"SELECT dd.delivery_detail_id,d.delivery_id,d.rm_number,po.po_number,po.status AS purchase_order_status,s.supplier_name,
              i.item_name,i.unit_of_measure,dd.quantity_damaged,dd.quantity_short,
              eligible.request_type,eligible.eligible_quantity,covered.quantity AS already_requested,delivered.quantity AS already_delivered,
              CASE WHEN po.status NOT IN('Open','Partially Delivered')
                         OR eligible.eligible_quantity-covered.quantity<=0 OR stock.remaining-claims.quantity<=0 THEN 0
                   WHEN eligible.eligible_quantity-covered.quantity<stock.remaining-claims.quantity THEN eligible.eligible_quantity-covered.quantity
                   ELSE stock.remaining-claims.quantity END AS requestable
              FROM dbo.delivery_details dd JOIN dbo.deliveries d ON d.delivery_id=dd.delivery_id
              JOIN dbo.purchase_orders po ON po.purchase_order_id=d.purchase_order_id
              JOIN dbo.purchase_order_details pd ON pd.po_detail_id=dd.po_detail_id
              JOIN dbo.items i ON i.item_id=pd.item_id JOIN dbo.suppliers s ON s.supplier_id=po.supplier_id
              CROSS APPLY (VALUES ('Replacement',dd.quantity_damaged),('Shortage',dd.quantity_short)) eligible(request_type,eligible_quantity)
              OUTER APPLY(SELECT COALESCE(SUM(CONVERT(BIGINT,CASE WHEN r.status='Cancelled' THEN r.received_quantity ELSE r.replacement_quantity END)),0) AS quantity
                FROM dbo.delivery_replacements r WHERE r.delivery_detail_id=dd.delivery_detail_id AND r.request_type=eligible.request_type) covered
              OUTER APPLY(SELECT COALESCE(SUM(CONVERT(BIGINT,r.received_quantity)),0) AS quantity
                FROM dbo.delivery_replacements r WHERE r.delivery_detail_id=dd.delivery_detail_id AND r.request_type=eligible.request_type) delivered
              OUTER APPLY(SELECT pd.quantity_ordered-COALESCE(SUM(CONVERT(BIGINT,quantity_accepted)),0) AS remaining FROM dbo.delivery_details WHERE po_detail_id=dd.po_detail_id) stock
              OUTER APPLY(SELECT COALESCE(SUM(CONVERT(BIGINT,r.replacement_quantity-r.received_quantity)),0) AS quantity FROM dbo.delivery_replacements r
                JOIN dbo.delivery_details origin ON origin.delivery_detail_id=r.delivery_detail_id
                WHERE origin.po_detail_id=dd.po_detail_id AND r.status IN('Requested','Partially Received')) claims
              WHERE eligible.eligible_quantity>0
              ORDER BY d.delivery_date DESC,i.item_name,eligible.request_type");
        }
        private const string FollowupSql = @"SELECT r.replacement_id AS [_id],d.delivery_id AS [_delivery_id],dd.po_detail_id AS [_po_detail_id],
            po.purchase_order_id AS [_po_id],d.rm_number AS [Receiving Memo],po.po_number AS [PO Number],s.supplier_name AS [Supplier],
            i.item_name AS [Item],i.unit_of_measure AS [Unit],r.request_type AS [Type],r.replacement_quantity AS [Requested],
            r.received_quantity AS [Accepted],r.replacement_quantity-r.received_quantity AS [Remaining],
            CASE WHEN r.status='Fulfilled' THEN 'Completed' ELSE r.status END AS [Status],r.request_date AS [Request Date],r.remarks AS [Remarks],
            r.cancellation_remarks AS [Cancellation Reason],r.cancelled_at AS [Cancelled On],canceluser.full_name AS [Cancelled By],
            CASE WHEN po.status IN('Open','Partially Delivered') AND r.status IN('Requested','Partially Received') THEN
                CASE WHEN r.replacement_quantity-r.received_quantity<stock.remaining THEN r.replacement_quantity-r.received_quantity ELSE stock.remaining END ELSE 0 END AS [_max_receivable]
            FROM dbo.delivery_replacements r JOIN dbo.delivery_details dd ON dd.delivery_detail_id=r.delivery_detail_id
            JOIN dbo.deliveries d ON d.delivery_id=dd.delivery_id JOIN dbo.purchase_orders po ON po.purchase_order_id=d.purchase_order_id
            JOIN dbo.purchase_order_details pd ON pd.po_detail_id=dd.po_detail_id JOIN dbo.items i ON i.item_id=pd.item_id
            JOIN dbo.suppliers s ON s.supplier_id=r.supplier_id LEFT JOIN dbo.users canceluser ON canceluser.user_id=r.cancelled_by
            OUTER APPLY(SELECT pd.quantity_ordered-COALESCE(SUM(CONVERT(BIGINT,quantity_accepted)),0) AS remaining FROM dbo.delivery_details WHERE po_detail_id=dd.po_detail_id) stock";
        public DataTable Followups() { return TextQuery(FollowupSql + " ORDER BY r.request_date DESC,r.replacement_id DESC"); }
        public DataRow Followup(int id)
        {
            var table = TextQuery(FollowupSql + " WHERE r.replacement_id=@id", P("@id",SqlDbType.Int,id));
            if (table.Rows.Count == 0) throw new InvalidOperationException("Follow-up request not found.");
            return table.Rows[0];
        }
        public DataTable FollowupReceipts(int id)
        {
            return TextQuery(@"SELECT d.delivery_date AS [Date],d.rm_number AS [Receiving Memo],d.dr_number AS [Supplier DR],
                dd.quantity_received AS [Received],dd.quantity_damaged AS [Damaged],f.accepted_quantity AS [Accepted for Request]
                FROM dbo.delivery_followup_receipts f JOIN dbo.delivery_details dd ON dd.delivery_detail_id=f.delivery_detail_id
                JOIN dbo.deliveries d ON d.delivery_id=dd.delivery_id WHERE f.replacement_id=@id ORDER BY d.delivery_date,d.delivery_id",
                P("@id",SqlDbType.Int,id));
        }
        public void CancelFollowup(int id, string reason)
        {
            UserSession.Require(UserSession.CanManageStock);
            if (UserSession.Current == null) throw new InvalidOperationException("Please sign in again.");
            Query("usp_delivery_followup_cancel",P("@replacement_id",SqlDbType.Int,id),P("@cancelled_by",SqlDbType.Int,UserSession.Current.UserId),P("@remarks",SqlDbType.VarChar,reason,255));
        }
        public DataTable Orders()
        {
            var orders = Query("usp_purchase_orders_get", P("@purchase_order_id", SqlDbType.Int, DBNull.Value),
                P("@supplier_id", SqlDbType.Int, DBNull.Value), P("@status", SqlDbType.VarChar, DBNull.Value, 30));
            orders.DefaultView.RowFilter = "status IN ('Open', 'Partially Delivered')";
            return orders.DefaultView.ToTable();
        }
        public DataTable ReceivingLines(int id)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(@"SELECT pd.*, i.item_name, i.item_code, i.unit_of_measure,
                COALESCE(t.accepted,0) AS previously_accepted,
                CASE WHEN pd.quantity_ordered > COALESCE(t.accepted,0)
                     THEN pd.quantity_ordered - COALESCE(t.accepted,0) ELSE 0 END AS remaining_to_receive
                FROM dbo.purchase_order_details pd JOIN dbo.items i ON i.item_id=pd.item_id
                OUTER APPLY (SELECT SUM(CONVERT(BIGINT,dd.quantity_accepted)) AS accepted FROM dbo.delivery_details dd
                             WHERE dd.po_detail_id=pd.po_detail_id) t
                WHERE pd.purchase_order_id=@po ORDER BY pd.po_detail_id", connection))
            using (var adapter = new SqlDataAdapter(command))
            {
                command.Parameters.Add("@po", SqlDbType.Int).Value = id;
                command.CommandTimeout = 15;
                var lines = new DataTable(); adapter.Fill(lines); return lines;
            }
        }
        public DataTable OrderLines(int id) { return Query("usp_purchase_order_details_get",P("@purchase_order_id",SqlDbType.Int,id)); }
        public DataTable Deliveries() { return Query("usp_deliveries_get",P("@delivery_id",SqlDbType.Int,DBNull.Value),P("@purchase_order_id",SqlDbType.Int,DBNull.Value)); }
        public DataTable DeliveryLines(int id) { return Query("usp_delivery_details_get",P("@delivery_id",SqlDbType.Int,id)); }
        public DataTable Replacements() { return Query("usp_delivery_replacements_get",P("@replacement_id",SqlDbType.Int,DBNull.Value),P("@delivery_detail_id",SqlDbType.Int,DBNull.Value),P("@status",SqlDbType.VarChar,DBNull.Value,30)); }
        public DataTable DeliveryDetailsForReplacement() { using(var c=new SqlConnection(connectionString)) using(var a=new SqlDataAdapter("SELECT dd.delivery_detail_id, CONCAT('Delivery ',dd.delivery_id,' / PO line ',dd.po_detail_id,' / damaged ',dd.quantity_damaged,' / short ',dd.quantity_short) AS label FROM delivery_details dd",c)){var t=new DataTable();a.Fill(t);return t;} }
        public DataTable Receive(int po, string dr, int user, string remarks, DataTable lines, int? followupId = null)
        {
            UserSession.Require(UserSession.CanManageStock && user == UserSession.Current.UserId);
            using (var c = new SqlConnection(connectionString)) {
                c.Open();
                using (var settings = new SqlCommand("SET QUOTED_IDENTIFIER ON; SET ANSI_NULLS ON; SET ANSI_PADDING ON; SET ANSI_WARNINGS ON; SET ARITHABORT ON; SET CONCAT_NULL_YIELDS_NULL ON; SET NUMERIC_ROUNDABORT OFF;", c)) settings.ExecuteNonQuery();
                using (var cmd = new SqlCommand("usp_delivery_receive_linq",c) { CommandType=CommandType.StoredProcedure })
                using (var a = new SqlDataAdapter(cmd)) {
                var xml = new System.Text.StringBuilder("<lines>");
                foreach(DataRow r in lines.Rows) xml.Append("<line><po_detail_id>").Append(r["po_detail_id"]).Append("</po_detail_id><quantity_received>").Append(r["quantity_received"]).Append("</quantity_received><quantity_damaged>").Append(r["quantity_damaged"]).Append("</quantity_damaged><condition_status>").Append(System.Security.SecurityElement.Escape(Convert.ToString(r["condition_status"]))).Append("</condition_status><remarks>").Append(System.Security.SecurityElement.Escape(Convert.ToString(r["remarks"]))).Append("</remarks></line>");
                xml.Append("</lines>"); cmd.Parameters.Add(P("@purchase_order_id",SqlDbType.Int,po)); cmd.Parameters.Add(P("@dr_number",SqlDbType.VarChar,String.IsNullOrWhiteSpace(dr) ? null : dr.Trim(),50)); cmd.Parameters.Add(P("@received_by",SqlDbType.Int,user)); cmd.Parameters.Add(P("@lines_xml",SqlDbType.NVarChar,xml.ToString())); cmd.Parameters.Add(P("@remarks",SqlDbType.VarChar,remarks,255));
                if (followupId.HasValue) cmd.Parameters.Add(P("@followup_id",SqlDbType.Int,followupId.Value));
                var t=new DataTable(); a.Fill(t); return t;
                }
            }
        }
        public void Request(int detail,int qty,string remarks)
        { Request(detail, "Replacement", qty, remarks); }
        public void Request(int detail, string requestType, int qty, string remarks)
        { UserSession.Require(UserSession.CanManageStock); using(var c=new SqlConnection(connectionString)) using(var cmd=new SqlCommand("usp_delivery_request_resupply",c){CommandType=CommandType.StoredProcedure}) { cmd.Parameters.Add(P("@delivery_detail_id",SqlDbType.Int,detail));cmd.Parameters.Add(P("@request_type",SqlDbType.VarChar,requestType,20));cmd.Parameters.Add(P("@quantity",SqlDbType.Int,qty));cmd.Parameters.Add(P("@requested_by",SqlDbType.Int,UserSession.Current.UserId));cmd.Parameters.Add(P("@remarks",SqlDbType.VarChar,remarks,255));c.Open();cmd.ExecuteScalar(); } }
    }
}
