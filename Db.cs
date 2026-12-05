using MySql.Data.MySqlClient;
using System;
using System.Configuration;
using System.Security.Cryptography;

namespace IPhoneShopSystem
{
    // Shared database settings and password hashing
    internal static class Db
    {
        public static string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["iphone_shop_db"].ConnectionString; }
        }

        private const int Iterations = 10000;
        private const string Prefix = "pbkdf2$";

        public static bool IsHashed(string stored)
        {
            return stored != null && stored.StartsWith(Prefix);
        }

        // returns "pbkdf2$iterations$salt$hash"
        public static string HashPassword(string password)
        {
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            using (var kdf = new Rfc2898DeriveBytes(password, salt, Iterations))
            {
                return Prefix + Iterations + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(kdf.GetBytes(32));
            }
        }

        // works for hashed passwords and for old plain-text ones
        public static bool VerifyPassword(string password, string stored)
        {
            if (!IsHashed(stored)) return stored == password;

            string[] parts = stored.Split('$');
            if (parts.Length != 4) return false;
            byte[] salt = Convert.FromBase64String(parts[2]);
            byte[] expected = Convert.FromBase64String(parts[3]);
            using (var kdf = new Rfc2898DeriveBytes(password, salt, int.Parse(parts[1])))
            {
                byte[] actual = kdf.GetBytes(expected.Length);
                int diff = 0;
                for (int i = 0; i < expected.Length; i++) diff |= actual[i] ^ expected[i];
                return diff == 0;
            }
        }

        // makes sure the password column is long enough to hold a hash
        public static void EnsurePasswordColumn(MySqlConnection conn)
        {
            try
            {
                new MySqlCommand("ALTER TABLE users MODIFY password VARCHAR(255) NOT NULL", conn).ExecuteNonQuery();
            }
            catch { }
        }
    }
}
