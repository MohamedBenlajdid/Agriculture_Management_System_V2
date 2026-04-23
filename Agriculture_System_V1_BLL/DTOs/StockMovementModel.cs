using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.DTOs
{
    public class StockMovementModel
    {
        // =========================
        // KEYS
        // =========================
        public int StockMovementId { get; set; }
        public int TenantId { get; set; }
        public int ProductId { get; set; }
        public int FarmId { get; set; }

        // =========================
        // DATA
        // =========================
        public int MovementTypeId { get; set; }   // 1=IN, 2=OUT, 3=ADJUST
        public decimal Quantity { get; set; }

        public int? ReferenceTypeId { get; set; }
        public int? ReferenceId { get; set; }

        public DateTime MovementDate { get; set; }

        // =========================
        // CONCURRENCY
        // =========================
        public byte[] RowVersion { get; set; }

        // =========================
        // READ (DISPLAY)
        // =========================
        public string ProductName { get; set; }
        public string FarmName { get; set; }
    }


}
