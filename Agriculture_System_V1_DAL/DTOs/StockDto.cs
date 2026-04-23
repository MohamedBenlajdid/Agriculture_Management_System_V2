using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_DAL.DTOs
{
    public class StockDto
    {
        // =========================
        // KEYS
        // =========================
        public int ProductId { get; set; }
        public int FarmId { get; set; }
        public int TenantId { get; set; }

        // =========================
        // DATA
        // =========================
        public decimal QuantityOnHand { get; set; }

        // =========================
        // CONCURRENCY
        // =========================
        public byte[] RowVersion { get; set; }

        // =========================
        // READ (JOIN DATA)
        // =========================
        public string ProductName { get; set; }
        public string FarmName { get; set; }
    }
}
