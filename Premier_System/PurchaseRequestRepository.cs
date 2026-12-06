using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Premier_System
{
    internal sealed class ApprovedRequisition
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public string Requestor { get; set; }
        public string Status { get; set; }
        public override string ToString() { return Number + " - " + Requestor; }
    }

    internal sealed class PurchaseRequestRepository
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

        public System.Collections.Generic.List<ApprovedRequisition> GetEligibleRequisitions()
        {
            var requisitionRows = Query("usp_requisitions_get");
            var activeRequests = Query("usp_purchase_requests_get", P("@purchase_request_id", SqlDbType.Int, DBNull.Value),
                P("@requisition_id", SqlDbType.Int, DBNull.Value), P("@approval_status", SqlDbType.VarChar, DBNull.Value, 30));
            var linkedRequisitionIds = new System.Collections.Generic.HashSet<int>();
            foreach (DataRow request in activeRequests.Rows)
            {
                var status = Convert.ToString(request["approval_status"]);
                if ((status == "Pending" || status == "Approved") && !request.IsNull("requisition_id"))
                    linkedRequisitionIds.Add(Convert.ToInt32(request["requisition_id"]));
            }

            var eligible = new System.Collections.Generic.List<ApprovedRequisition>();
            foreach (DataRow row in requisitionRows.Rows)
            {
                var id = Convert.ToInt32(row["requisition_id"]);
                var status = Convert.ToString(row["status_name"]);
                if ((String.Equals(status, "Approved", StringComparison.OrdinalIgnoreCase) ||
                     String.Equals(status, "For Procurement", StringComparison.OrdinalIgnoreCase)) &&
                    !linkedRequisitionIds.Contains(id))
                {
                    var hasShortfall = false;
                    foreach (DataRow detail in GetRequisitionDetails(id).Rows)
                    {
                        var approved = detail["approved_qty"] == DBNull.Value ? 0 : Convert.ToInt32(detail["approved_qty"]);
                        var reserved = detail["reserved_qty"] == DBNull.Value ? 0 : Convert.ToInt32(detail["reserved_qty"]);
                        var issued = detail["issued_qty"] == DBNull.Value ? 0 : Convert.ToInt32(detail["issued_qty"]);
                        if (approved > reserved + issued) { hasShortfall = true; break; }
                    }
                    if (hasShortfall)
                        eligible.Add(new ApprovedRequisition
                        {
                            Id = id,
                            Number = Convert.ToString(row["requisition_no"]),
                            Requestor = Convert.ToString(row["requestor_name"]),
                            Status = status
                        });
                }
            }
            return eligible;
        }

        public DataTable GetRequisitionDetails(int requisitionId)
        {
            return Query("usp_requisition_details_get", P("@requisition_id", SqlDbType.Int, requisitionId),
                P("@requisition_detail_id", SqlDbType.Int, DBNull.Value));
        }

        public string CheckStock(int requisitionId)
        {
            using (var connection = Open())
            using (var command = new SqlCommand("usp_requisition_check_stock", connection) { CommandType = CommandType.StoredProcedure })
            {
                command.Parameters.Add(P("@requisition_id", SqlDbType.Int, requisitionId));
                command.Parameters.Add(P("@checked_by", SqlDbType.Int, UserSession.Current == null ? 0 : UserSession.Current.UserId));
                using (var reader = command.ExecuteReader())
                    return reader.Read() ? Convert.ToString(reader["requisition_status"]) : String.Empty;
            }
        }

        public DataTable CreateFromRequisition(int requisitionId, System.Collections.Generic.IDictionary<int, decimal> prices,
            string budgetStatus, string approvalStatus, string reviewRemarks)
        {
            UserSession.Require(UserSession.CanPurchase);
            using (var connection = Open())
            using (var transaction = connection.BeginTransaction())
            {
                try
                {
                    int purchaseRequestId;
                    string number;
                    using (var command = new SqlCommand("usp_purchase_request_prepare", connection, transaction) { CommandType = CommandType.StoredProcedure })
                    using (var adapter = new SqlDataAdapter(command))
                    {
                        command.Parameters.Add(P("@requisition_id", SqlDbType.Int, requisitionId));
                        command.Parameters.Add(P("@requested_by", SqlDbType.Int, UserSession.Current == null ? 0 : UserSession.Current.UserId));
                        var result = new DataTable();
                        adapter.Fill(result);
                        if (result.Rows.Count == 0) throw new InvalidOperationException("The database did not return the new purchase request.");
                        purchaseRequestId = Convert.ToInt32(result.Rows[0]["purchase_request_id"]);
                        number = Convert.ToString(result.Rows[0]["pr_number"]);
                    }

                    var details = new DataTable();
                    using (var command = new SqlCommand("usp_purchase_request_details_get", connection, transaction) { CommandType = CommandType.StoredProcedure })
                    using (var adapter = new SqlDataAdapter(command))
                    {
                        command.Parameters.Add(P("@purchase_request_id", SqlDbType.Int, purchaseRequestId));
                        adapter.Fill(details);
                    }

                    foreach (DataRow detail in details.Rows)
                    {
                        var itemId = Convert.ToInt32(detail["item_id"]);
                        decimal price;
                        if (prices == null || !prices.TryGetValue(itemId, out price)) price = 0m;
                        using (var command = new SqlCommand("usp_purchase_request_details_update", connection, transaction) { CommandType = CommandType.StoredProcedure })
                        {
                            command.Parameters.Add(P("@pr_detail_id", SqlDbType.Int, Convert.ToInt32(detail["pr_detail_id"])));
                            command.Parameters.Add(P("@quantity", SqlDbType.Int, Convert.ToInt32(detail["quantity"])));
                            command.Parameters.Add(P("@estimated_unit_price", SqlDbType.Decimal, price));
                            command.Parameters["@estimated_unit_price"].Precision = 12;
                            command.Parameters["@estimated_unit_price"].Scale = 2;
                            command.ExecuteNonQuery();
                        }
                    }

                    if (prices != null && prices.Values.Any(price => price > 0m))
                    {
                        using (var command = new SqlCommand(@"
UPDATE r
SET status_id=dbo.fn_req_status_id('For Procurement'), updated_at=GETDATE(), updated_by=@user_id
FROM dbo.requisitions r
JOIN dbo.purchase_requests pr ON pr.requisition_id=r.requisition_id
WHERE pr.purchase_request_id=@id AND r.status_id=dbo.fn_req_status_id('Approved');", connection, transaction))
                        {
                            command.Parameters.Add(P("@id", SqlDbType.Int, purchaseRequestId));
                            command.Parameters.Add(P("@user_id", SqlDbType.Int, UserSession.Current == null ? 0 : UserSession.Current.UserId));
                            command.ExecuteNonQuery();
                        }
                    }

                    if (!String.Equals(approvalStatus, "Pending", StringComparison.OrdinalIgnoreCase))
                    {
                        using (var command = new SqlCommand("usp_purchase_request_review", connection, transaction) { CommandType = CommandType.StoredProcedure })
                        {
                            command.Parameters.Add(P("@purchase_request_id", SqlDbType.Int, purchaseRequestId));
                            command.Parameters.Add(P("@reviewer_id", SqlDbType.Int, UserSession.Current == null ? 0 : UserSession.Current.UserId));
                            command.Parameters.Add(P("@decision", SqlDbType.VarChar, approvalStatus, 20));
                            command.Parameters.Add(P("@budget_status", SqlDbType.VarChar, budgetStatus, 30));
                            command.Parameters.Add(P("@remarks", SqlDbType.VarChar, reviewRemarks, 500));
                            command.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    var header = new DataTable();
                    header.Columns.Add("purchase_request_id", typeof(int));
                    header.Columns.Add("pr_number", typeof(string));
                    header.Rows.Add(purchaseRequestId, number);
                    return header;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        internal DataTable AdminResubmitAndCreatePending(int requisitionId)
        {
            UserSession.Require(UserSession.HasRole("Admin"));
            UserSession.Require(UserSession.Current != null);
            int adminId = UserSession.Current.UserId;

            using (var connection = Open())
            using (var transaction = connection.BeginTransaction())
            {
                try
                {
                    int forRevisionStatusId;
                    int pendingStatusId;
                    using (var command = new SqlCommand(
                        "SELECT dbo.fn_req_status_id('For Revision'), dbo.fn_req_status_id('Pending')", connection, transaction))
                    using (var reader = command.ExecuteReader())
                    {
                        if (!reader.Read()) throw new InvalidOperationException("Requisition statuses are not configured.");
                        forRevisionStatusId = reader.IsDBNull(0) ? 0 : reader.GetInt32(0);
                        pendingStatusId = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                    }

                    using (var command = new SqlCommand(
                        "SELECT requestor_id, status_id FROM dbo.requisitions WITH (UPDLOCK, HOLDLOCK) WHERE requisition_id=@id",
                        connection, transaction))
                    {
                        command.Parameters.Add(P("@id", SqlDbType.Int, requisitionId));
                        using (var reader = command.ExecuteReader())
                        {
                            if (!reader.Read() || reader.GetInt32(0) != adminId || reader.GetInt32(1) != forRevisionStatusId)
                                throw new InvalidOperationException("Only the Admin who requested a requisition in For Revision can use Admin auto-approval.");
                        }
                    }

                    using (var command = new SqlCommand("usp_requisition_resubmit", connection, transaction)
                    { CommandType = CommandType.StoredProcedure })
                    {
                        command.Parameters.Add(P("@requisition_id", SqlDbType.Int, requisitionId));
                        command.Parameters.Add(P("@user_id", SqlDbType.Int, adminId));
                        command.ExecuteNonQuery();
                    }

                    int approvedApprovalStatusId;
                    using (var command = new SqlCommand(
                        "SELECT approval_status_id FROM dbo.approval_statuses WHERE status_name='Approved'", connection, transaction))
                    {
                        var value = command.ExecuteScalar();
                        if (value == null || value == DBNull.Value)
                            throw new InvalidOperationException("The Approved approval status is not configured.");
                        approvedApprovalStatusId = Convert.ToInt32(value);
                    }

                    using (var command = new SqlCommand(@"
UPDATE dbo.requisition_details
SET approved_qty = requested_qty
WHERE requisition_id = @id;
IF @@ROWCOUNT = 0 THROW 50820, 'A requisition needs at least one item before approval.', 1;

UPDATE dbo.requisitions
SET status_id = dbo.fn_req_status_id('Approved'), updated_at = GETDATE(), updated_by = @admin_id
WHERE requisition_id = @id AND requestor_id = @admin_id AND status_id = @pending_status_id;
IF @@ROWCOUNT <> 1 THROW 50821, 'The resubmitted requisition was not Pending and could not be auto-approved.', 1;

DECLARE @next_step INT;
SELECT @next_step = ISNULL(MAX(step_no), 0) + 1
FROM dbo.requisition_approvals WITH (UPDLOCK, HOLDLOCK)
WHERE requisition_id = @id;

INSERT INTO dbo.requisition_approvals
    (requisition_id, step_no, approver_id, approval_status_id, approval_date, remarks)
VALUES
    (@id, @next_step, @admin_id, @approved_status_id, GETDATE(),
     'Automatically approved when resubmitted by Admin.');", connection, transaction))
                    {
                        command.Parameters.Add(P("@id", SqlDbType.Int, requisitionId));
                        command.Parameters.Add(P("@admin_id", SqlDbType.Int, adminId));
                        command.Parameters.Add(P("@pending_status_id", SqlDbType.Int, pendingStatusId));
                        command.Parameters.Add(P("@approved_status_id", SqlDbType.Int, approvedApprovalStatusId));
                        command.ExecuteNonQuery();
                    }

                    int purchaseRequestId;
                    string purchaseRequestNumber;
                    using (var command = new SqlCommand("usp_purchase_request_prepare", connection, transaction)
                    { CommandType = CommandType.StoredProcedure })
                    using (var adapter = new SqlDataAdapter(command))
                    {
                        command.Parameters.Add(P("@requisition_id", SqlDbType.Int, requisitionId));
                        command.Parameters.Add(P("@requested_by", SqlDbType.Int, adminId));
                        var result = new DataTable();
                        adapter.Fill(result);
                        if (result.Rows.Count == 0)
                            throw new InvalidOperationException("The database did not return the new pending purchase request.");
                        purchaseRequestId = Convert.ToInt32(result.Rows[0]["purchase_request_id"]);
                        purchaseRequestNumber = Convert.ToString(result.Rows[0]["pr_number"]);
                    }

                    var details = new DataTable();
                    using (var command = new SqlCommand("usp_purchase_request_details_get", connection, transaction)
                    { CommandType = CommandType.StoredProcedure })
                    using (var adapter = new SqlDataAdapter(command))
                    {
                        command.Parameters.Add(P("@purchase_request_id", SqlDbType.Int, purchaseRequestId));
                        adapter.Fill(details);
                    }
                    foreach (DataRow detail in details.Rows)
                    {
                        using (var command = new SqlCommand("usp_purchase_request_details_update", connection, transaction)
                        { CommandType = CommandType.StoredProcedure })
                        {
                            command.Parameters.Add(P("@pr_detail_id", SqlDbType.Int, Convert.ToInt32(detail["pr_detail_id"])));
                            command.Parameters.Add(P("@quantity", SqlDbType.Int, Convert.ToInt32(detail["quantity"])));
                            command.Parameters.Add(P("@estimated_unit_price", SqlDbType.Decimal, 0m));
                            command.Parameters["@estimated_unit_price"].Precision = 12;
                            command.Parameters["@estimated_unit_price"].Scale = 2;
                            command.ExecuteNonQuery();
                        }
                    }

                    // Admin resubmission creates the purchase request with blank prices.
                    // Keep the requisition Approved until purchasing enters a budget/price.

                    transaction.Commit();
                    var created = new DataTable();
                    created.Columns.Add("purchase_request_id", typeof(int));
                    created.Columns.Add("pr_number", typeof(string));
                    created.Rows.Add(purchaseRequestId, purchaseRequestNumber);
                    return created;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        internal static string GetSourceReference(DataRow row)
        {
            if (row == null) return String.Empty;
            foreach (string column in new[] { "source_reference", "replenishment_no", "requisition_no" })
                if (row.Table.Columns.Contains(column) && !row.IsNull(column) && !String.IsNullOrWhiteSpace(Convert.ToString(row[column])))
                    return Convert.ToString(row[column]);
            return String.Empty;
        }

        public DataTable GetPurchaseRequests()
        {
            return Query("usp_purchase_requests_get", P("@purchase_request_id", SqlDbType.Int, DBNull.Value),
                P("@requisition_id", SqlDbType.Int, DBNull.Value), P("@approval_status", SqlDbType.VarChar, DBNull.Value, 30));
        }

        public DataRow GetPurchaseRequest(int purchaseRequestId)
        {
            var table = Query("usp_purchase_requests_get",
                P("@purchase_request_id", SqlDbType.Int, purchaseRequestId),
                P("@requisition_id", SqlDbType.Int, DBNull.Value),
                P("@approval_status", SqlDbType.VarChar, DBNull.Value, 30));
            return table.Rows.Count > 0 ? table.Rows[0] : null;
        }

        public DataTable GetPurchaseRequestLines(int purchaseRequestId)
        {
            return Query("usp_purchase_request_details_get",
                P("@purchase_request_id", SqlDbType.Int, purchaseRequestId));
        }

        public void UpdatePricesAndReview(int purchaseRequestId, System.Collections.Generic.IDictionary<int, decimal> detailPrices,
            string budgetStatus, string approvalStatus, string reviewRemarks)
        {
            UserSession.Require(UserSession.CanPurchase);
            using (var connection = Open())
            using (var transaction = connection.BeginTransaction())
            {
                try
                {
                    if (detailPrices != null)
                    {
                        var details = new DataTable();
                        using (var command = new SqlCommand("usp_purchase_request_details_get", connection, transaction) { CommandType = CommandType.StoredProcedure })
                        using (var adapter = new SqlDataAdapter(command))
                        {
                            command.Parameters.Add(P("@purchase_request_id", SqlDbType.Int, purchaseRequestId));
                            adapter.Fill(details);
                        }

                        foreach (DataRow detail in details.Rows)
                        {
                            var prDetailId = Convert.ToInt32(detail["pr_detail_id"]);
                            if (detailPrices.TryGetValue(prDetailId, out decimal price))
                            {
                                using (var command = new SqlCommand("usp_purchase_request_details_update", connection, transaction) { CommandType = CommandType.StoredProcedure })
                                {
                                    command.Parameters.Add(P("@pr_detail_id", SqlDbType.Int, prDetailId));
                                    command.Parameters.Add(P("@quantity", SqlDbType.Int, Convert.ToInt32(detail["quantity"])));
                                    command.Parameters.Add(P("@estimated_unit_price", SqlDbType.Decimal, price));
                                    command.Parameters["@estimated_unit_price"].Precision = 12;
                                    command.Parameters["@estimated_unit_price"].Scale = 2;
                                    command.ExecuteNonQuery();
                                }
                            }
                        }
                    }

                    // A requisition enters procurement only after purchasing data is saved.
                    // Editing an estimated unit price is the first purchasing action that
                    // should move it from Approved to For Procurement.
                    bool purchasingDataEntered = detailPrices != null && detailPrices.Values.Any(price => price > 0m);
                    if (purchasingDataEntered)
                    {
                        using (var command = new SqlCommand(@"
UPDATE r
SET r.status_id = dbo.fn_req_status_id('For Procurement'), r.updated_at = GETDATE(), r.updated_by = @user_id
FROM dbo.requisitions r
JOIN dbo.purchase_requests pr ON pr.requisition_id = r.requisition_id
WHERE pr.purchase_request_id = @id
  AND r.status_id = dbo.fn_req_status_id('Approved');", connection, transaction))
                        {
                            command.Parameters.Add(P("@id", SqlDbType.Int, purchaseRequestId));
                            command.Parameters.Add(P("@user_id", SqlDbType.Int, UserSession.Current == null ? 0 : UserSession.Current.UserId));
                            command.ExecuteNonQuery();
                        }
                    }

                    if (!String.IsNullOrWhiteSpace(approvalStatus) && !String.Equals(approvalStatus, "Pending", StringComparison.OrdinalIgnoreCase))
                    {
                        using (var command = new SqlCommand("usp_purchase_request_review", connection, transaction) { CommandType = CommandType.StoredProcedure })
                        {
                            command.Parameters.Add(P("@purchase_request_id", SqlDbType.Int, purchaseRequestId));
                            command.Parameters.Add(P("@reviewer_id", SqlDbType.Int, UserSession.Current == null ? 0 : UserSession.Current.UserId));
                            command.Parameters.Add(P("@decision", SqlDbType.VarChar, approvalStatus, 20));
                            command.Parameters.Add(P("@budget_status", SqlDbType.VarChar, budgetStatus, 30));
                            command.Parameters.Add(P("@remarks", SqlDbType.VarChar, reviewRemarks, 500));
                            command.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        using (var command = new SqlCommand("UPDATE purchase_requests SET budget_status = @budget_status, review_remarks = @remarks WHERE purchase_request_id = @id AND approval_status = 'Pending'", connection, transaction))
                        {
                            command.Parameters.Add(P("@id", SqlDbType.Int, purchaseRequestId));
                            command.Parameters.Add(P("@budget_status", SqlDbType.VarChar, budgetStatus ?? "Pending", 30));
                            command.Parameters.Add(P("@remarks", SqlDbType.VarChar, reviewRemarks, 500));
                            command.ExecuteNonQuery();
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

        public void DeletePurchaseRequest(int purchaseRequestId)
        {
            UserSession.Require(UserSession.CanPurchase);
            using (var connection = Open())
            using (var transaction = connection.BeginTransaction())
            {
                try
                {
                    using (var checkCmd = new SqlCommand("SELECT COUNT(*) FROM purchase_orders WHERE purchase_request_id = @id AND status <> 'Cancelled'", connection, transaction))
                    {
                        checkCmd.Parameters.Add(P("@id", SqlDbType.Int, purchaseRequestId));
                        if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                            throw new InvalidOperationException("Cannot delete this purchase request because an active purchase order is linked to it.");
                    }

                    using (var checkCmd2 = new SqlCommand("SELECT COUNT(*) FROM supplier_quotations WHERE purchase_request_id = @id", connection, transaction))
                    {
                        checkCmd2.Parameters.Add(P("@id", SqlDbType.Int, purchaseRequestId));
                        if (Convert.ToInt32(checkCmd2.ExecuteScalar()) > 0)
                            throw new InvalidOperationException("Cannot delete this purchase request because supplier quotations are linked to it.");
                    }

                    using (var cmd = new SqlCommand("DELETE FROM purchase_request_details WHERE purchase_request_id = @id; DELETE FROM purchase_requests WHERE purchase_request_id = @id;", connection, transaction))
                    {
                        cmd.Parameters.Add(P("@id", SqlDbType.Int, purchaseRequestId));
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
