using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_DAL.DTOs
{
    public class RolePermissionMatrixDto
    {
        public int PermissionId { get; set; }

        public string Name { get; set; }
        public string Code { get; set; }
        public string Category { get; set; }

        public bool IsAssigned { get; set; }
    }
}
