using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.DTOs
{
    public class RolePermissionModel
    {
        public int RoleId { get; set; }
        public int PermissionId { get; set; }
    }

    public class RolePermissionMatrixModel
    {
        public int PermissionId { get; set; }

        public string PermissionName { get; set; }

        public string PermissionCode { get; set; }

        public string Category { get; set; }

        public bool IsAssigned { get; set; }
    }


}
