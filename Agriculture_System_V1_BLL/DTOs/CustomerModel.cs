using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.DTOs
{
    public class CustomerModel
    {
        public int CustomerId { get; set; }

        public int TenantId { get; set; }

        public string Name { get; set; }

        public byte[] RowVersion { get; set; }
    }

}
