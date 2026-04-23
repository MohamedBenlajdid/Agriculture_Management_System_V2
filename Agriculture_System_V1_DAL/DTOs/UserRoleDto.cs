using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_DAL.DTOs
{
    public class UserRoleDto
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
    }

    public class UserRoleMatrixDto
    {
        public int RoleId { get; set; }

        public string Name { get; set; }
        public string Description { get; set; }

        public bool IsAssigned { get; set; }
    }

}
