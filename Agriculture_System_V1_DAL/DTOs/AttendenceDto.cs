using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_DAL.DTOs
{
    public class AttendanceDto
    {
        public int AttendanceId { get; set; }

        public int TenantId { get; set; }

        public int WorkerId { get; set; }

        // =========================
        // UI DISPLAY FIELD (JOINED)
        // =========================
        public string WorkerName { get; set; }

        public DateTime WorkDate { get; set; }

        public decimal HoursWorked { get; set; }

        public byte[] RowVersion { get; set; }

        public bool IsDeleted { get; set; }
    }
}
