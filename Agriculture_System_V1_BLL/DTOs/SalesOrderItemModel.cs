using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.DTOs
{
    public class SalesOrderItemModel
    {
        public int SalesOrderItemId { get; set; }

        public int SalesOrderId { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; }

        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal LineTotal { get; set; }

        public byte[] RowVersion { get; set; }
    }
}
