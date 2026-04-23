using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.DTOs
{
    public class WorkerModel
    {
        public int WorkerId { get; set; }

        public int TenantId { get; set; }

        public int FarmId { get; set; }

        public string FarmName { get; set; }

        public string FullName { get; set; }

        public byte[] RowVersion { get; set; }

        public bool IsDeleted { get; set; }
    }

}
