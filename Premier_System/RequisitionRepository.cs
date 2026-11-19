using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace Premier_System
{
    internal sealed class RequisitionRepository
    {
        private readonly string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["PremierDB"].ConnectionString;
        public int CurrentUserId { get { return UserSession.Current == null ? 0 : UserSession.Current.UserId; } }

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

        private object Scalar(string procedure, params SqlParameter[] parameters)
        {
            using (var connection = Open())
            using (var command = new SqlCommand(procedure, connection) { CommandType = CommandType.StoredProcedure })
            {
                if (parameters != null) command.Parameters.AddRange(parameters);
                return command.ExecuteScalar();
            }
        }

        private void Execute(string procedure, params SqlParameter[] parameters)
        {
            using (var connection = Open())
            using (var command = new SqlCommand(procedure, connection) { CommandType = CommandType.StoredProcedure })
            {
                if (parameters != null) command.Parameters.AddRange(parameters);
                command.ExecuteNonQuery();
            }
        }

        private static SqlParameter P(string name, SqlDbType type, object value, int size = 0)
        {
            var parameter = size > 0 ? new SqlParameter(name, type, size) : new SqlParameter(name, type);
            parameter.Value = value ?? DBNull.Value;
            return parameter;
        }

        public DataTable GetDepartments() { return Query("usp_departments_get", P("@active_only", SqlDbType.Bit, true)); }
        public DataTable GetItems() { return Query("usp_items_get", P("@active_only", SqlDbType.Bit, true)); }
        public DataTable GetUsers() { return Query("usp_users_get", P("@user_id", SqlDbType.Int, CurrentUserId), P("@active_only", SqlDbType.Bit, true)); }
        public DataTable GetRequisitions() { return Query("usp_requisitions_get"); }
        public DataTable GetRequisition(int id) { return Query("usp_requisitions_get", P("@requisition_id", SqlDbType.Int, id)); }
        public DataTable GetDetails(int id) { return Query("usp_requisition_details_get", P("@requisition_id", SqlDbType.Int, id)); }
        public DataTable GetApprovals(int id) { return Query("usp_requisition_approvals_get", P("@requisition_id", SqlDbType.Int, id)); }
        public DataTable GetIssuances(int id) { return Query("usp_inventory_issuances_get", P("@requisition_id", SqlDbType.Int, id)); }
        public DataTable GetApprovalStatuses() { return Query("usp_approval_statuses_get"); }

        public DataTable Create(int departmentId, string purpose, string remarks)
        {
            return Query("usp_requisitions_insert", P("@requestor_id", SqlDbType.Int, CurrentUserId),
                P("@department_id", SqlDbType.Int, departmentId), P("@purpose", SqlDbType.VarChar, purpose, 500),
                P("@remarks", SqlDbType.VarChar, remarks, 500), P("@created_by", SqlDbType.Int, CurrentUserId));
        }

        public DataTable CreateWithLines(int departmentId, string purpose, string remarks, IList<KeyValuePair<int, int>> lines)
        {
            using (var connection = Open())
            using (var transaction = connection.BeginTransaction())
            {
                try
                {
                    DataTable result;
                    using (var command = new SqlCommand("usp_requisitions_insert", connection, transaction) { CommandType = CommandType.StoredProcedure })
                    using (var adapter = new SqlDataAdapter(command))
                    {
                        command.Parameters.AddRange(new[] {
                            P("@requestor_id", SqlDbType.Int, CurrentUserId), P("@department_id", SqlDbType.Int, departmentId),
                            P("@purpose", SqlDbType.VarChar, purpose, 500), P("@remarks", SqlDbType.VarChar, remarks, 500),
                            P("@created_by", SqlDbType.Int, CurrentUserId) });
                        result = new DataTable();
                        adapter.Fill(result);
                    }
                    var id = Convert.ToInt32(result.Rows[0]["requisition_id"]);
                    foreach (var line in lines)
                    using (var command = new SqlCommand("usp_requisition_details_insert", connection, transaction) { CommandType = CommandType.StoredProcedure })
                    {
                        command.Parameters.AddRange(new[] { P("@requisition_id", SqlDbType.Int, id), P("@item_id", SqlDbType.Int, line.Key),
                            P("@requested_qty", SqlDbType.Int, line.Value), P("@remarks", SqlDbType.VarChar, null, 255) });
                        command.ExecuteNonQuery();
                    }
                    transaction.Commit();
                    return result;
                }
                catch { transaction.Rollback(); throw; }
            }
        }

        public void Update(int id, string purpose, string remarks)
        {
            Execute("usp_requisitions_update", P("@requisition_id", SqlDbType.Int, id), P("@purpose", SqlDbType.VarChar, purpose, 500),
                P("@remarks", SqlDbType.VarChar, remarks, 500), P("@updated_by", SqlDbType.Int, CurrentUserId));
        }

        public void UpdateLine(int detailId, int quantity, string remarks)
        {
            Execute("usp_requisition_details_update", P("@requisition_detail_id", SqlDbType.Int, detailId),
                P("@requested_qty", SqlDbType.Int, quantity), P("@remarks", SqlDbType.VarChar, remarks, 255));
        }

        public void DeleteLine(int detailId)
        {
            Execute("usp_requisition_details_delete", P("@requisition_detail_id", SqlDbType.Int, detailId));
        }

        public void Review(int requisitionId, int approvalStatusId, string remarks, IDictionary<int, int> approvedQuantities)
        {
            var quantities = new DataTable();
            quantities.Columns.Add("requisition_detail_id", typeof(int));
            quantities.Columns.Add("approved_qty", typeof(int));
            if (approvedQuantities != null)
                foreach (var entry in approvedQuantities)
                    quantities.Rows.Add(entry.Key, entry.Value);

            var approvedQtyParameter = new SqlParameter("@approved_qty", SqlDbType.Structured)
            {
                TypeName = "dbo.t_approved_qty",
                Value = quantities
            };
            Execute("usp_requisition_review", P("@requisition_id", SqlDbType.Int, requisitionId),
                P("@reviewer_id", SqlDbType.Int, CurrentUserId), P("@approval_status_id", SqlDbType.Int, approvalStatusId),
                P("@remarks", SqlDbType.VarChar, remarks, 500), approvedQtyParameter);
        }

        public void AddLine(int requisitionId, int itemId, int quantity)
        {
            Scalar("usp_requisition_details_insert", P("@requisition_id", SqlDbType.Int, requisitionId),
                P("@item_id", SqlDbType.Int, itemId), P("@requested_qty", SqlDbType.Int, quantity),
                P("@remarks", SqlDbType.VarChar, null, 255));
        }

        public void Resubmit(int id) { Execute("usp_requisition_resubmit", P("@requisition_id", SqlDbType.Int, id), P("@user_id", SqlDbType.Int, CurrentUserId)); }
        public void Cancel(int id) { Execute("usp_requisition_cancel", P("@requisition_id", SqlDbType.Int, id), P("@user_id", SqlDbType.Int, CurrentUserId)); }
    }
}
