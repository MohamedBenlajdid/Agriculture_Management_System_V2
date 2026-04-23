using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.DTOs
{
    public class CropModel
    {
        // =========================
        // CORE DATA
        // =========================
        public int CropId { get; set; }

        public int TenantId { get; set; }

        public string Name { get; set; }

        public string DefaultUnit { get; set; }

        // =========================
        // UI ONLY (optional future extension)
        // =========================
        public bool IsSelected { get; set; }
    }


}
