using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.DTOs
{
    public class UserOverridePermissionModel
    {
        public int UserId { get; set; }

        public int PermissionId { get; set; }

        public bool IsAllowed { get; set; }
    }

    public class UserOverrideMatrixModel
    {
        public int PermissionId { get; set; }

        public string PermissionName { get; set; }

        public string PermissionCode { get; set; }

        public string Category { get; set; }

        public bool HasOverride { get; set; }

        public bool IsAllowed { get; set; }
    }

}
