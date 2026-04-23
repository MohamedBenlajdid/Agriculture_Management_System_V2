using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.DTOs
{
    public class UserRoleModel
    {
        public int UserId { get; set; }

        public int RoleId { get; set; }
    }

    public class UserRoleMatrixModel
    {
        public int RoleId { get; set; }

        public string RoleName { get; set; }

        public string Description { get; set; }

        public bool IsAssigned { get; set; }
    }

}
