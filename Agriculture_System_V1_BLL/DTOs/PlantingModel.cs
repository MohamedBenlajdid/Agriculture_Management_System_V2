using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.DTOs
{
    public class PlantingModel
    {
        // =========================
        // CORE DATA
        // =========================
        public int PlantingId { get; set; }

        public int TenantId { get; set; }

        public int ParcelId { get; set; }
        public int CropId { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public int StatusId { get; set; }

        // =========================
        // UI DISPLAY FIELDS
        // =========================
        public string ParcelName { get; set; }
        public string CropName { get; set; }

        // =========================
        // CONCURRENCY
        // =========================
        public byte[] RowVersion { get; set; }
        public bool IsDeleted { get; set; }
    }


}
