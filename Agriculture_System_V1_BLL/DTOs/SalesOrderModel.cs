using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.DTOs
{
    public class SalesOrderModel
    {
        public int SalesOrderId { get; set; }

        public int TenantId { get; set; }

        public int CustomerId { get; set; }

        public string CustomerName { get; set; }

        public int FarmId { get; set; }

        public string FarmName { get; set; }

        public DateTime OrderDate { get; set; }

        public int StatusId { get; set; }

        public byte[] RowVersion { get; set; }
    }

}
