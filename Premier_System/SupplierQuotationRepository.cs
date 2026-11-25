using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Premier_System
{
    internal sealed class QuotationPurchaseRequest
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public override string ToString() { return Number; }
    }

    internal sealed class QuotationSupplier
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public override string ToString() { return Name; }
    }

    internal sealed class QuotationLineInput
    {
        public int PurchaseRequestDetailId { get; set; }
        public int ItemId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    internal sealed class SupplierQuotationRepository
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

        public List<QuotationPurchaseRequest> GetApprovedPurchaseRequests()
        {
            return Query("usp_purchase_requests_get", P("@purchase_request_id", SqlDbType.Int, DBNull.Value),
                P("@requisition_id", SqlDbType.Int, DBNull.Value), P("@approval_status", SqlDbType.VarChar, "Approved", 30))
                .AsEnumerable().Select(row => new QuotationPurchaseRequest
                {
                    Id = Convert.ToInt32(row["purchase_request_id"]),
                    Number = Convert.ToString(row["pr_number"])
                }).ToList();
        }

        public List<QuotationSupplier> GetActiveSuppliers()
        {
            return Query("usp_suppliers_get", P("@supplier_id", SqlDbType.Int, DBNull.Value),
                P("@active_only", SqlDbType.Bit, true)).AsEnumerable().Select(row => new QuotationSupplier
                {
                    Id = Convert.ToInt32(row["supplier_id"]),
                    Name = Convert.ToString(row["supplier_name"])
                }).ToList();
        }

        public DataTable GetRequestLines(int purchaseRequestId)
        {
            return Query("usp_purchase_request_details_get", P("@purchase_request_id", SqlDbType.Int, purchaseRequestId));
        }

        public DataTable GetQuotations()
        {
            var quotations = Query("usp_supplier_quotations_get", P("@quotation_id", SqlDbType.Int, DBNull.Value),
                P("@purchase_request_id", SqlDbType.Int, DBNull.Value), P("@supplier_id", SqlDbType.Int, DBNull.Value));
            var requests = Query("usp_purchase_requests_get", P("@purchase_request_id", SqlDbType.Int, DBNull.Value),
                P("@requisition_id", SqlDbType.Int, DBNull.Value), P("@approval_status", SqlDbType.VarChar, DBNull.Value, 30));
            var requestNumbers = requests.AsEnumerable().ToDictionary(
                row => Convert.ToInt32(row["purchase_request_id"]), row => Convert.ToString(row["pr_number"]));
            if (!quotations.Columns.Contains("pr_number")) quotations.Columns.Add("pr_number", typeof(string));
            foreach (DataRow quotation in quotations.Rows)
            {
                var requestId = Convert.ToInt32(quotation["purchase_request_id"]);
                quotation["pr_number"] = requestNumbers.ContainsKey(requestId) ? requestNumbers[requestId] : String.Empty;
            }
            return quotations;
        }

        public void CreateForSuppliers(int purchaseRequestId, IEnumerable<int> supplierIds, string quotationNumber,
            DateTime quotationDate, DateTime validUntil, IEnumerable<QuotationLineInput> lines)
        {
            UserSession.Require(UserSession.CanPurchase);
            var suppliers = (supplierIds ?? Enumerable.Empty<int>()).Distinct().ToList();
            var quoteLines = (lines ?? Enumerable.Empty<QuotationLineInput>()).ToList();
            if (suppliers.Count == 0) throw new InvalidOperationException("Select at least one active supplier.");
            if (quoteLines.Count == 0) throw new InvalidOperationException("The purchase request has no lines to quote.");

            using (var connection = Open())
            using (var transaction = connection.BeginTransaction())
            {
                try
                {
                    foreach (var supplierId in suppliers)
                    {
                        int quotationId;
                        using (var command = new SqlCommand("usp_supplier_quotations_insert", connection, transaction) { CommandType = CommandType.StoredProcedure })
                        using (var adapter = new SqlDataAdapter(command))
                        {
                            command.Parameters.Add(P("@purchase_request_id", SqlDbType.Int, purchaseRequestId));
                            command.Parameters.Add(P("@supplier_id", SqlDbType.Int, supplierId));
                            command.Parameters.Add(P("@quotation_number", SqlDbType.VarChar, quotationNumber, 50));
                            command.Parameters.Add(P("@quotation_date", SqlDbType.Date, quotationDate.Date));
                            command.Parameters.Add(P("@valid_until", SqlDbType.Date, validUntil.Date));
                            var result = new DataTable();
                            adapter.Fill(result);
                            if (result.Rows.Count == 0) throw new InvalidOperationException("The database did not return the new quotation ID.");
                            quotationId = Convert.ToInt32(result.Rows[0]["quotation_id"]);
                        }

                        foreach (var line in quoteLines)
                        {
                            using (var command = new SqlCommand("usp_supplier_quotation_details_insert", connection, transaction) { CommandType = CommandType.StoredProcedure })
                            {
                                command.Parameters.Add(P("@quotation_id", SqlDbType.Int, quotationId));
                                command.Parameters.Add(P("@pr_detail_id", SqlDbType.Int, line.PurchaseRequestDetailId));
                                command.Parameters.Add(P("@item_id", SqlDbType.Int, line.ItemId));
                                command.Parameters.Add(P("@quoted_quantity", SqlDbType.Int, line.Quantity));
                                var price = P("@quoted_unit_price", SqlDbType.Decimal, line.UnitPrice);
                                price.Precision = 12;
                                price.Scale = 2;
                                command.Parameters.Add(price);
                                command.ExecuteNonQuery();
                            }
                        }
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
