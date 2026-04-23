using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.DTOs
{
    public class FarmModel
    {
        public int FarmId { get; set; }

        public int TenantId { get; set; }

        public string TenantName { get; set; }  // from JOIN

        public string Name { get; set; }

        public byte[] RowVersion { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
