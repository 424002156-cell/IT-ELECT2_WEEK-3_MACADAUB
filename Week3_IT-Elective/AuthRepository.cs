using System;
using System.Configuration;
using System.Security.Cryptography;
using Microsoft.Data.SqlClient;

namespace Week3_IT_Elective
{
    internal sealed class AuthRepository
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 600000;
        private readonly string connectionString;

        internal AuthRepository()
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["StudentsDb"];
            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
                throw new InvalidOperationException("The StudentsDb connection string is not configured.");

            connectionString = settings.ConnectionString;
        }

        internal void CreateUser(string username, string password)
        {
            byte[] salt = new byte[SaltSize];
            using (RandomNumberGenerator random = RandomNumberGenerator.Create())
                random.GetBytes(salt);
            byte[] hash = DeriveHash(password, salt);

            const string sql = "INSERT INTO dbo.Users (Username, Salt, Hash) VALUES (@Username, @Salt, @Hash);";
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@Username", System.Data.SqlDbType.NVarChar, 100).Value = username;
                command.Parameters.Add("@Salt", System.Data.SqlDbType.VarBinary, SaltSize).Value = salt;
                command.Parameters.Add("@Hash", System.Data.SqlDbType.VarBinary, HashSize).Value = hash;
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        internal bool VerifyCredentials(string username, string password)
        {
            const string sql = "SELECT Salt, Hash FROM dbo.Users WHERE Username = @Username;";
            byte[] salt = null;
            byte[] expectedHash = null;

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@Username", System.Data.SqlDbType.NVarChar, 100).Value = username;
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        salt = (byte[])reader[0];
                        expectedHash = (byte[])reader[1];
                    }
                }
            }

            bool userExists = salt != null && expectedHash != null && salt.Length == SaltSize && expectedHash.Length == HashSize;
            byte[] actualHash = DeriveHash(password, userExists ? salt : new byte[SaltSize]);
            byte[] comparisonHash = userExists ? expectedHash : new byte[HashSize];
            bool matches = HashesMatchInFixedTime(actualHash, comparisonHash);
            return userExists && matches;
        }

        private static bool HashesMatchInFixedTime(byte[] actualHash, byte[] expectedHash)
        {
            int difference = 0;
            for (int i = 0; i < HashSize; i++)
                difference |= actualHash[i] ^ expectedHash[i];
            return difference == 0;
        }

        private static byte[] DeriveHash(string password, byte[] salt)
        {
            using (var deriveBytes = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
                return deriveBytes.GetBytes(HashSize);
        }
    }
}
