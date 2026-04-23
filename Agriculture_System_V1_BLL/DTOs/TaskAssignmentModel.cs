using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.DTOs
{
    public class TaskAssignmentModel
    {
        public int TaskId { get; set; }

        public int WorkerId { get; set; }

        // =========================
        // UI DISPLAY FIELDS (JOINED)
        // =========================
        public string WorkerName { get; set; }

        public string FarmName { get; set; }

        public int ParcelId { get; set; }

        public string ParcelName { get; set; }

        public int PlantingId { get; set; }

        public int TaskTypeId { get; set; }

        public DateTime ScheduledDate { get; set; }

        public int StatusId { get; set; }
    }

}
