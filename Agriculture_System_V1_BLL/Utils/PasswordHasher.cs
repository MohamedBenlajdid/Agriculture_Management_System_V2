using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.Utils
{
    using System.Security.Cryptography;
    using System.Text;

    public static class PasswordHasher
    {
        public static string Hash(string password)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha.ComputeHash(bytes);

                return Convert.ToBase64String(hash);
            }
        }

        public static bool Verify(string password, string storedHash)
        {
            var hash = Hash(password);
            return hash == storedHash;
        }
    }
}
