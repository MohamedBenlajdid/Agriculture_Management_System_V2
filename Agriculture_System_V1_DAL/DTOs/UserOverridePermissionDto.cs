using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_DAL.DTOs
{
    public class UserOverridePermissionDto
    {
        public int UserId { get; set; }
        public int PermissionId { get; set; }

        public bool IsAllowed { get; set; }
    }

    public class UserOverrideMatrixDto
    {
        public int PermissionId { get; set; }

        public string Name { get; set; }
        public string Code { get; set; }
        public string Category { get; set; }

        public bool? IsAllowed { get; set; }
        // NULL = no override
        // true = forced allow
        // false = forced deny
    }

}
