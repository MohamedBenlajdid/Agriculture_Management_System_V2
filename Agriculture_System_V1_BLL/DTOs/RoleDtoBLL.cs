using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.DTOs
{
    public class RoleModel
    {
        public int RoleId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public bool IsActive { get; set; }
    }
}
