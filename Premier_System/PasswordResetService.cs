using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace Premier_System
{
    internal sealed class PasswordResetService
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["PremierDB"].ConnectionString;

        public bool SendCode(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Enter your account email.");
            string token = GenerateCode();
            int? userId = null;
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("SELECT user_id FROM dbo.users WHERE email=@email AND is_active=1", connection))
            {
                command.Parameters.Add("@email", SqlDbType.VarChar, 100).Value = email;
                connection.Open(); var result = command.ExecuteScalar();
                if (result != null && result != DBNull.Value) userId = Convert.ToInt32(result);
            }
            if (!userId.HasValue) return false;
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("DELETE dbo.password_reset_tokens WHERE user_id=@id AND used_at IS NULL; INSERT dbo.password_reset_tokens(user_id, token_hash, expires_at) VALUES (@id,@hash,DATEADD(MINUTE,30,GETDATE()))", connection))
            {
                command.Parameters.Add("@id", SqlDbType.Int).Value = userId.Value;
                command.Parameters.Add("@hash", SqlDbType.Char, 64).Value = HashToken(token);
                connection.Open(); command.ExecuteNonQuery();
            }
            new EmailService().Send(email, "Premier System password reset", "Your password reset code is:\r\n\r\n" + token + "\r\n\r\nIt expires in 30 minutes. If you did not request this, ignore this email.");
            return true;
        }

        public bool Reset(string email, string token, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(token)) return false;
            string tokenHash = HashToken(token);
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(@"DECLARE @uid INT;
SELECT @uid=t.user_id FROM dbo.password_reset_tokens t JOIN dbo.users u ON u.user_id=t.user_id
WHERE t.token_hash=@hash AND t.expires_at>GETDATE() AND t.used_at IS NULL AND u.email=@email AND u.is_active=1;
IF @uid IS NULL RETURN;
UPDATE dbo.users SET password_hash=@passwordHash WHERE user_id=@uid;
UPDATE dbo.password_reset_tokens SET used_at=GETDATE() WHERE user_id=@uid AND used_at IS NULL;", connection))
            {
                command.Parameters.Add("@hash", SqlDbType.Char, 64).Value = tokenHash;
                command.Parameters.Add("@email", SqlDbType.VarChar, 100).Value = email;
                command.Parameters.Add("@passwordHash", SqlDbType.VarChar, 255).Value = PasswordHasher.Hash(newPassword);
                connection.Open(); return command.ExecuteNonQuery() > 0;
            }
        }

        public bool VerifyCode(string email, string token)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(@"SELECT COUNT(1) FROM dbo.password_reset_tokens t
JOIN dbo.users u ON u.user_id=t.user_id
WHERE t.token_hash=@hash AND t.expires_at>GETDATE() AND t.used_at IS NULL AND u.email=@email AND u.is_active=1", connection))
            {
                command.Parameters.Add("@hash", SqlDbType.Char, 64).Value = HashToken(token ?? string.Empty);
                command.Parameters.Add("@email", SqlDbType.VarChar, 100).Value = email;
                connection.Open(); return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }

        private static string HashToken(string token)
        {
            using (var sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(token))).Replace("-", "");
        }
        private static byte[] RandomBytes(int length)
        { var bytes = new byte[length]; using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(bytes); return bytes; }
        private static string GenerateCode()
        {
            var bytes = RandomBytes(4);
            uint value = BitConverter.ToUInt32(bytes, 0) % 1000000;
            return value.ToString("D6");
        }
    }
}
