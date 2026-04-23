using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.DTOs
{
    public class ParcelModel
    {
        // =========================
        // CORE DATA
        // =========================
        public int ParcelId { get; set; }

        public int TenantId { get; set; }

        public int FarmId { get; set; }

        public string Name { get; set; }

        public decimal Area { get; set; }

        // =========================
        // READABLE JOIN DATA
        // =========================
        public string TenantName { get; set; }

        public string FarmName { get; set; }

        // =========================
        // CONTROL
        // =========================
        public byte[] RowVersion { get; set; }
    }
}
