using System;
using System.Data;
using System.Data.SqlClient;

namespace Premier_System
{
    internal sealed class SupplierRepository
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

        public DataTable GetSuppliers(bool activeOnly = false)
        {
            return Query("usp_suppliers_get", P("@supplier_id", SqlDbType.Int, DBNull.Value),
                P("@active_only", SqlDbType.Bit, activeOnly));
        }

        public DataRow GetSupplier(int supplierId)
        {
            var table = Query("usp_suppliers_get", P("@supplier_id", SqlDbType.Int, supplierId),
                P("@active_only", SqlDbType.Bit, false));
            return table.Rows.Count > 0 ? table.Rows[0] : null;
        }

        public int Create(string code, string name, string contact, string phone, string email, string address)
        {
            UserSession.Require(UserSession.CanPurchase);
            var result = Query("usp_suppliers_insert", P("@supplier_code", SqlDbType.VarChar, code, 30),
                P("@supplier_name", SqlDbType.VarChar, name, 150), P("@contact_person", SqlDbType.VarChar, contact, 100),
                P("@phone", SqlDbType.VarChar, phone, 20), P("@email", SqlDbType.VarChar, email, 100),
                P("@address", SqlDbType.VarChar, address, 255));
            if (result.Rows.Count == 0) throw new InvalidOperationException("The database did not return the new supplier ID.");
            return Convert.ToInt32(result.Rows[0]["supplier_id"]);
        }

        public void Update(int supplierId, string name, string contact, string phone, string email, string address, bool isActive)
        {
            UserSession.Require(UserSession.CanPurchase);
            Query("usp_suppliers_update",
                P("@supplier_id", SqlDbType.Int, supplierId),
                P("@supplier_name", SqlDbType.VarChar, name, 150),
                P("@contact_person", SqlDbType.VarChar, contact, 100),
                P("@phone", SqlDbType.VarChar, phone, 20),
                P("@email", SqlDbType.VarChar, email, 100),
                P("@address", SqlDbType.VarChar, address, 255),
                P("@is_active", SqlDbType.Bit, isActive));
        }
    }
}
