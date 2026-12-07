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
        public DataTable GetRequisitions()
        {
            UserSession.Require(UserSession.Current != null);
            if (UserSession.IsRequestor)
                return Query("usp_requisitions_get", P("@requestor_id", SqlDbType.Int, CurrentUserId));
            if (UserSession.HasRole("Department Head", "Staff In Charge"))
                return Query("usp_requisitions_get", P("@department_id", SqlDbType.Int, UserSession.Current.DepartmentId));
            return Query("usp_requisitions_get");
        }
        public DataTable GetRequisition(int id)
        {
            var table = Query("usp_requisitions_get", P("@requisition_id", SqlDbType.Int, id));
            UserSession.Require(UserSession.Current != null);
            if (table.Rows.Count > 0)
            {
                var row = table.Rows[0];
                UserSession.Require(!UserSession.IsRequestor || Convert.ToInt32(row["requestor_id"]) == CurrentUserId);
                if (UserSession.HasRole("Department Head", "Staff In Charge"))
                    UserSession.Require(Convert.ToInt32(row["department_id"]) == UserSession.Current.DepartmentId);
            }
            return table;
        }
        private void RequireEditable(int id)
        {
            var table = GetRequisition(id);
            UserSession.Require(table.Rows.Count == 1);
            var row = table.Rows[0];
            UserSession.Require(Convert.ToInt32(row["requestor_id"]) == CurrentUserId &&
                Convert.ToString(row["status_name"]) == "For Revision");
        }
        private void RequireEditableLine(int detailId)
        {
            using (var connection = Open())
            using (var command = new SqlCommand("SELECT requisition_id FROM dbo.requisition_details WHERE requisition_detail_id=@id", connection))
            {
                command.Parameters.Add(P("@id", SqlDbType.Int, detailId));
                var id = command.ExecuteScalar();
                UserSession.Require(id != null && id != DBNull.Value);
                RequireEditable(Convert.ToInt32(id));
            }
        }
        public DataTable GetDetails(int id) { GetRequisition(id); return Query("usp_requisition_details_get", P("@requisition_id", SqlDbType.Int, id)); }
        public DataTable GetApprovals(int id) { GetRequisition(id); return Query("usp_requisition_approvals_get", P("@requisition_id", SqlDbType.Int, id)); }
        public DataTable GetIssuances(int id) { GetRequisition(id); return Query("usp_inventory_issuances_get", P("@requisition_id", SqlDbType.Int, id)); }
        public DataTable GetApprovalStatuses() { return Query("usp_approval_statuses_get"); }
        public string ReserveRequisitionNumber()
        {
            var value = Scalar("dbo.usp_requisition_number_reserve");
            if (value == null || value == DBNull.Value)
                throw new InvalidOperationException("The database did not return a requisition number.");

            return Convert.ToString(value);
        }

        public DataTable Create(int departmentId, string purpose, string remarks)
        {
            UserSession.Require(UserSession.Current != null);
            UserSession.Require(UserSession.HasRole("Admin") || departmentId == UserSession.Current.DepartmentId);
            return Query("usp_requisitions_insert", P("@requestor_id", SqlDbType.Int, CurrentUserId),
                P("@department_id", SqlDbType.Int, departmentId), P("@purpose", SqlDbType.VarChar, purpose, 500),
                P("@remarks", SqlDbType.VarChar, remarks, 500), P("@created_by", SqlDbType.Int, CurrentUserId));
        }

        public DataTable CreateWithLines(int departmentId, string purpose, string remarks, IList<KeyValuePair<int, int>> lines, string requisitionNo)
        {
            UserSession.Require(UserSession.Current != null);
            UserSession.Require(UserSession.HasRole("Admin") || departmentId == UserSession.Current.DepartmentId);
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

                    // Admin-created requisitions are approved at creation. Reuse the database
                    // review workflow so approved quantities and approval history stay consistent.
                    if (UserSession.Current != null && UserSession.Current.Role == "Admin")
                    {
                        int approvedStatusId = 0;
                        using (var command = new SqlCommand("SELECT approval_status_id FROM dbo.approval_statuses WHERE status_name='Approved'", connection, transaction))
                            approvedStatusId = Convert.ToInt32(command.ExecuteScalar());

                        var approvedQuantities = new DataTable();
                        approvedQuantities.Columns.Add("requisition_detail_id", typeof(int));
                        approvedQuantities.Columns.Add("approved_qty", typeof(int));
                        using (var command = new SqlCommand("SELECT requisition_detail_id, requested_qty FROM dbo.requisition_details WHERE requisition_id=@id", connection, transaction))
                        {
                            command.Parameters.Add(P("@id", SqlDbType.Int, id));
                            using (var reader = command.ExecuteReader())
                                while (reader.Read()) approvedQuantities.Rows.Add(reader.GetInt32(0), reader.GetInt32(1));
                        }
                        var approvedQtyParameter = new SqlParameter("@approved_qty", SqlDbType.Structured)
                        {
                            TypeName = "dbo.t_approved_qty",
                            Value = approvedQuantities
                        };
                        using (var command = new SqlCommand("usp_requisition_review", connection, transaction) { CommandType = CommandType.StoredProcedure })
                        {
                            command.Parameters.AddRange(new[] {
                                P("@requisition_id", SqlDbType.Int, id), P("@reviewer_id", SqlDbType.Int, CurrentUserId),
                                P("@approval_status_id", SqlDbType.Int, approvedStatusId), P("@remarks", SqlDbType.VarChar, "Automatically approved for Admin-created requisition.", 500),
                                approvedQtyParameter });
                            command.ExecuteNonQuery();
                        }
                    }
                    transaction.Commit();
                    return result;
                }
                catch { transaction.Rollback(); throw; }
            }
        }

        public void Update(int id, string purpose, string remarks)
        {
            RequireEditable(id);
            Execute("usp_requisitions_update", P("@requisition_id", SqlDbType.Int, id), P("@purpose", SqlDbType.VarChar, purpose, 500),
                P("@remarks", SqlDbType.VarChar, remarks, 500), P("@updated_by", SqlDbType.Int, CurrentUserId));
        }

        public void UpdateLine(int detailId, int quantity, string remarks)
        {
            RequireEditableLine(detailId);
            Execute("usp_requisition_details_update", P("@requisition_detail_id", SqlDbType.Int, detailId),
                P("@requested_qty", SqlDbType.Int, quantity), P("@remarks", SqlDbType.VarChar, remarks, 255));
        }

        public void DeleteLine(int detailId)
        {
            RequireEditableLine(detailId);
            Execute("usp_requisition_details_delete", P("@requisition_detail_id", SqlDbType.Int, detailId));
        }

        public void Review(int requisitionId, int approvalStatusId, string remarks, IDictionary<int, int> approvedQuantities)
        {
            UserSession.Require(UserSession.HasRole("Admin", "Department Head", "Staff In Charge"));
            var header = GetRequisition(requisitionId);
            UserSession.Require(header.Rows.Count == 1 && Convert.ToInt32(header.Rows[0]["requestor_id"]) != CurrentUserId);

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
            RequireEditable(requisitionId);
            Scalar("usp_requisition_details_insert", P("@requisition_id", SqlDbType.Int, requisitionId),
                P("@item_id", SqlDbType.Int, itemId), P("@requested_qty", SqlDbType.Int, quantity),
                P("@remarks", SqlDbType.VarChar, null, 255));
        }

        public void Resubmit(int id) { RequireEditable(id); Execute("usp_requisition_resubmit", P("@requisition_id", SqlDbType.Int, id), P("@user_id", SqlDbType.Int, CurrentUserId)); }
        public void Cancel(int id) { var header = GetRequisition(id);
            UserSession.Require(header.Rows.Count == 1 && (UserSession.HasRole("Admin") || Convert.ToInt32(header.Rows[0]["requestor_id"]) == CurrentUserId));
            Execute("usp_requisition_cancel", P("@requisition_id", SqlDbType.Int, id), P("@user_id", SqlDbType.Int, CurrentUserId)); }
    }
}
