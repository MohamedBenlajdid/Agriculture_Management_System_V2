using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.DTOs
{
    public class HarvestModel
    {
        // =========================
        // CORE DATA
        // =========================
        public int HarvestId { get; set; }

        public int TenantId { get; set; }

        public int PlantingId { get; set; }

        public decimal Quantity { get; set; }

        public string Unit { get; set; }

        public DateTime HarvestDate { get; set; }

        // =========================
        // DISPLAY (FROM JOINS)
        // =========================
        public string CropName { get; set; }

        public string ParcelName { get; set; }

        // =========================
        // CONCURRENCY
        // =========================
        public byte[] RowVersion { get; set; }
    }
}
