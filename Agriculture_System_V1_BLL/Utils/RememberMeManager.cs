using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.Utils
{
    using Microsoft.Win32;
    using System;
    using System.Security.Cryptography;
    using System.Text;
    using Agriculture_System_V1_BLL.DTOs;

    public static class RememberMeManager
    {
        private const string KeyPath = @"SOFTWARE\MyApp\Auth";

        // =========================
        // SAVE
        // =========================
        public static void Save(string username, string password, bool remember)
        {
            using var key = Registry.CurrentUser.CreateSubKey(KeyPath);

            if (!remember)
            {
                key.DeleteValue("Username", false);
                key.DeleteValue("Password", false);
                key.DeleteValue("Remember", false);
                return;
            }

            key.SetValue("Username", username ?? "");
            key.SetValue("Password", Encrypt(password ?? ""));
            key.SetValue("Remember", 1);
        }

        // =========================
        // LOAD
        // =========================
        public static RememberMeData? Load()
        {
            using var key = Registry.CurrentUser.OpenSubKey(KeyPath);

            if (key == null)
                return null;

            var remember = (int?)key.GetValue("Remember", 0) == 1;

            if (!remember)
                return null;

            var username = key.GetValue("Username")?.ToString();
            var passwordEncrypted = key.GetValue("Password")?.ToString();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(passwordEncrypted))
                return null;

            return new RememberMeData
            {
                Username = username,
                Password = Decrypt(passwordEncrypted),
                Remember = true
            };
        }

        // =========================
        // ENCRYPT (DPAPI)
        // =========================
        private static string Encrypt(string text)
        {
            var bytes = Encoding.UTF8.GetBytes(text);

            var encrypted = ProtectedData.Protect(
                bytes,
                null,
                DataProtectionScope.CurrentUser);

            return Convert.ToBase64String(encrypted);
        }

        // =========================
        // DECRYPT
        // =========================
        private static string Decrypt(string text)
        {
            var bytes = Convert.FromBase64String(text);

            var decrypted = ProtectedData.Unprotect(
                bytes,
                null,
                DataProtectionScope.CurrentUser);

            return Encoding.UTF8.GetString(decrypted);
        }
    }
}
