using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Premier_System
{
    internal sealed class ApprovedPurchaseRequest
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public string RequisitionNumber { get; set; }
        public decimal TotalAmount { get; set; }
        public override string ToString() { return Number + " - " + RequisitionNumber; }
    }

    internal sealed class PurchaseOrderSource
    {
        public int? SupplierId { get; set; }
        public int? QuotationId { get; set; }
        public string Label { get; set; }
        public override string ToString() { return Label; }
    }

    internal sealed class PurchaseOrderRepository
    {
        private readonly string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["PremierDB"].ConnectionString;

        private SqlConnection Open()
        {
            var connection = new SqlConnection(connectionString);
            connection.Open();
            return connection;
        }

        private DataTable Query(string procedure, params SqlParameter[] parameters)
        {
            using (var connection = Open())
            using (var command = new SqlCommand(procedure, connection) { CommandType = CommandType.StoredProcedure })
            using (var adapter = new SqlDataAdapter(command))
            {
                if (parameters != null) command.Parameters.AddRange(parameters);
                var result = new DataTable();
                adapter.Fill(result);
                return result;
            }
        }

        private static SqlParameter P(string name, SqlDbType type, object value, int size = 0)
        {
            var parameter = size > 0 ? new SqlParameter(name, type, size) : new SqlParameter(name, type);
            parameter.Value = value ?? DBNull.Value;
            return parameter;
        }

        public List<ApprovedPurchaseRequest> GetAvailablePurchaseRequests()
        {
            var requests = Query("usp_purchase_requests_get", P("@purchase_request_id", SqlDbType.Int, DBNull.Value),
                P("@requisition_id", SqlDbType.Int, DBNull.Value), P("@approval_status", SqlDbType.VarChar, "Approved", 30));
            var orders = Query("usp_purchase_orders_get", P("@purchase_order_id", SqlDbType.Int, DBNull.Value),
                P("@supplier_id", SqlDbType.Int, DBNull.Value), P("@status", SqlDbType.VarChar, DBNull.Value, 30));
            var orderedRequestIds = new HashSet<int>();
            foreach (DataRow order in orders.Rows)
                if (!String.Equals(Convert.ToString(order["status"]), "Cancelled", StringComparison.OrdinalIgnoreCase))
                    orderedRequestIds.Add(Convert.ToInt32(order["purchase_request_id"]));

            return requests.AsEnumerable()
                .Where(row => !orderedRequestIds.Contains(Convert.ToInt32(row["purchase_request_id"])))
                .Select(row => new ApprovedPurchaseRequest
                {
                    Id = Convert.ToInt32(row["purchase_request_id"]),
                    Number = Convert.ToString(row["pr_number"]),
                    RequisitionNumber = PurchaseRequestRepository.GetSourceReference(row),
                    TotalAmount = Convert.ToDecimal(row["total_amount"])
                }).ToList();
        }

        public DataTable GetRequestLines(int purchaseRequestId)
        {
            return Query("usp_purchase_request_details_get", P("@purchase_request_id", SqlDbType.Int, purchaseRequestId));
        }

        public List<PurchaseOrderSource> GetOrderSources(int purchaseRequestId)
        {
            var sources = new List<PurchaseOrderSource>();
            var suppliers = Query("usp_suppliers_get", P("@supplier_id", SqlDbType.Int, DBNull.Value),
                P("@active_only", SqlDbType.Bit, true));
            foreach (DataRow supplier in suppliers.Rows)
                sources.Add(new PurchaseOrderSource
                {
                    SupplierId = Convert.ToInt32(supplier["supplier_id"]),
                    Label = "Supplier: " + Convert.ToString(supplier["supplier_name"]) + " (PR estimated prices)"
                });

            var quotations = Query("usp_supplier_quotations_get", P("@quotation_id", SqlDbType.Int, DBNull.Value),
                P("@purchase_request_id", SqlDbType.Int, purchaseRequestId), P("@supplier_id", SqlDbType.Int, DBNull.Value));
            foreach (DataRow quotation in quotations.Rows)
            {
                var status = Convert.ToString(quotation["status"]);
                var validUntil = Convert.ToDateTime(quotation["valid_until"]);
                if ((status != "Received" && status != "Selected") || validUntil.Date < DateTime.Today) continue;
                sources.Add(new PurchaseOrderSource
                {
                    QuotationId = Convert.ToInt32(quotation["quotation_id"]),
                    Label = "Quotation " + Convert.ToString(quotation["quotation_number"]) + " - " +
                        Convert.ToString(quotation["supplier_name"]) + " (" + validUntil.ToShortDateString() + ")"
                });
            }
            return sources;
        }

        public DataTable GetQuotationLines(int quotationId)
        {
            return Query("usp_supplier_quotation_details_get", P("@quotation_id", SqlDbType.Int, quotationId));
        }

        public DataTable CreatePurchaseOrder(int purchaseRequestId, PurchaseOrderSource source, DateTime? expectedDeliveryDate)
        {
            UserSession.Require(UserSession.CanPurchase);
            if (source == null) throw new InvalidOperationException("Choose a supplier or a valid supplier quotation.");
            using (var connection = Open())
            using (var command = new SqlCommand("usp_purchase_order_create", connection) { CommandType = CommandType.StoredProcedure })
            using (var adapter = new SqlDataAdapter(command))
            {
                command.Parameters.Add(P("@purchase_request_id", SqlDbType.Int, purchaseRequestId));
                command.Parameters.Add(P("@supplier_id", SqlDbType.Int, source.SupplierId));
                command.Parameters.Add(P("@quotation_id", SqlDbType.Int, source.QuotationId));
                command.Parameters.Add(P("@expected_delivery_date", SqlDbType.Date, expectedDeliveryDate));
                command.Parameters.Add(P("@approved_by", SqlDbType.Int, UserSession.Current == null ? 0 : UserSession.Current.UserId));
                var result = new DataTable();
                adapter.Fill(result);
                return result;
            }
        }

        public DataTable GetPurchaseOrders()
        {
            var orders = Query("usp_purchase_orders_get", P("@purchase_order_id", SqlDbType.Int, DBNull.Value),
                P("@supplier_id", SqlDbType.Int, DBNull.Value), P("@status", SqlDbType.VarChar, DBNull.Value, 30));
            var requests = Query("usp_purchase_requests_get", P("@purchase_request_id", SqlDbType.Int, DBNull.Value),
                P("@requisition_id", SqlDbType.Int, DBNull.Value), P("@approval_status", SqlDbType.VarChar, DBNull.Value, 30));
            var requestNumbers = requests.AsEnumerable().ToDictionary(
                row => Convert.ToInt32(row["purchase_request_id"]), row => Convert.ToString(row["pr_number"]));
            if (!orders.Columns.Contains("pr_number")) orders.Columns.Add("pr_number", typeof(string));
            foreach (DataRow order in orders.Rows)
            {
                var requestId = Convert.ToInt32(order["purchase_request_id"]);
                order["pr_number"] = requestNumbers.ContainsKey(requestId) ? requestNumbers[requestId] : String.Empty;
            }
            return orders;
        }

        public DataRow GetPurchaseOrder(int purchaseOrderId)
        {
            var table = Query("usp_purchase_orders_get",
                P("@purchase_order_id", SqlDbType.Int, purchaseOrderId),
                P("@supplier_id", SqlDbType.Int, DBNull.Value),
                P("@status", SqlDbType.VarChar, DBNull.Value, 30));
            if (table.Rows.Count == 0) return null;
            var order = table.Rows[0];
            var requests = Query("usp_purchase_requests_get",
                P("@purchase_request_id", SqlDbType.Int, Convert.ToInt32(order["purchase_request_id"])),
                P("@requisition_id", SqlDbType.Int, DBNull.Value),
                P("@approval_status", SqlDbType.VarChar, DBNull.Value, 30));
            if (!table.Columns.Contains("pr_number")) table.Columns.Add("pr_number", typeof(string));
            order["pr_number"] = requests.Rows.Count > 0 ? requests.Rows[0]["pr_number"] : String.Empty;
            return order;
        }

        public DataTable GetPurchaseOrderDetails(int purchaseOrderId)
        {
            return Query("usp_purchase_order_details_get", P("@purchase_order_id", SqlDbType.Int, purchaseOrderId));
        }

        public void UpdateExpectedDeliveryDate(int purchaseOrderId, DateTime? date)
        {
            UserSession.Require(UserSession.CanPurchase);
            using (var connection = Open())
            using (var command = new SqlCommand("UPDATE purchase_orders SET expected_delivery_date = @date WHERE purchase_order_id = @id AND status = 'Open'", connection))
            {
                command.Parameters.Add(P("@id", SqlDbType.Int, purchaseOrderId));
                command.Parameters.Add(P("@date", SqlDbType.Date, date));
                command.ExecuteNonQuery();
            }
        }

        public void CancelPurchaseOrder(int purchaseOrderId)
        {
            UserSession.Require(UserSession.CanPurchase);
            using (var connection = Open())
            using (var command = new SqlCommand("usp_purchase_order_cancel", connection) { CommandType = CommandType.StoredProcedure })
            {
                command.Parameters.Add(P("@purchase_order_id", SqlDbType.Int, purchaseOrderId));
                command.Parameters.Add(P("@user_id", SqlDbType.Int, UserSession.Current == null ? 7 : UserSession.Current.UserId));
                command.ExecuteNonQuery();
            }
        }

        public void DeletePurchaseOrder(int purchaseOrderId)
        {
            UserSession.Require(UserSession.CanPurchase);
            using (var connection = Open())
            using (var transaction = connection.BeginTransaction())
            {
                try
                {
                    using (var check = new SqlCommand("SELECT COUNT(*) FROM deliveries WHERE purchase_order_id = @id", connection, transaction))
                    {
                        check.Parameters.Add(P("@id", SqlDbType.Int, purchaseOrderId));
                        if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                            throw new InvalidOperationException("Cannot delete this purchase order because deliveries have already been received against it.");
                    }

                    using (var cmd = new SqlCommand("DELETE FROM purchase_order_details WHERE purchase_order_id = @id; DELETE FROM purchase_orders WHERE purchase_order_id = @id;", connection, transaction))
                    {
                        cmd.Parameters.Add(P("@id", SqlDbType.Int, purchaseOrderId));
                        cmd.ExecuteNonQuery();
                    }
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }
}
