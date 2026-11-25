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
        public DataTable Receive(int po, string dr, int user, string remarks, DataTable lines)
        {
            using (var c = new SqlConnection(connectionString)) {
                c.Open();
                using (var settings = new SqlCommand("SET QUOTED_IDENTIFIER ON; SET ANSI_NULLS ON; SET ANSI_PADDING ON; SET ANSI_WARNINGS ON; SET ARITHABORT ON; SET CONCAT_NULL_YIELDS_NULL ON; SET NUMERIC_ROUNDABORT OFF;", c)) settings.ExecuteNonQuery();
                using (var cmd = new SqlCommand("usp_delivery_receive_linq",c) { CommandType=CommandType.StoredProcedure })
                using (var a = new SqlDataAdapter(cmd)) {
                var xml = new System.Text.StringBuilder("<lines>");
                foreach(DataRow r in lines.Rows) xml.Append("<line><po_detail_id>").Append(r["po_detail_id"]).Append("</po_detail_id><quantity_received>").Append(r["quantity_received"]).Append("</quantity_received><quantity_damaged>").Append(r["quantity_damaged"]).Append("</quantity_damaged><condition_status>").Append(System.Security.SecurityElement.Escape(Convert.ToString(r["condition_status"]))).Append("</condition_status><remarks>").Append(System.Security.SecurityElement.Escape(Convert.ToString(r["remarks"]))).Append("</remarks></line>");
                xml.Append("</lines>"); cmd.Parameters.Add(P("@purchase_order_id",SqlDbType.Int,po)); cmd.Parameters.Add(P("@dr_number",SqlDbType.VarChar,dr,50)); cmd.Parameters.Add(P("@received_by",SqlDbType.Int,user)); cmd.Parameters.Add(P("@lines_xml",SqlDbType.NVarChar,xml.ToString())); cmd.Parameters.Add(P("@remarks",SqlDbType.VarChar,remarks,255));
                var t=new DataTable(); a.Fill(t); return t;
                }
            }
        }
        public void Request(int detail,int qty,string remarks)
        { using(var c=new SqlConnection(connectionString)) using(var cmd=new SqlCommand("usp_delivery_request_resupply",c){CommandType=CommandType.StoredProcedure}) { cmd.Parameters.Add(P("@delivery_detail_id",SqlDbType.Int,detail));cmd.Parameters.Add(P("@request_type",SqlDbType.VarChar,"Replacement",20));cmd.Parameters.Add(P("@quantity",SqlDbType.Int,qty));cmd.Parameters.Add(P("@requested_by",SqlDbType.Int,UserSession.Current.UserId));cmd.Parameters.Add(P("@remarks",SqlDbType.VarChar,remarks,255));c.Open();cmd.ExecuteScalar(); } }
    }
}
