using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.Utils
{
    using System.Collections.Generic;

    public class ValidationResult
    {
        private readonly HashSet<string> _errors = new HashSet<string>();

        public bool IsSuccess => _errors.Count == 0;

        public IReadOnlyCollection<string> Errors => _errors;

        // =========================
        // ADD ERROR
        // =========================
        public void Add(string error)
        {
            if (!string.IsNullOrWhiteSpace(error))
                _errors.Add(error);
        }

        // =========================
        // MERGE (OPTIONAL 🔥)
        // =========================
        public void Merge(ValidationResult other)
        {
            if (other == null) return;

            foreach (var error in other.Errors)
                _errors.Add(error);
        }
    }
}
