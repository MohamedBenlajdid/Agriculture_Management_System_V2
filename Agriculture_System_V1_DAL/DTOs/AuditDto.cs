using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_DAL.DTOs
{
    public class AuditDto
    {
        public long AuditId { get; set; }

        public string TableName { get; set; }
        public int RecordId { get; set; }

        public string ActionType { get; set; }

        public DateTime ChangedAt { get; set; }

        public int? ChangedByUserId { get; set; }
    }
}
