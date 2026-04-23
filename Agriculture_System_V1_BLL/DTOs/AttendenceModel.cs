using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.DTOs
{
    public class AttendanceModel
    {
        public int AttendanceId { get; set; }

        public int TenantId { get; set; }

        public int WorkerId { get; set; }

        // =========================
        // UI DISPLAY FIELD
        // =========================
        public string WorkerName { get; set; }

        public DateTime WorkDate { get; set; }

        public decimal HoursWorked { get; set; }

        public byte[] RowVersion { get; set; }
    }
}
