using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace Premier_System
{
    internal sealed class AuthenticatedUser
    {
        public int UserId { get; private set; }
        public string Username { get; private set; }
        public string FullName { get; private set; }
        public string Role { get; private set; }
        public int DepartmentId { get; private set; }

        public AuthenticatedUser(int userId, string username, string fullName, string role, int departmentId)
        {
            UserId = userId;
            Username = username;
            FullName = fullName;
            Role = role;
            DepartmentId = departmentId;
        }
    }

    internal static class UserSession
    {
        public static AuthenticatedUser Current { get; private set; }
        public static void Start(AuthenticatedUser user) { Current = user; }
        public static void Clear() { Current = null; }
        public static bool CanManageStock { get { return HasRole("Admin", "Warehouse"); } }
        public static bool CanPurchase { get { return HasRole("Admin", "Purchasing"); } }
        public static bool CanViewDeliveries { get { return CanManageStock || CanPurchase; } }
        public static bool IsRequestor { get { return HasRole("Requestor"); } }
        public static bool HasRole(params string[] roles)
        {
            if (Current == null) return false;
            foreach (var role in roles) if (Current.Role == role) return true;
            return false;
        }
        public static void Require(bool allowed)
        {
            if (!allowed) throw new UnauthorizedAccessException("Your account does not have permission for this action.");
        }
    }

    internal sealed class AuthenticationService
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["PremierDB"].ConnectionString;

        public AuthenticatedUser Authenticate(string username, string password)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("usp_user_authenticate", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@username", SqlDbType.VarChar, 50).Value = username.Trim();
                connection.Open();
                using (var reader = command.ExecuteReader(CommandBehavior.SingleRow))
                {
                    if (!reader.Read()) return null;
                    var storedHash = Convert.ToString(reader["password_hash"]);
                    if (!PasswordHasher.Verify(password, storedHash)) return null;
                    return new AuthenticatedUser(Convert.ToInt32(reader["user_id"]), Convert.ToString(reader["username"]),
                        Convert.ToString(reader["full_name"]), Convert.ToString(reader["role"]), Convert.ToInt32(reader["department_id"]));
                }
            }
        }
    }

    // Store this value in users.password_hash when provisioning a user's password.
    internal static class PasswordHasher
    {
        private const int Iterations = 120000;
        private const int SaltBytes = 16;
        private const int HashBytes = 32;

        public static string Hash(string password)
        {
            if (String.IsNullOrEmpty(password)) throw new ArgumentException("Password is required.", "password");
            var salt = new byte[SaltBytes];
            using (var random = RandomNumberGenerator.Create()) random.GetBytes(salt);
            byte[] hash;
            using (var derive = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
                hash = derive.GetBytes(HashBytes);
            return "PBKDF2-SHA256$" + Iterations + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
        }

        public static bool Verify(string password, string encoded)
        {
            if (String.IsNullOrEmpty(password) || String.IsNullOrEmpty(encoded)) return false;
            var parts = encoded.Split('$');
            if (parts.Length != 4 || parts[0] != "PBKDF2-SHA256") return false;
            int iterations;
            byte[] salt, expected;
            if (!Int32.TryParse(parts[1], out iterations) || iterations < 10000 || iterations > 1000000) return false;
            try
            {
                salt = Convert.FromBase64String(parts[2]);
                expected = Convert.FromBase64String(parts[3]);
            }
            catch (FormatException) { return false; }
            if (salt.Length < 16 || expected.Length != HashBytes) return false;
            byte[] actual;
            using (var derive = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
                actual = derive.GetBytes(expected.Length);
            var difference = 0;
            for (var i = 0; i < expected.Length; i++) difference |= expected[i] ^ actual[i];
            return difference == 0;
        }
    }
}
