using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_DAL.DTOs
{
    public class PlantingDto
    {
        // =========================
        // CORE IDS (WRITE)
        // =========================
        public int PlantingId { get; set; }
        public int TenantId { get; set; }

        public int ParcelId { get; set; }
        public int CropId { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public int StatusId { get; set; }

        // =========================
        // READ-ONLY BUSINESS FIELDS (FROM SP JOIN)
        // =========================
        public string ParcelName { get; set; }
        public string CropName { get; set; }

        // =========================
        // CONCURRENCY CONTROL
        // =========================
        public byte[] RowVersion { get; set; }

        // =========================
        // CONTROL
        // =========================
        public bool IsDeleted { get; set; }
    }


}
