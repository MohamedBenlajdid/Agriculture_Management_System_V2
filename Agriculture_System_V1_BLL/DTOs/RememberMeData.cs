using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.DTOs
{
    public class RememberMeData
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public bool Remember { get; set; }
    }
}
