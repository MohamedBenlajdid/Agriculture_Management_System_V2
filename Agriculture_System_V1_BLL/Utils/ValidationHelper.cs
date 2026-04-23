using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.Utils
{
    using System.Text.RegularExpressions;

    public static class ValidationHelper
    {
        // =========================
        // EMAIL VALIDATION
        // =========================
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            return Regex.IsMatch(email, pattern);
        }

        // =========================
        // PHONE VALIDATION (basic international-friendly)
        // =========================
        public static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            // allows +, digits, spaces, dashes
            var pattern = @"^\+?[0-9\s\-]{6,20}$";

            return Regex.IsMatch(phone, pattern);
        }

        // =========================
        // REQUIRED STRING CHECK
        // =========================
        public static bool IsRequired(string value)
        {
            return !string.IsNullOrWhiteSpace(value);
        }
    }
}
