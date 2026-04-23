using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_DAL.DTOs
{
    public class CropDto
    {
        public int CropId { get; set; }
        public int TenantId { get; set; }

        public string Name { get; set; }
        public string DefaultUnit { get; set; }

        public bool IsDeleted { get; set; }
    }
}
