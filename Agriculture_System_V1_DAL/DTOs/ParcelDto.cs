using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_DAL.DTOs
{
    public class ParcelDto
    {
        // =========================
        // CORE FIELDS (WRITE)
        // =========================
        public int ParcelId { get; set; }
        public int TenantId { get; set; }
        public int FarmId { get; set; }

        public string Name { get; set; }
        public decimal Area { get; set; }

        // =========================
        // JOIN FIELDS (READ ONLY)
        // =========================
        public string TenantName { get; set; }
        public string FarmName { get; set; }

        // =========================
        // CONTROL / AUDIT
        // =========================
        public byte[] RowVersion { get; set; }
        public bool IsDeleted { get; set; }
    }
}
