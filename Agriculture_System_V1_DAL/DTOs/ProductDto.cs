using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_DAL.DTOs
{
    public class ProductDto
    {
        // =========================
        // CORE
        // =========================
        public int ProductId { get; set; }

        public int TenantId { get; set; }

        public string Name { get; set; }

        public string Unit { get; set; }

        // =========================
        // CONCURRENCY
        // =========================
        public byte[] RowVersion { get; set; }
    }
}
