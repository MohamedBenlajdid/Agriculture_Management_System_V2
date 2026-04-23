using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_DAL.DTOs
{
    public class TaskDto
    {
        public int TaskId { get; set; }

        public int TenantId { get; set; }

        public int ParcelId { get; set; }
        public string ParcelName { get; set; }

        public int PlantingId { get; set; }

        public int TaskTypeId { get; set; }

        public DateTime ScheduledDate { get; set; }

        public int StatusId { get; set; }

        public byte[] RowVersion { get; set; }
    }

}
