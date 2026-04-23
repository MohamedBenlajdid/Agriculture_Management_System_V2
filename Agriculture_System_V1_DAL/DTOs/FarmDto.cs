using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_DAL.DTOs
{
    public class FarmDto
    {
        // =========================
        // CORE DATA (WRITE)
        // =========================
        public int FarmId { get; set; }
        public int TenantId { get; set; }
        public string Name { get; set; }

        // =========================
        // READ-ONLY JOIN DATA
        // =========================
        public string TenantName { get; set; }

        // =========================
        // CONTROL / AUDIT
        // =========================
        public byte[] RowVersion { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsDeleted { get; set; }
    }


}
