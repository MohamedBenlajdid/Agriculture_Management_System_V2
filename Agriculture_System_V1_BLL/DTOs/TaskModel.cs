using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.DTOs
{
    public class TaskModel
    {
        public int TaskId { get; set; }

        public int TenantId { get; set; }

        public int ParcelId { get; set; }

        public string ParcelName { get; set; }   // ✅ FROM JOIN

        public int PlantingId { get; set; }

        public int TaskTypeId { get; set; }

        public DateTime ScheduledDate { get; set; }

        public int StatusId { get; set; }

        public byte[] RowVersion { get; set; }
    }
}
