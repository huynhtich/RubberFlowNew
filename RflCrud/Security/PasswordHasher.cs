using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace RflCrud.Security
{
    public static class PasswordHasher
    {
        public static (byte[] hash, byte[] salt) HashPassword(string password, int saltSize = 16, int iter = 100000, int keySize = 32)
        {
            // Tạo salt ngẫu nhiên
            byte[] salt = new byte[saltSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            // Tạo hash từ password + salt
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iter, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(keySize);
                return (hash, salt);
            }
        }

        public static bool Verify(string password, byte[] salt, byte[] expectedHash, int iter = 100000, int keySize = 32)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iter, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(keySize);
                return FixedTimeEquals(hash, expectedHash);
            }
        }

        // Hàm so sánh an toàn thay cho CryptographicOperations.FixedTimeEquals
        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length)
                return false;

            int diff = 0;
            for (int i = 0; i < a.Length; i++)
            {
                diff |= a[i] ^ b[i];
            }
            return diff == 0;
        }
    }
}
